using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class NewUserRequestConfiguration : IEntityTypeConfiguration<NewUserRequest>
{
    public void Configure(EntityTypeBuilder<NewUserRequest> entity)
    {
        entity.Property(ut => ut.Email).IsRequired();
        entity.Property(ut => ut.IP).IsRequired();
        entity.Property(ut => ut.Token).IsRequired();
        entity.Property(ut => ut.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasOne(ut => ut.CreatedBy)
            .WithMany()
            .HasForeignKey(ut => ut.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
