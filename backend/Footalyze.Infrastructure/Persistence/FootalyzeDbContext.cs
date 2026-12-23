using Footalyze.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Footalyze.Infrastructure.Persistence
{
    public class FootalyzeDbContext : DbContext
    {
        public FootalyzeDbContext(DbContextOptions<FootalyzeDbContext>options) : base(options) { }

        public DbSet<Player> Players {  get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<PlayerTeam> PlayerTeams { get; set; }
        public DbSet<Match> Matches { get; set; }
        public DbSet<MatchPlayer> MatchPlayers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(FootalyzeDbContext).Assembly);
        }
    }
}
