using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Persistence.Configurations;

public class ExperienceConfiguration : IEntityTypeConfiguration<Experience>
{
    public void Configure(EntityTypeBuilder<Experience> builder)
    {
        builder.Property(experience => experience.CompanyName).HasMaxLength(150).IsRequired();
        builder.Property(experience => experience.Role).HasMaxLength(150).IsRequired();
        builder.Property(experience => experience.Location).HasMaxLength(150);
        builder.Ignore(experience => experience.IsCurrent);
    }
}
