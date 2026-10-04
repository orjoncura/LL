using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class CourseWordConfiguration : IEntityTypeConfiguration<CourseWord>
{
    public void Configure(EntityTypeBuilder<CourseWord> entity)
    {
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasOne(ut => ut.Word)
            .WithMany()
            .HasForeignKey(ut => ut.WordId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.Module)
            .WithMany()
            .HasForeignKey(ut => ut.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.ImportanceRating)
            .WithMany()
            .HasForeignKey(ut => ut.ImportanceRatingId)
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
