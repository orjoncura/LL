using LL.Core.Enums;
using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class WordConfiguration : IEntityTypeConfiguration<Word>
{
    public void Configure(EntityTypeBuilder<Word> entity)
    {
        entity.Property(ut => ut.Name).IsRequired();
        entity.Property(ut => ut.ImportanceRatingId)
            .HasDefaultValue(ImportanceRatingEnum.Low);
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasOne(ut => ut.Blob)
            .WithMany()
            .HasForeignKey(ut => ut.BlobId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.Language)
            .WithMany()
            .HasForeignKey(ut => ut.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.ImportanceRating)
            .WithMany()
            .HasForeignKey(ut => ut.ImportanceRatingId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.CreatedBy)
            .WithMany()
            .HasForeignKey(ut => ut.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasMany(t => t.WordMeanings)
            .WithOne(d => d.Word)
            .HasForeignKey(d => d.WordId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
