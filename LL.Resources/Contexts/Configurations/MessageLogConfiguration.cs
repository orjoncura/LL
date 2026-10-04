using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class MessageLogConfiguration : IEntityTypeConfiguration<MessageLog>
{
    public void Configure(EntityTypeBuilder<MessageLog> entity)
    {
        entity.Property(ut => ut.RecipientAddress).IsRequired();
        entity.Property(ut => ut.Subject).IsRequired();
        entity.Property(ut => ut.CreatedDate)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        entity.HasOne(ut => ut.Message)
            .WithMany()
            .HasForeignKey(ut => ut.MessageId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(p => p.Recipient)
            .WithMany()
            .HasForeignKey(p => p.RecipientId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(p => p.Status)
            .WithMany()
            .HasForeignKey(p => p.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(p => p.MessageContent)
            .WithMany()
            .HasForeignKey(p => p.MessageContentId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(p => p.CreatedBy)
            .WithMany()
            .HasForeignKey(p => p.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
