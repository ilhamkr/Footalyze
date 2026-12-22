using Footalyze.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Footalyze.Domain.Entities
{
    public class PlayerTeam : BaseEntity
    {
        public int PlayerId { get; set; }
        public Player Player { get; set; } = null!;
        public int TeamId { get; set; }
        public Team Team { get; set; } = null!;
        public int? JersejNumber { get; set; }
        public DateOnly? JoinedAt { get; set; }
        public DateOnly? LeftAt { get; set; }
    }
}
