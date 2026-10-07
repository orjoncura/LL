using System.Text;
using Google.GenAI;
using Google.GenAI.Types;
using LL.Core.Constants;
using LL.Core.Helpers;
using LL.Core.Interfaces.Extensions;
using Microsoft.Extensions.Configuration;

namespace LL.Resources.Services;

public class TranscriptionService(IConfiguration configuration) : ITranscriptionService
{
    // ~5 min windows stay well under Gemini's input token budget for YouTube clips
    // (~100–300 tokens/sec depending on media resolution) and are more reliable than 10 min.
    internal const int ChunkDurationSeconds = 300;
    internal const int MaxChunks = 96; // up to 8 hours
    private const string GeminiModel = "gemini-2.5-flash";
    private const int MaxAttempts = 4;

    public async Task<string> TranscribeFromUrl(string videoUrl)
    {
        var agentMode = (configuration[Secrets.AgentMode] ?? "online").Trim().ToLowerInvariant();
        var geminiKey = configuration[Secrets.GeminiAPI] ?? string.Empty;

        if (agentMode != "localhost" && !string.IsNullOrWhiteSpace(geminiKey))
        {
            try
            {
                return await TranscribeWithGemini(videoUrl, geminiKey);
            }
            catch (Exception geminiEx) when (IsTransientGeminiFailure(geminiEx))
            {
                // Fall through to Whisper if configured; otherwise rethrow with context.
                if (string.IsNullOrWhiteSpace(configuration[Secrets.TranscriptionApi]))
                    throw new Exception(
                        $"Gemini transcription failed for '{videoUrl}': {geminiEx.Message}",
                        geminiEx);

                try
                {
                    return await TranscribeWithWhisperApi(videoUrl);
                }
                catch (Exception whisperEx)
                {
                    throw new Exception(
                        $"Gemini transcription failed for '{videoUrl}' ({geminiEx.Message}), " +
                        $"and Whisper fallback also failed: {whisperEx.Message}",
                        geminiEx);
                }
            }
        }

        return await TranscribeWithWhisperApi(videoUrl);
    }

    private static async Task<string> TranscribeWithGemini(string videoUrl, string apiKey)
    {
        var client = new Client(apiKey: apiKey);
        var config = new GenerateContentConfig
        {
            MediaResolution = MediaResolution.MediaResolutionLow
        };

        var transcriptParts = new List<string>();

        for (var chunkIndex = 0; chunkIndex < MaxChunks; chunkIndex++)
        {
            var startSeconds = chunkIndex * ChunkDurationSeconds;
            var endSeconds = startSeconds + ChunkDurationSeconds;
            var chunk = await TranscribeChunkAsync(client, videoUrl, startSeconds, endSeconds, config);

            if (string.IsNullOrWhiteSpace(chunk) || IsNoSpeechResponse(chunk))
            {
                // First chunk empty → nothing to transcribe; later empty → past end of video.
                if (chunkIndex == 0)
                    throw new Exception("Gemini returned an empty transcription.");
                break;
            }

            transcriptParts.Add(chunk.Trim());
        }

        if (transcriptParts.Count == 0)
            throw new Exception("Gemini returned an empty transcription.");

        return string.Join(' ', transcriptParts);
    }

    private static async Task<string> TranscribeChunkAsync(
        Client client,
        string videoUrl,
        int startSeconds,
        int endSeconds,
        GenerateContentConfig config)
    {
        // Official YouTube examples omit mime_type; including video/mp4 has been linked to 500s.
        // Clipping uses start/end offsets only (no custom fps).
        var fileData = new FileData { FileUri = videoUrl };
        if (!IsYouTubeUrl(videoUrl))
            fileData.MimeType = "video/mp4";

        var contents = new List<Content>
        {
            new()
            {
                Role = "user",
                Parts =
                [
                    new Part
                    {
                        FileData = fileData,
                        VideoMetadata = new VideoMetadata
                        {
                            StartOffset = $"{startSeconds}s",
                            EndOffset = $"{endSeconds}s"
                        }
                    },
                    new Part
                    {
                        Text =
                            $"Transcribe all spoken audio from this video segment " +
                            $"({startSeconds}s to {endSeconds}s) verbatim. " +
                            "Return only the transcript text with no commentary, titles, or timestamps. " +
                            "Preserve the original spoken language. " +
                            "If there is no spoken audio in this segment, return an empty response."
                    }
                ]
            }
        };

        Exception? lastError = null;
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                var response = await client.Models.GenerateContentAsync(
                    model: GeminiModel,
                    contents: contents,
                    config: config);

                return ExtractText(response);
            }
            catch (Exception ex) when (IsTransientGeminiFailure(ex) && attempt < MaxAttempts)
            {
                lastError = ex;
                // Exponential backoff: 1s, 2s, 4s
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)));
            }
        }

        throw lastError ?? new Exception("Gemini transcription failed after retries.");
    }

    private static bool IsYouTubeUrl(string videoUrl)
    {
        if (!Uri.TryCreate(videoUrl, UriKind.Absolute, out var uri))
            return false;

        var host = uri.Host.TrimStart('.').ToLowerInvariant();
        return host is "youtube.com" or "www.youtube.com" or "m.youtube.com" or "youtu.be"
            || host.EndsWith(".youtube.com", StringComparison.Ordinal);
    }

    private static bool IsTransientGeminiFailure(Exception ex)
    {
        if (ex is ServerError)
            return true;

        // YouTube ingestion sometimes returns non-retryable-looking 400s that succeed on retry.
        if (ex is ClientError clientError)
        {
            var message = clientError.Message ?? string.Empty;
            return clientError.StatusCode is 408 or 429 or 499
                || message.Contains("internal", StringComparison.OrdinalIgnoreCase)
                || message.Contains("unavailable", StringComparison.OrdinalIgnoreCase)
                || message.Contains("try again", StringComparison.OrdinalIgnoreCase)
                || message.Contains("invalid argument", StringComparison.OrdinalIgnoreCase);
        }

        var text = ex.Message ?? string.Empty;
        return text.Contains("Internal error", StringComparison.OrdinalIgnoreCase)
            || text.Contains("INTERNAL", StringComparison.OrdinalIgnoreCase);
    }

    private static string ExtractText(GenerateContentResponse response)
    {
        var candidate = response.Candidates?.FirstOrDefault();
        return candidate?.Content?.Parts?
            .Select(p => p.Text)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Aggregate(string.Empty, (current, next) =>
                string.IsNullOrEmpty(current) ? next! : current + " " + next)
            .Trim() ?? string.Empty;
    }

    private static bool IsNoSpeechResponse(string text)
    {
        var normalized = text.Trim().Trim('"', '\'', '.', '!');
        return normalized.Equals("empty", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("none", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("n/a", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("no spoken audio", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("no speech", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("no audio", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("there is no spoken audio in this segment", StringComparison.OrdinalIgnoreCase)
            || normalized.Equals("there is no spoken audio", StringComparison.OrdinalIgnoreCase);
    }

    private async Task<string> TranscribeWithWhisperApi(string videoUrl)
    {
        var api = configuration[Secrets.TranscriptionApi] ?? string.Empty;
        if (string.IsNullOrWhiteSpace(api))
            throw new Exception("No Gemini API key or TranscriptionAPI configured.");

        var client = new HttpClient();
        var requestBody = new { url = videoUrl };
        var json = JsonHelper.SerializeObject(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync(api, content);

        if (response.IsSuccessStatusCode)
            return await response.Content.ReadAsStringAsync();

        var errorJson = await response.Content.ReadAsStringAsync();
        throw new Exception(errorJson);
    }
}
