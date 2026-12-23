using Footalyze.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Footalyze.Infrastructure.Persistence.Configurations
{
    public class PlayerConfiguration : IEntityTypeConfiguration<Player>
    {
        public void Configure(EntityTypeBuilder<Player> builder)
        {
            builder.Property(p => p.FirstName).HasMaxLength(100);

            builder.Property(p => p.LastName).HasMaxLength(100);

            builder.Property(p => p.Nationality).HasMaxLength(100);

            builder.Property(p => p.WeightKg).HasPrecision(5,2);

            builder.Property(p => p.ProfileImageUrl).HasMaxLength(2048);
        }
    }
}
