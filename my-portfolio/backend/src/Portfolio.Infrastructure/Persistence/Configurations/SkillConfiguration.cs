using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Persistence.Configurations;

public class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> builder)
    {
        builder.Property(skill => skill.Name).HasMaxLength(100).IsRequired();
        builder.Property(skill => skill.IconUrl).HasMaxLength(2048);
        builder.Property(skill => skill.Category).HasConversion<string>().HasMaxLength(30);
    }
}
