using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class ResetPasswordRequestConfiguration : IEntityTypeConfiguration<ResetPasswordRequest>
{
    public void Configure(EntityTypeBuilder<ResetPasswordRequest> entity)
    {
        entity.Property(ut => ut.IP).IsRequired();
        entity.Property(ut => ut.Token).IsRequired();
        entity.Property(ut => ut.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasOne(ut => ut.User)
            .WithMany()
            .HasForeignKey(ut => ut.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
