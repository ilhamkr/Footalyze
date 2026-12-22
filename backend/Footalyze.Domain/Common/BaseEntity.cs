using System;
using System.Collections.Generic;
using System.Text;

namespace Footalyze.Domain.Common
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

        public DateTimeOffset? UpdatedAt {  get; set; }
    }
}
