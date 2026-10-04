using LL.Core.Constants;
using LL.Core.Enums;
using LL.Core.Interfaces.Repositories;
using LL.Core.Interfaces.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;

namespace LL.Test.Repositories;

public class CourseRepositoryTest
{
    private readonly ICourseRepository _courseRepository;
    private readonly IModuleRepository _moduleRepository;
    private readonly IEncryptionService _encryptionService;

    public CourseRepositoryTest()
    {
        var mockConfiguration = new Mock<IConfiguration>();
        mockConfiguration.Setup(c => c[Secrets.EncryptionKey])
            .Returns("edTWS52cRCrRB4NDDCwT6mY6dMcWwa3n");

        var services = Provider.GetRequiredService();
        services.RemoveAll<IConfiguration>();
        services.AddSingleton(mockConfiguration.Object);

        var serviceProvider = services.BuildServiceProvider();
        _courseRepository = serviceProvider.GetRequiredService<ICourseRepository>();
        _moduleRepository = serviceProvider.GetRequiredService<IModuleRepository>();
        _encryptionService = serviceProvider.GetRequiredService<IEncryptionService>();
    }

    [Fact]
    public void Insert_ShouldCreateCourse()
    {
        var value = $"test-value-{Guid.NewGuid():N}";
        var courseId = _courseRepository.Insert(
            "Test title",
            value,
            (int)LanguageEnum.English,
            (int)LanguageEnum.Spanish,
            1);

        Assert.True(courseId > 0);
    }

    [Fact]
    public void UpdateValue_ShouldUpdateCourseText()
    {
        var courseId = _courseRepository.Insert(
            "Pending course",
            $"pending:{Guid.NewGuid():N}",
            (int)LanguageEnum.Spanish,
            (int)LanguageEnum.English,
            1);

        var updated = _courseRepository.UpdateValue(courseId, "Updated course text", 1);
        var course = _courseRepository.GetById(_encryptionService.Encrypt(courseId));

        Assert.True(updated);
        Assert.Equal("Updated course text", course?.Text);
    }

    [Fact]
    public void MarkCourseAsCompleted_ShouldSetCompleted()
    {
        var courseId = _courseRepository.Insert(
            "Complete me",
            $"complete-{Guid.NewGuid():N}",
            (int)LanguageEnum.Spanish,
            (int)LanguageEnum.English,
            1);

        Assert.True(_courseRepository.MarkCourseAsCompleted(courseId));

        var course = _courseRepository.GetById(_encryptionService.Encrypt(courseId));
        Assert.True(course?.IsCompleted);
    }

    [Fact]
    public void DeleteCourseById_ShouldDeactivateCourse()
    {
        var courseId = _courseRepository.Insert(
            "Delete me",
            $"delete-{Guid.NewGuid():N}",
            (int)LanguageEnum.Spanish,
            (int)LanguageEnum.English,
            1);
        var encryptedId = _encryptionService.Encrypt(courseId);

        Assert.True(_courseRepository.DeleteCourseById(encryptedId, 1));
        Assert.Null(_courseRepository.GetById(encryptedId));
    }

    [Fact]
    public void GetCoursesByUserId_ShouldReportStatusBasedOnModules()
    {
        var userId = 1;
        var withoutModulesId = _courseRepository.Insert(
            "No modules",
            $"no-modules-{Guid.NewGuid():N}",
            (int)LanguageEnum.Spanish,
            (int)LanguageEnum.English,
            userId);

        var withModulesId = _courseRepository.Insert(
            "With modules",
            $"with-modules-{Guid.NewGuid():N}",
            (int)LanguageEnum.Spanish,
            (int)LanguageEnum.English,
            userId);
        _moduleRepository.Insert(withModulesId, "Flashcards", (int)ModuleTypeEnum.Flashcards, 1, true, userId);

        var courses = _courseRepository.GetCoursesByUserId(userId, 0, 50).Courses;
        var withoutModules = courses.First(c => c.Title == "No modules" || _encryptionService.Decrypt(c.Id) == withoutModulesId);
        var withModules = courses.First(c => _encryptionService.Decrypt(c.Id) == withModulesId);

        Assert.False(withoutModules.HasModules);
        Assert.Equal("InProgress", withoutModules.Status);
        Assert.True(withModules.HasModules);
        Assert.Equal("Ready", withModules.Status);
    }

    [Fact]
    public void GetByIdForUser_ShouldReturnStatusOnlyForTheOwner()
    {
        var courseId = _courseRepository.Insert(
            "Owned course",
            $"owned-{Guid.NewGuid():N}",
            (int)LanguageEnum.Spanish,
            (int)LanguageEnum.English,
            1);
        _moduleRepository.Insert(courseId, "Key Words", (int)ModuleTypeEnum.Multiselect, 1, true, 1);
        var encryptedId = _encryptionService.Encrypt(courseId);

        var owned = _courseRepository.GetByIdForUser(encryptedId, 1);
        var otherUser = _courseRepository.GetByIdForUser(encryptedId, 2);

        Assert.NotNull(owned);
        Assert.True(owned.HasModules);
        Assert.Equal("Ready", owned.Status);
        Assert.False(owned.IsCompleted);
        Assert.Null(otherUser);
    }

    [Fact]
    public void GetCoursesByUserId_ShouldExcludeCoursesInAnotherLanguagePair()
    {
        var userId = 1;
        var matchingId = _courseRepository.Insert(
            "Spanish course",
            $"spanish-{Guid.NewGuid():N}",
            (int)LanguageEnum.Spanish,
            (int)LanguageEnum.English,
            userId);
        var otherId = _courseRepository.Insert(
            "Albanian course",
            $"albanian-{Guid.NewGuid():N}",
            (int)LanguageEnum.Albanian,
            (int)LanguageEnum.English,
            userId);

        var courses = _courseRepository.GetCoursesByUserId(userId, 0, 50).Courses;
        var courseIds = courses.Select(c => _encryptionService.Decrypt(c.Id)).ToList();

        Assert.Contains(matchingId, courseIds);
        Assert.DoesNotContain(otherId, courseIds);
    }

    [Fact]
    public void GetCoursesByUserId_ShouldPageResults()
    {
        var userId = 1;
        _courseRepository.Insert(
            "Page first",
            $"page-first-{Guid.NewGuid():N}",
            (int)LanguageEnum.Spanish,
            (int)LanguageEnum.English,
            userId);
        _courseRepository.Insert(
            "Page second",
            $"page-second-{Guid.NewGuid():N}",
            (int)LanguageEnum.Spanish,
            (int)LanguageEnum.English,
            userId);

        var firstPage = _courseRepository.GetCoursesByUserId(userId, 0, 1);
        var twoItems = _courseRepository.GetCoursesByUserId(userId, 0, 2);
        var secondPage = _courseRepository.GetCoursesByUserId(userId, 1, 1);

        Assert.True(firstPage.TotalCount >= 2);
        Assert.Single(firstPage.Courses);
        Assert.True(firstPage.HasMore);
        Assert.Equal(2, twoItems.Courses.Count);
        Assert.Equal(firstPage.Courses[0].Id, twoItems.Courses[0].Id);
        Assert.Single(secondPage.Courses);
        Assert.Equal(twoItems.Courses[1].Id, secondPage.Courses[0].Id);
    }

    [Fact]
    public void GetCoursesByUserId_ShouldFilterByTitleSearch()
    {
        var userId = 1;
        var unique = Guid.NewGuid().ToString("N")[..8];
        _courseRepository.Insert(
            $"Alpha Search {unique}",
            $"search-alpha-{unique}",
            (int)LanguageEnum.Spanish,
            (int)LanguageEnum.English,
            userId);
        _courseRepository.Insert(
            $"Beta Other {unique}",
            $"search-beta-{unique}",
            (int)LanguageEnum.Spanish,
            (int)LanguageEnum.English,
            userId);

        var page = _courseRepository.GetCoursesByUserId(userId, 0, 50, $"alpha search {unique}");

        Assert.Contains(page.Courses, course => course.Title.Contains(unique, StringComparison.OrdinalIgnoreCase));
        Assert.All(page.Courses, course => Assert.Contains("alpha", course.Title, StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(page.Courses, course => course.Title.Contains($"Beta Other {unique}", StringComparison.OrdinalIgnoreCase));
    }
}
