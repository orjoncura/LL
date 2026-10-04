using LL.Core.Enums;
using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class WordTypeConfiguration : IEntityTypeConfiguration<WordType>
{
    public void Configure(EntityTypeBuilder<WordType> entity)
    {
        entity.Property(ut => ut.Value).IsRequired();
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasData(
            Enum.GetValues(typeof(WordTypeEnum))
                .Cast<WordTypeEnum>()
                .Select(e => new WordType
                {
                    Id = (int)e,
                    Value = e.ToString()
                })
        );
    }
}
