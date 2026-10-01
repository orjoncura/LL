using LL.Core.Interfaces.Extensions;
using LL.Core.Interfaces.Repositories;
using LL.Core.Interfaces.Services;
using LL.Core.Model.DataTransferObjects;
using LL.Core.Services;
using LL.Resources.Contexts;
using LL.Resources.Repositories;
using LL.Resources.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LL.Test;

public static class Provider
{
    public static T GetRequiredService<T>() where T : class =>
        GetRequiredService().BuildServiceProvider().GetRequiredService<T>();
    public static ServiceCollection GetRequiredService()
    {
        var services = new ServiceCollection();
        
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .Build();
        
        services.AddSingleton<IConfiguration>(configuration);
        
        //Core Services
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<ISecurityService, SecurityService>();
            
        //Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserLanguageRepository, UserLanguageRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<IWordRepository, WordRepository>();
        services.AddScoped<IWordLinkRepository, WordLinkRepository>();
        services.AddScoped<IWordMeaningRepository, WordMeaningRepository>();
        services.AddScoped<IWordDefinitionRepository, WordDefinitionRepository>();
        services.AddScoped<IExerciseRepository, ExerciseRepository>();
        services.AddScoped<IModuleRepository, ModuleRepository>();
        services.AddScoped<ICourseWordRepository, CourseWordRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();
        services.AddScoped<INewUserRequestRepository, NewUserRequestRepository>();
        services.AddScoped<IResetPasswordRequestRepository, ResetPasswordRequestRepository>();
        services.AddScoped<IWordDifficultyRepository, WordDifficultyRepository>();
            
        //Extensions
        services.AddScoped<IAgentService, AgentService>();
        services.AddScoped<IAppMonitoringService, AppMonitoringService>();
        services.AddScoped<ITextToSpeechService, TextToSpeechService>();
        services.AddScoped<IEncryptionService, EncryptionService>();
        services.AddScoped<ITranscriptionService, TranscriptionService>();

        //Singletons
        services.AddSingleton(new TokenConfigModel(string.Empty,string.Empty,string.Empty,string.Empty));
        services.AddSingleton(new AgentModel(string.Empty, string.Empty, "qwen2.5:14b", "qwen2.5:1.5b", "online"));
        //Database
        services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("LL_Local"));

        return services;
    }
}