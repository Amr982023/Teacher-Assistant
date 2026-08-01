using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Models;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Configurations
{
    public class DigestSettingConfiguration : IEntityTypeConfiguration<DigestSetting>
    {
        public void Configure(EntityTypeBuilder<DigestSetting> builder)
        {
            builder.HasKey(x => x.Id);
            builder.HasData(new
            {
                Id = 1,
                Enabled = false,
                Frequency = DigestFrequency.Weekly,
                HourOfDay = 8,
                DayOfWeek = System.DayOfWeek.Sunday,
                LastRunAt = (System.DateTime?)null
            });
        }
    }
}
