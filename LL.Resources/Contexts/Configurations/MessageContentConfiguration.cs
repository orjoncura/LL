using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class MessageContentConfiguration : IEntityTypeConfiguration<MessageContent>
{
    public void Configure(EntityTypeBuilder<MessageContent> entity)
    {
        entity.Property(ut => ut.Value).IsRequired();
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}
