using Footalyze.Domain.Common;
using Footalyze.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using MatchType = Footalyze.Domain.Enums.MatchType;

namespace Footalyze.Domain.Entities
{
    public class Match : BaseEntity
    {
        public int HomeTeamId { get; set; }
        public Team HomeTeam { get; set; } = null!;
        public int AwayTeamId { get; set; }
        public Team AwayTeam { get; set; } = null!;
        public DateTimeOffset? KickoffAt { get; set; }
        public int? HomeScore { get; set; }
        public int? AwayScore { get; set; }
        public string? Venue { get; set; }
        public int? DurationMinutes { get; set; }
        public MatchType MatchType { get; set; }
        public MatchStatus MatchStatus { get; set; }

        public ICollection<MatchPlayer> MatchPlayers { get; set; } = new List<MatchPlayer>();
    }
}
