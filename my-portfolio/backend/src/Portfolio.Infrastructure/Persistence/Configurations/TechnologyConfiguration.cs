using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Persistence.Configurations;

public class TechnologyConfiguration : IEntityTypeConfiguration<Technology>
{
    public void Configure(EntityTypeBuilder<Technology> builder)
    {
        builder.Property(technology => technology.Name).HasMaxLength(100).IsRequired();
        builder.Property(technology => technology.IconUrl).HasMaxLength(2048);

        builder.HasIndex(technology => technology.Name).IsUnique();
    }
}
