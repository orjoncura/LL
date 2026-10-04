using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class ServerErrorConfiguration : IEntityTypeConfiguration<ServerError>
{
    public void Configure(EntityTypeBuilder<ServerError> entity)
    {
        entity.Property(p => p.InnerException).IsRequired();
        entity.Property(p => p.StackTrace).IsRequired();
        entity.Property(p => p.InternetProtocol).IsRequired();
        entity.Property(p => p.Data).IsRequired();
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");
    }
}
