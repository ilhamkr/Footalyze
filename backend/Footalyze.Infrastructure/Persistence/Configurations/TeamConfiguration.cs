using Footalyze.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Footalyze.Infrastructure.Persistence.Configurations
{
    public class TeamConfiguration : IEntityTypeConfiguration<Team>
    {
         public void Configure(EntityTypeBuilder<Team> builder)
         {
             builder.Property(p => p.TeamName).HasMaxLength(150);

             builder.Property(p => p.ShortName).HasMaxLength(10);

             builder.Property(p => p.Country).HasMaxLength(100);

             builder.Property(p => p.City).HasPrecision(5, 2);

             builder.Property(p => p.LogoUrl).HasMaxLength(2048);
         }

    }
}
