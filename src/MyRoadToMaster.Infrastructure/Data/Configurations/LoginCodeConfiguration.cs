using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyRoadToMaster.Core.Models.Entities;

namespace MyRoadToMaster.Infrastructure.Data.Configurations;

public class LoginCodeConfiguration : IEntityTypeConfiguration<LoginCode>
{
    public void Configure(EntityTypeBuilder<LoginCode> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Code).HasMaxLength(6).IsRequired();
        builder.Property(c => c.UserId).IsRequired();

        builder.HasIndex(c => new { c.UserId, c.Code, c.ExpiresAt });

        builder.HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
