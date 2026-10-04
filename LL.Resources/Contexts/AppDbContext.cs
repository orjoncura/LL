using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;

namespace LL.Resources.Contexts;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users { get; set; }
    public DbSet<UserLog> UserLogs { get; set; }
    public DbSet<UserLanguage> UserLanguages { get; set; }
    public DbSet<UserLanguageLog> UserLanguageLogs { get; set; }
    public DbSet<UserToken> UserTokens { get; set; }
    public DbSet<NewUserRequest> NewUserRequests { get; set; }
    public DbSet<ResetPasswordRequest> ResetPasswordRequests { get; set; }
    public DbSet<Message> Messages { get; set; }
    public DbSet<MessageLog> MessageLogs { get; set; }
    public DbSet<MessageStatus> MessageStatuses { get; set; }
    public DbSet<MessageContent> MessageContents { get; set; }
    public DbSet<LoginHistory> LoginHistory { get; set; }
    public DbSet<ServerError> ServerErrors { get; set; }
    public DbSet<Language> Languages { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<CourseWord> CourseWords { get; set; }
    public DbSet<Module> Modules { get; set; }
    public DbSet<ModuleLog> ModuleLogs { get; set; }
    public DbSet<ModuleType> ModuleTypes { get; set; }
    public DbSet<ImportanceRating> ImportanceRatings { get; set; }
    public DbSet<Word> Words { get; set; }
    public DbSet<WordType> WordTypes { get; set; }
    public DbSet<WordMeaning> WordMeanings { get; set; }
    public DbSet<WordDefinition> WordDefinitions { get; set; }
    public DbSet<WordDifficulty> WordDifficulties { get; set; }
    public DbSet<WordDifficultyLog> WordDifficultyLogs { get; set; }
    public DbSet<WordLink> WordLinks { get; set; }
    public DbSet<Blob> Blobs { get; set; }
    public DbSet<Exercise> Exercises { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
