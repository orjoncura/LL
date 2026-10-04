using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class WordLinkConfiguration : IEntityTypeConfiguration<WordLink>
{
    public void Configure(EntityTypeBuilder<WordLink> entity)
    {
        entity.Property(ut => ut.Value).IsRequired();
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasOne(ut => ut.Word)
            .WithMany()
            .HasForeignKey(ut => ut.WordId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne<Language>()
            .WithMany()
            .HasForeignKey(ut => ut.LanguageId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.CreatedBy)
            .WithMany()
            .HasForeignKey(ut => ut.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasIndex(ut => new { ut.WordId, ut.LanguageId })
            .IsUnique()
            .HasFilter("\"IsActive\" = TRUE");
    }
}
