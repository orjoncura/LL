using LL.Core.Constants;
using LL.Core.Enums;
using LL.Core.Interfaces.Extensions;
using LL.Core.Interfaces.Repositories;
using LL.Core.Interfaces.Services;
using LL.Core.Models.Arguments;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace LL.Test.Services;

public class CourseServiceTest
{   
    private readonly ICourseService _courseService;
    private readonly ICourseRepository _courseRepository;
    private readonly IModuleRepository _moduleRepository;

    public CourseServiceTest()
    { 
        var mockConfiguration = new Mock<IConfiguration>();
        mockConfiguration.Setup(c => c["Course:ServiceUrl"]).Returns("https://api.example.com");
        mockConfiguration.Setup(c => c["Course:ApiKey"]).Returns("test-api-key");
        mockConfiguration.Setup(c => c[Secrets.EncryptionKey])
            .Returns("edTWS52cRCrRB4NDDCwT6mY6dMcWwa3n");
        
        var services = Provider.GetRequiredService();
        services.RemoveAll<IConfiguration>();
        services.AddSingleton(mockConfiguration.Object);
        
        var mockAgentService = new Mock<IAgentService>();
        mockAgentService.Setup(service => service.Run(It.IsAny<string>()))
            .ReturnsAsync((string prompt) => prompt.Contains("\"Original\"")
                ? "[{\"Original\":\"Creo en los milagros\",\"Translated\":\"I believe in miracles\",\"Extra\":\"yesterday\"}]"
                : "[{\"Word\":\"Creo\",\"Translation\":\"I believe\",\"Definition\":\"to think\",\"PartOfSpeech\":\"Verb\",\"Importance\":1}]");
        
        var mockTextToSpeechService = new Mock<ITextToSpeechService>();
        mockTextToSpeechService.Setup(service => service.CreateAudio(It.IsAny<string>(), It.IsAny<LanguageEnum>()))
            .Returns([]);
        
        var mockTranscriptionService = new Mock<ITranscriptionService>();
        mockTranscriptionService.Setup(s => s.TranscribeFromUrl(It.IsAny<string>()))
            .ReturnsAsync("Creo en los milagros desde que te vi");

        services.RemoveAll<IAgentService>();
        services.RemoveAll<ITextToSpeechService>();
        services.RemoveAll<ITranscriptionService>();
        services.AddTransient(_ => mockAgentService.Object);
        services.AddTransient(_ => mockTextToSpeechService.Object);
        services.AddTransient(_ => mockTranscriptionService.Object);

        var serviceProvider = services.BuildServiceProvider();
        _courseService = serviceProvider.GetRequiredService<ICourseService>();
        _courseRepository = serviceProvider.GetRequiredService<ICourseRepository>();
        _moduleRepository = serviceProvider.GetRequiredService<IModuleRepository>();
    }
    
    [Fact]
    public async Task CreateCourse_ShouldCreateCourse()
    {            
        var courseRequest = new CourseRequestModel()
        {
            Title = $"Course-{Guid.NewGuid():N}",
            LanguageFromId = (int)LanguageEnum.Spanish,
            LanguageToId = (int)LanguageEnum.English,
            Text = "Creo en los milagros desde que te vi"
        };
        
        var courseId = await _courseService.CreateCourse(courseRequest, 1);
        Assert.False(string.IsNullOrWhiteSpace(courseId));

        var groups = _courseService.GetSentenceGroups(courseId!, 1);
        Assert.NotNull(groups);
        Assert.NotEmpty(groups.Groups);

        var exercises = new List<LL.Core.Models.ViewModels.ExerciseViewModel>();
        var flashcards = new List<LL.Core.Models.ViewModels.WordViewModel>();
        for (int i = 0; i < groups.Groups.Count; i++)
        {
            var created = await _courseService.CreateExercises(new CreateExercisesRequest
            {
                CourseId = courseId!,
                Sentences = groups.Groups[i].Sentences,
                Words = groups.Groups[i].Words,
                Part = i + 1,
                IsLast = i == groups.Groups.Count - 1
            }, 1);

            Assert.NotNull(created);
            if (created.Exercises != null)
                exercises.AddRange(created.Exercises.Exercises);
            if (created.Flashcards != null)
                flashcards.AddRange(created.Flashcards.Words);
        }

        Assert.NotEmpty(exercises);
        Assert.NotEmpty(flashcards);
        var createdCourse = _courseRepository.GetCoursesByUserId(1).First(c => c.Title == courseRequest.Title);
        var modules = _moduleRepository.GetByCourseId(createdCourse.Id);
        Assert.Contains(modules, m => m.TypeId == (int)ModuleTypeEnum.Flashcards);
        Assert.Contains(modules, m => m.TypeId == (int)ModuleTypeEnum.Exercises);
        Assert.True(createdCourse.IsCompleted);
    }

    [Fact]
    public async Task CreateCourse_WithInvalidRequest_ShouldReturnFalse()
    {
        var courseRequest = new CourseRequestModel
        {
            Title = "Invalid",
            LanguageFromId = 0,
            LanguageToId = 0
        };

        Assert.Null(await _courseService.CreateCourse(courseRequest, 1));
    }

    [Fact]
    public async Task CreateCourse_ShouldAppearInUserCoursesImmediatelyAsInProgressOrReady()
    {
        var title = $"Immediate-{Guid.NewGuid():N}";
        var courseRequest = new CourseRequestModel()
        {
            Title = title,
            LanguageFromId = (int)LanguageEnum.Spanish,
            LanguageToId = (int)LanguageEnum.English,
            Text = "Hola amigo como estas hoy"
        };

        var courseId = await _courseService.CreateCourse(courseRequest, 1);
        Assert.False(string.IsNullOrWhiteSpace(courseId));

        var coursesDuringCreate = _courseRepository.GetCoursesByUserId(1);
        var created = coursesDuringCreate.First(c => c.Title == title);
        Assert.True(created.HasModules || created.Status is "Ready" or "InProgress" or "Failed");
        Assert.False(created.IsCompleted);
    }
}
