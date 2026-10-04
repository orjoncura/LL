using LL.Core.Enums;
using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class ImportanceRatingConfiguration : IEntityTypeConfiguration<ImportanceRating>
{
    public void Configure(EntityTypeBuilder<ImportanceRating> entity)
    {
        entity.Property(ut => ut.Value).IsRequired();
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasData(
            Enum.GetValues(typeof(ImportanceRatingEnum))
                .Cast<ImportanceRatingEnum>()
                .Select(e => new ImportanceRating
                {
                    Id = (int)e,
                    Value = e.ToString()
                })
        );
    }
}
