using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyRoadToMaster.Core.Models.Entities;

namespace MyRoadToMaster.Infrastructure.Data.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Slug).HasMaxLength(100).IsRequired();
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.Property(c => c.IconCss).HasMaxLength(100);

        builder.HasIndex(c => c.Slug).IsUnique();

        builder.HasData(
            new Category { Id = 1, Name = "Software Engineering", Slug = "software-engineering", Description = "Full-stack development, web, mobile, and desktop applications" },
            new Category { Id = 2, Name = "Data Science", Slug = "data-science", Description = "Machine learning, analytics, and data engineering" },
            new Category { Id = 3, Name = "DevOps", Slug = "devops", Description = "CI/CD, infrastructure as code, and platform engineering" },
            new Category { Id = 4, Name = "Cybersecurity", Slug = "cybersecurity", Description = "Application security, penetration testing, and compliance" },
            new Category { Id = 5, Name = "Cloud Architecture", Slug = "cloud-architecture", Description = "AWS, Azure, GCP, and multi-cloud solutions" },
            new Category { Id = 6, Name = "Game Development", Slug = "game-development", Description = "Unity, Unreal, and indie game development" },
            new Category { Id = 7, Name = "AI & Machine Learning", Slug = "ai-ml", Description = "Neural networks, NLP, computer vision, and generative AI" },
            new Category { Id = 8, Name = "Mobile Development", Slug = "mobile-development", Description = "iOS, Android, and cross-platform mobile apps" },
            new Category { Id = 9, Name = "Database Administration", Slug = "database-administration", Description = "SQL, NoSQL, performance tuning, and data modeling" },
            new Category { Id = 10, Name = "UI/UX Design", Slug = "ui-ux-design", Description = "User experience research, interface design, and prototyping" }
        );
    }
}
