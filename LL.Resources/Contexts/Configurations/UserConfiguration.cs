using LL.Core.Enums;
using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> entity)
    {
        entity.Property(p => p.Email).IsRequired();
        entity.Property(p => p.PasswordHash).IsRequired();
        entity.Property(p => p.Salt).IsRequired();
        entity.Property(u => u.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasIndex(u => u.Email)
            .IsUnique()
            .HasFilter("\"IsActive\" = TRUE");

        entity.HasData(
            Enum.GetValues(typeof(UserEnum))
                .Cast<UserEnum>()
                .Select(e => new User
                {
                    Id = (int)e,
                    Email = string.Empty,
                    PasswordHash = string.Empty,
                    Salt = string.Empty,
                    IsActive = false
                })
        );
    }
}
