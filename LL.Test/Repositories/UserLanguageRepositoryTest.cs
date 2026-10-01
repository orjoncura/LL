using LL.Core.Enums;
using LL.Core.Interfaces.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace LL.Test.Repositories;

public class UserLanguageRepositoryTest
{
    private readonly IUserRepository _userRepository;
    private readonly IUserLanguageRepository _userLanguageRepository;

    public UserLanguageRepositoryTest()
    {
        var serviceProvider = Provider.GetRequiredService().BuildServiceProvider();
        _userRepository = serviceProvider.GetRequiredService<IUserRepository>();
        _userLanguageRepository = serviceProvider.GetRequiredService<IUserLanguageRepository>();
    }

    [Fact]
    public void Add_ShouldCreateAnActivePair()
    {
        var userId = _userRepository.Insert($"pair-{Guid.NewGuid():N}@test.com", "Password123!", 1);

        Assert.True(_userLanguageRepository.Add(userId, (int)LanguageEnum.Spanish, (int)LanguageEnum.English, userId));

        var pairs = _userLanguageRepository.GetByUserId(userId);
        Assert.Single(pairs);
        Assert.True(pairs[0].IsActive);
        Assert.Equal((int)LanguageEnum.Spanish, pairs[0].LanguageFromId);
        Assert.Equal((int)LanguageEnum.English, pairs[0].LanguageToId);
    }

    [Fact]
    public void Add_ShouldRejectTheSameLanguage()
    {
        var userId = _userRepository.Insert($"same-{Guid.NewGuid():N}@test.com", "Password123!", 1);

        Assert.False(_userLanguageRepository.Add(userId, (int)LanguageEnum.English, (int)LanguageEnum.English, userId));
        Assert.Empty(_userLanguageRepository.GetByUserId(userId));
    }

    [Fact]
    public void Activate_ShouldSwitchTheActivePair()
    {
        var userId = _userRepository.Insert($"switch-{Guid.NewGuid():N}@test.com", "Password123!", 1);
        Assert.True(_userLanguageRepository.Add(userId, (int)LanguageEnum.Spanish, (int)LanguageEnum.English, userId));
        Assert.True(_userLanguageRepository.Add(userId, (int)LanguageEnum.Albanian, (int)LanguageEnum.English, userId));

        var previous = _userLanguageRepository.GetByUserId(userId)
            .Single(pair => pair.LanguageFromId == (int)LanguageEnum.Spanish);
        Assert.True(_userLanguageRepository.Activate(userId, previous.Id, userId));

        var pairs = _userLanguageRepository.GetByUserId(userId);
        Assert.Equal(2, pairs.Count);
        Assert.True(pairs.Single(pair => pair.Id == previous.Id).IsActive);
        Assert.False(pairs.Single(pair => pair.LanguageFromId == (int)LanguageEnum.Albanian).IsActive);

        var user = _userRepository.GetById(userId);
        Assert.Equal((int)LanguageEnum.Spanish, user?.LanguageFromId);
        Assert.Equal((int)LanguageEnum.English, user?.LanguageToId);
    }
}
