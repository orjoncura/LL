using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class UserLanguageConfiguration : IEntityTypeConfiguration<UserLanguage>
{
    public void Configure(EntityTypeBuilder<UserLanguage> entity)
    {
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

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

        entity.HasIndex(p => p.UserId)
            .IsUnique()
            .HasFilter("\"IsActive\" = TRUE");
    }
}
