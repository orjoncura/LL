using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class UserLanguageLogConfiguration : IEntityTypeConfiguration<UserLanguageLog>
{
    public void Configure(EntityTypeBuilder<UserLanguageLog> entity)
    {
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasOne(p => p.UserLanguage)
            .WithMany()
            .HasForeignKey(p => p.UserLanguageId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(p => p.LanguageFrom)
            .WithMany()
            .HasForeignKey(p => p.LanguageFromId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(p => p.LanguageTo)
            .WithMany()
            .HasForeignKey(p => p.LanguageToId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(p => p.CreatedBy)
            .WithMany()
            .HasForeignKey(p => p.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
