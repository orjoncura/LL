using LL.Core.Enums;
using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class ModuleTypeConfiguration : IEntityTypeConfiguration<ModuleType>
{
    public void Configure(EntityTypeBuilder<ModuleType> entity)
    {
        entity.Property(ut => ut.Value).IsRequired();
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasData(
            Enum.GetValues(typeof(ModuleTypeEnum))
                .Cast<ModuleTypeEnum>()
                .Select(e => new ModuleType
                {
                    Id = (int)e,
                    Value = e.ToString()
                })
        );
    }
}
