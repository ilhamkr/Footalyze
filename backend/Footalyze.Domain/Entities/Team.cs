using Footalyze.Domain.Common;
using Footalyze.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Footalyze.Domain.Entities
{
    public class Team : BaseEntity
    {
        public string TeamName { get; set; } = string.Empty;
        public string? ShortName { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public int? FoundedYear { get; set; }
        public string? LogoUrl { get; set; }
        public TeamType TeamType { get; set; }

        public ICollection<PlayerTeam> PlayerTeams { get; set; } = new List<PlayerTeam>();
        public ICollection<Match> HomeMatches { get; set; } = new List<Match>();
        public ICollection<Match> AwayMatches { get; set; } = new List<Match>();
        public ICollection<MatchPlayer> MatchPlayers { get; set; } = new List<MatchPlayer>();
    }
}
