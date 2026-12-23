using Footalyze.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Footalyze.Infrastructure.Persistence.Configurations
{
    public class MatchPlayerConfiguration : IEntityTypeConfiguration<MatchPlayer>
    {
        public void Configure(EntityTypeBuilder<MatchPlayer> builder)
        {
            builder.HasOne(mp => mp.Match)
                .WithMany(m => m.MatchPlayers)
                .HasForeignKey(mp => mp.MatchId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(mp => mp.Player)
                .WithMany(p => p.MatchPlayers)
                .HasForeignKey(mp => mp.PlayerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(mp => mp.Team)
                .WithMany(t => t.MatchPlayers)
                .HasForeignKey(mp => mp.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(mp => new
            {
                mp.MatchId,
                mp.PlayerId
            }).IsUnique();
        }
    }
}
