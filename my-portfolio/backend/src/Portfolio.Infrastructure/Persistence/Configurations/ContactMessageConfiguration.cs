using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Persistence.Configurations;

public class ContactMessageConfiguration : IEntityTypeConfiguration<ContactMessage>
{
    public void Configure(EntityTypeBuilder<ContactMessage> builder)
    {
        builder.Property(message => message.Name).HasMaxLength(100).IsRequired();
        builder.Property(message => message.Email).HasMaxLength(256).IsRequired();
        builder.Property(message => message.Subject).HasMaxLength(200).IsRequired();
        builder.Property(message => message.Message).HasMaxLength(4000).IsRequired();
    }
}
