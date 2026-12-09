using Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configuration;

public class RaffleWinnerConfiguration : IEntityTypeConfiguration<RaffleWinner>
{
    public void Configure(EntityTypeBuilder<RaffleWinner> builder)
    {
        builder.HasKey(winner => winner.Id);
        // A member can win more than once when the caller does not request
        // exclusion of previous winners. History still records every draw.
        builder.HasIndex(winner => winner.MemberUserId);
        builder.HasIndex(winner => new { winner.MemberUserId, winner.Deleted });
        builder.HasIndex(winner => winner.DrawnAt);
        builder.Property(winner => winner.Deleted).HasDefaultValue(false);
        builder.HasOne<MemberUser>()
            .WithMany()
            .HasForeignKey(winner => winner.MemberUserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
