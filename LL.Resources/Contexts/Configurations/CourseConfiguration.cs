using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> entity)
    {
        entity.Property(ut => ut.Value).IsRequired();
        entity.Property(ut => ut.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasOne(ut => ut.LanguageFrom)
            .WithMany()
            .HasForeignKey(ut => ut.LanguageFromId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.LanguageTo)
            .WithMany()
            .HasForeignKey(ut => ut.LanguageToId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.CreatedBy)
            .WithMany()
            .HasForeignKey(ut => ut.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.UpdatedBy)
            .WithMany()
            .HasForeignKey(ut => ut.UpdatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
