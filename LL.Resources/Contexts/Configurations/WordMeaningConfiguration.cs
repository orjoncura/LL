using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class WordMeaningConfiguration : IEntityTypeConfiguration<WordMeaning>
{
    public void Configure(EntityTypeBuilder<WordMeaning> entity)
    {
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasOne(ut => ut.Type)
            .WithMany()
            .HasForeignKey(ut => ut.TypeId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.CreatedBy)
            .WithMany()
            .HasForeignKey(ut => ut.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(ut => ut.WordDefinitions)
            .WithOne(ut => ut.WordMeaning)
            .HasForeignKey(ut => ut.WordMeaningId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
