using Footalyze.Domain.Common;
using Footalyze.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Footalyze.Domain.Entities
{
    public class Player : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateOnly? DateOfBirth { get; set; }
        public string? Nationality { get; set; }
        public int? HeightCm { get; set; }
        public decimal? WeightKg { get; set; }
        public PreferredFoot PreferredFoot { get; set; }
        public PlayerPosition PlayerPosition { get; set; }  
        public string? ProfileImageUrl { get; set; }
        
        public ICollection<PlayerTeam> PlayerTeams { get; set; } = new List<PlayerTeam>();
        public ICollection<MatchPlayer> MatchPlayers { get; set; } = new List<MatchPlayer>();
    }
}
