using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Portfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Persistence.Configurations;

public class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> builder)
    {
        builder.Property(project => project.Title).HasMaxLength(150).IsRequired();
        builder.Property(project => project.Slug).HasMaxLength(150).IsRequired();
        builder.Property(project => project.ShortDescription).HasMaxLength(300).IsRequired();
        builder.Property(project => project.ImageUrl).HasMaxLength(2048);
        builder.Property(project => project.RepositoryUrl).HasMaxLength(2048);
        builder.Property(project => project.LiveUrl).HasMaxLength(2048);

        builder.HasIndex(project => project.Slug).IsUnique();

        builder.HasMany(project => project.Technologies)
            .WithMany(technology => technology.Projects)
            .UsingEntity(join => join.ToTable("ProjectTechnologies"));
    }
}
