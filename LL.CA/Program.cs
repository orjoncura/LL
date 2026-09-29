using LL.CA.Configs;
using LL.Core.Enums;
using LL.Core.Interfaces.Extensions;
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
            HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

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
            await FillMissingWordSounds(host.Services);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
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
            }
            catch (Exception ex)
            {
                failed++;
                Console.WriteLine($"Failed '{word.Name}': {ex.Message}");
            }
        }

        Console.WriteLine($"Done. Saved {saved}, failed {failed}.");
    }
}
