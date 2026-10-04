using LL.CA.Configs;
using LL.Core.Enums;
using LL.Core.Factories;
using LL.Core.Helpers;
using LL.Core.Interfaces.Extensions;
using LL.Core.Interfaces.Repositories;
using LL.Core.Models.Arguments;
using LL.Resources.Contexts;
using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace LL.CA;

public class Program
{
    public static async Task Main(string[] args)
    {
        try
        {
            var fillTranslations = args.Any(arg => arg.Equals("translations", StringComparison.OrdinalIgnoreCase));
            var hostArgs = args
                .Where(arg => !arg.Equals("translations", StringComparison.OrdinalIgnoreCase)
                              && !arg.Equals("sounds", StringComparison.OrdinalIgnoreCase))
                .ToArray();

            HostApplicationBuilder builder = Host.CreateApplicationBuilder(hostArgs);

            builder.Configuration.AddUserSecrets<Program>();
            builder.Configuration.AddEnvironmentVariables();

            builder.Services
                .AddDbContextConfig(builder.Configuration)
                .AddDependencyInjectionConfig(builder.Configuration);

            builder.Services.AddLogging(logging =>
            {
                logging.SetMinimumLevel(LogLevel.Warning);
            });

            using var host = builder.Build();
            if (fillTranslations)
                await FillMissingTranslations(host.Services);
            else
                await FillMissingWordSounds(host.Services);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }

    private static async Task FillMissingTranslations(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var agent = scope.ServiceProvider.GetRequiredService<IAgentService>();
        var wordLinks = scope.ServiceProvider.GetRequiredService<IWordLinkRepository>();

        var pairs = await db.UserLanguages
            .AsNoTracking()
            .Where(pair => pair.IsActive && pair.LanguageFromId != pair.LanguageToId)
            .Select(pair => new { pair.UserId, pair.LanguageFromId, pair.LanguageToId })
            .ToListAsync();

        var directions = pairs
            .GroupBy(pair => (pair.LanguageFromId, pair.LanguageToId))
            .Select(group => group.First())
            .ToList();

        Console.WriteLine($"Active language pairs: {directions.Count}");

        var saved = 0;
        var failed = 0;

        foreach (var pair in directions)
        {
            var source = (LanguageEnum)pair.LanguageFromId;
            var target = (LanguageEnum)pair.LanguageToId;
            var missing = await db.Words
                .AsNoTracking()
                .Where(word => word.IsActive && word.LanguageId == pair.LanguageFromId)
                .Where(word => !db.WordLinks.Any(link =>
                    link.WordId == word.Id
                    && link.IsActive
                    && link.LanguageId == pair.LanguageToId))
                .Select(word => new { word.Id, word.Name })
                .ToListAsync();

            Console.WriteLine($"{source} words missing a {target} version: {missing.Count}");

            foreach (var batch in missing.Chunk(10))
            {
                try
                {
                    var prompt = PromptFactory.CreateMissingTranslationsPrompt(
                        batch.Select(word => word.Name).ToList(),
                        pair.LanguageFromId,
                        pair.LanguageToId);
                    var response = await agent.Run(prompt);
                    var translations = string.IsNullOrWhiteSpace(response)
                        ? []
                        : JsonHelper.Extract<List<WordTranslationModel>>(response) ?? [];

                    var byWord = translations
                        .Where(item => item.IsValid)
                        .GroupBy(item => item.Word.Trim(), StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(group => group.Key, group => group.First().Translation.Trim(), StringComparer.OrdinalIgnoreCase);

                    foreach (var word in batch)
                    {
                        if (!byWord.TryGetValue(word.Name, out var translation))
                        {
                            failed++;
                            Console.WriteLine($"No {target} version returned for '{word.Name}'");
                            continue;
                        }

                        wordLinks.Insert(word.Id, translation, pair.LanguageFromId, pair.LanguageToId, pair.UserId);
                        saved++;
                        Console.WriteLine($"{word.Name} -> {translation}");
                    }
                }
                catch (Exception ex)
                {
                    failed += batch.Length;
                    Console.WriteLine($"Failed {source} to {target} batch: {ex}");
                }
            }
        }

        Console.WriteLine($"Done. Saved {saved}, failed {failed}.");
    }

    private static async Task FillMissingWordSounds(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var textToSpeechService = scope.ServiceProvider.GetRequiredService<ITextToSpeechService>();

        var words = await db.Words
            .Include(w => w.Blob)
            .Where(w => w.Blob == null
                        || w.Blob.Content.Length == 0)
            .ToListAsync();

        Console.WriteLine($"Words missing sound: {words.Count}");

        var saved = 0;
        var failed = 0;

        foreach (var word in words)
        {
            try
            {
                var audio = textToSpeechService.CreateAudio(word.Name, (LanguageEnum)word.LanguageId);
                if (audio.Length == 0)
                    throw new InvalidOperationException("Sound creator returned empty audio.");

                if (word.Blob == null)
                {
                    var blob = new Blob { Content = audio };
                    db.Blobs.Add(blob);
                    await db.SaveChangesAsync();
                    word.BlobId = blob.Id;
                }
                else
                {
                    word.Blob.Content = audio;
                    db.Entry(word.Blob).Property(d => d.Content).IsModified = true;
                }

                await db.SaveChangesAsync();
                saved++;
                Console.WriteLine($"Saved sound for '{word.Name}' ({audio.Length} bytes)");
                await Task.Delay(250);
            }
            catch (Exception ex)
            {
                failed++;
                Console.WriteLine($"Failed '{word.Name}': {ex.Message}");
                await Task.Delay(1000);
            }
        }

        Console.WriteLine($"Done. Saved {saved}, failed {failed}.");
    }
}
