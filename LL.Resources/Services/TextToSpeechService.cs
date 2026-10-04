using Google.Apis.Auth.OAuth2;
using Google.Cloud.TextToSpeech.V1;
using LL.Core.Constants;
using LL.Core.Enums;
using LL.Core.Interfaces.Extensions;
using Microsoft.Extensions.Configuration;

namespace LL.Resources.Services;

public class TextToSpeechService(IConfiguration configuration) : ITextToSpeechService
{
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(30)
    };

    private static int _googleCloudUnavailable;

    static TextToSpeechService()
    {
        HttpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (compatible; LL/1.0; +https://localhost)");
    }

    public byte[] CreateAudio(string text, LanguageEnum lang)
    {
        if (Volatile.Read(ref _googleCloudUnavailable) == 0)
        {
            try
            {
                return CreateGoogleCloudAudio(text, lang);
            }
            catch
            {
                Volatile.Write(ref _googleCloudUnavailable, 1);
            }
        }

        // Cloud TTS may be unavailable (billing/credentials). Fall back to Translate TTS.
        return CreateTranslateTtsAudio(text, lang);
    }

    private byte[] CreateGoogleCloudAudio(string text, LanguageEnum lang)
    {
        var rawJson = configuration[Secrets.GoogleCredentialsJson] ?? string.Empty;

        var credentials = CredentialFactory.FromJson<ServiceAccountCredential>(rawJson).ToGoogleCredential();
        var client = new TextToSpeechClientBuilder { Credential = credentials }.Build();

        var input = new SynthesisInput
        {
            Text = text
        };

        var voice = new VoiceSelectionParams
        {
            LanguageCode = GetLanguageCode(lang),
            SsmlGender = SsmlVoiceGender.Female
        };

        var config = new AudioConfig
        {
            AudioEncoding = AudioEncoding.Mp3
        };

        var response = client.SynthesizeSpeech(input, voice, config);
        return response.AudioContent.ToByteArray();
    }

    private static byte[] CreateTranslateTtsAudio(string text, LanguageEnum lang)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];

        var langCode = GetTranslateLanguageCode(lang);
        var url =
            "https://translate.google.com/translate_tts"
            + "?ie=UTF-8"
            + "&client=tw-ob"
            + $"&tl={Uri.EscapeDataString(langCode)}"
            + $"&q={Uri.EscapeDataString(text.Trim())}";

        const int maxAttempts = 6;
        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            using var response = HttpClient.GetAsync(url).GetAwaiter().GetResult();
            if (response.IsSuccessStatusCode)
            {
                var audio = response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();
                if (audio.Length == 0)
                    throw new InvalidOperationException("Translate TTS returned empty audio.");
                return audio;
            }

            if ((int)response.StatusCode == 429 && attempt < maxAttempts)
            {
                Thread.Sleep(TimeSpan.FromSeconds(Math.Pow(2, attempt)));
                continue;
            }

            response.EnsureSuccessStatusCode();
        }

        throw new InvalidOperationException("Translate TTS failed after retries.");
    }

    private static string GetLanguageCode(LanguageEnum lang) => lang switch
    {
        LanguageEnum.Albanian => "sq-AL",
        LanguageEnum.Arabic => "ar",
        LanguageEnum.Bengali => "bn-IN",
        LanguageEnum.Chinese => "zh-CN",
        LanguageEnum.Dutch => "nl-NL",
        LanguageEnum.French => "fr-FR",
        LanguageEnum.German => "de-DE",
        LanguageEnum.Greek => "el-GR",
        LanguageEnum.Hebrew => "he-IL",
        LanguageEnum.Hindi => "hi-IN",
        LanguageEnum.Indonesian => "id-ID",
        LanguageEnum.Italian => "it-IT",
        LanguageEnum.Japanese => "ja-JP",
        LanguageEnum.Korean => "ko-KR",
        LanguageEnum.Malay => "ms-MY",
        LanguageEnum.Persian => "fa-IR",
        LanguageEnum.Polish => "pl-PL",
        LanguageEnum.Portuguese => "pt-PT",
        LanguageEnum.Romanian => "ro-RO",
        LanguageEnum.Russian => "ru-RU",
        LanguageEnum.Spanish => "es-ES",
        LanguageEnum.Swahili => "sw",
        LanguageEnum.Swedish => "sv-SE",
        LanguageEnum.Tamil => "ta-IN",
        LanguageEnum.Thai => "th-TH",
        LanguageEnum.Turkish => "tr-TR",
        LanguageEnum.Ukrainian => "uk-UA",
        LanguageEnum.Urdu => "ur-PK",
        LanguageEnum.Vietnamese => "vi-VN",
        _ => "en-US"
    };

    private static string GetTranslateLanguageCode(LanguageEnum lang) => lang switch
    {
        LanguageEnum.Albanian => "sq",
        LanguageEnum.Arabic => "ar",
        LanguageEnum.Bengali => "bn",
        LanguageEnum.Chinese => "zh-CN",
        LanguageEnum.Dutch => "nl",
        LanguageEnum.French => "fr",
        LanguageEnum.German => "de",
        LanguageEnum.Greek => "el",
        LanguageEnum.Hebrew => "iw",
        LanguageEnum.Hindi => "hi",
        LanguageEnum.Indonesian => "id",
        LanguageEnum.Italian => "it",
        LanguageEnum.Japanese => "ja",
        LanguageEnum.Korean => "ko",
        LanguageEnum.Malay => "ms",
        LanguageEnum.Persian => "fa",
        LanguageEnum.Polish => "pl",
        LanguageEnum.Portuguese => "pt",
        LanguageEnum.Romanian => "ro",
        LanguageEnum.Russian => "ru",
        LanguageEnum.Spanish => "es",
        LanguageEnum.Swahili => "sw",
        LanguageEnum.Swedish => "sv",
        LanguageEnum.Tamil => "ta",
        LanguageEnum.Thai => "th",
        LanguageEnum.Turkish => "tr",
        LanguageEnum.Ukrainian => "uk",
        LanguageEnum.Urdu => "ur",
        LanguageEnum.Vietnamese => "vi",
        _ => "en"
    };
}
