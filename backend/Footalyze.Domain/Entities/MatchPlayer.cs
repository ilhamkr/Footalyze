using Footalyze.Domain.Common;
using Footalyze.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Footalyze.Domain.Entities
{
    public class MatchPlayer : BaseEntity
    {
        public int MatchId { get; set; }
        public Match Match { get; set; }
        public int PlayerId { get; set; }
        public Player Player { get; set; }
        public int TeamId { get; set; }
        public Team Team { get; set; }
        public int? JerseyNumber { get; set; }
        public PlayerPosition Position { get; set; }
        public bool? IsStarter { get; set; }
        public int? MinutesPlayed { get; set; }
    }
}
