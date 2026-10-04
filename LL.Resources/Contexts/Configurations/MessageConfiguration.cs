using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LL.Resources.Contexts.Configurations;

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> entity)
    {
        entity.Property(ut => ut.RecipientAddress).IsRequired();
        entity.Property(ut => ut.Subject).IsRequired();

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
    }
}
