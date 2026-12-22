using System;
using System.Collections.Generic;
using System.Text;

namespace Footalyze.Domain.Enums
{
    public enum MatchStatus
    {
        Unknown = 0,
        Scheduled = 1,
        InProgress = 2,
        Finished = 3,
        Postponed = 4,
        Cancelled = 5,
        Abandoned = 6
    }
}
