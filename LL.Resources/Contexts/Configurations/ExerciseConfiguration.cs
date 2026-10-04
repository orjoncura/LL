using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class ExerciseConfiguration : IEntityTypeConfiguration<Exercise>
{
    public void Configure(EntityTypeBuilder<Exercise> entity)
    {
        entity.Property(ut => ut.Original).IsRequired();
        entity.Property(ut => ut.Translated).IsRequired();
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasOne(ut => ut.Module)
            .WithMany()
            .HasForeignKey(ut => ut.ModuleId)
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
