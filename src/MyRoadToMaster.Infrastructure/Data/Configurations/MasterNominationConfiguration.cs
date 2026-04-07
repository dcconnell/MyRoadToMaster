using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyRoadToMaster.Core.Models.Entities;

namespace MyRoadToMaster.Infrastructure.Data.Configurations;

public class MasterNominationConfiguration : IEntityTypeConfiguration<MasterNomination>
{
    public void Configure(EntityTypeBuilder<MasterNomination> builder)
    {
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Reason).HasMaxLength(1000).IsRequired();
        builder.Property(n => n.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(n => new { n.NomineeId, n.CategoryId, n.Status });

        builder.HasOne(n => n.Nominee)
            .WithMany()
            .HasForeignKey(n => n.NomineeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(n => n.Nominator)
            .WithMany()
            .HasForeignKey(n => n.NominatorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(n => n.Category)
            .WithMany()
            .HasForeignKey(n => n.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
