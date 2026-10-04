using LL.Core.Enums;
using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class LanguageConfiguration : IEntityTypeConfiguration<Language>
{
    public void Configure(EntityTypeBuilder<Language> entity)
    {
        entity.Property(ut => ut.Value).IsRequired();
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasData(
            Enum.GetValues(typeof(LanguageEnum))
                .Cast<LanguageEnum>()
                .Select(e => new Language
                {
                    Id = (int)e,
                    Value = e.ToString()
                })
        );
    }
}
