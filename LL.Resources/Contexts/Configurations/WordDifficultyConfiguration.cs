using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class WordDifficultyConfiguration : IEntityTypeConfiguration<WordDifficulty>
{
    public void Configure(EntityTypeBuilder<WordDifficulty> entity)
    {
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

        entity.HasIndex(ut => new { ut.WordId, ut.UserId })
            .IsUnique()
            .HasFilter("\"IsActive\" = TRUE");
    }
}
