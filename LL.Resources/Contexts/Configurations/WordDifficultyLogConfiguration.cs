using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class WordDifficultyLogConfiguration : IEntityTypeConfiguration<WordDifficultyLog>
{
    public void Configure(EntityTypeBuilder<WordDifficultyLog> entity)
    {
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasOne(ut => ut.WordDifficulty)
            .WithMany()
            .HasForeignKey(ut => ut.WordDifficultyId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.Word)
            .WithMany()
            .HasForeignKey(ut => ut.WordId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.User)
            .WithMany()
            .HasForeignKey(ut => ut.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.Difficulty)
            .WithMany()
            .HasForeignKey(ut => ut.DifficultyId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.CreatedBy)
            .WithMany()
            .HasForeignKey(ut => ut.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
