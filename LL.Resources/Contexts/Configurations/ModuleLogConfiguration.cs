using LL.Core.Enums;
using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class ModuleLogConfiguration : IEntityTypeConfiguration<ModuleLog>
{
    public void Configure(EntityTypeBuilder<ModuleLog> entity)
    {
        entity.Property(ut => ut.Title).IsRequired();
        entity.Property(ut => ut.TypeId)
            .HasDefaultValue(ModuleTypeEnum.Flashcards);
        entity.Property(p => p.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasOne(ut => ut.Module)
            .WithMany()
            .HasForeignKey(ut => ut.ModuleId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.Course)
            .WithMany()
            .HasForeignKey(ut => ut.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.Type)
            .WithMany()
            .HasForeignKey(ut => ut.TypeId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(ut => ut.CreatedBy)
            .WithMany()
            .HasForeignKey(ut => ut.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
