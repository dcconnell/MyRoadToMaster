using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyRoadToMaster.Core.Models.Entities;

namespace MyRoadToMaster.Infrastructure.Data.Configurations;

public class MasterVoteConfiguration : IEntityTypeConfiguration<MasterVote>
{
    public void Configure(EntityTypeBuilder<MasterVote> builder)
    {
        builder.HasKey(v => v.Id);
        builder.HasIndex(v => new { v.NominationId, v.VoterId }).IsUnique();

        builder.HasOne(v => v.Nomination)
            .WithMany(n => n.Votes)
            .HasForeignKey(v => v.NominationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(v => v.Voter)
            .WithMany()
            .HasForeignKey(v => v.VoterId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
