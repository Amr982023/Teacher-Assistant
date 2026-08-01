using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public enum DigestFrequency { Daily, Weekly }

    public class DigestSetting
    {
        public int Id { get; private set; }
        public bool Enabled { get; private set; }
        public DigestFrequency Frequency { get; private set; }
        public int HourOfDay { get; private set; }          // 0-23, local server time
        public System.DayOfWeek DayOfWeek { get; private set; } // only used when Frequency == Weekly
        public System.DateTime? LastRunAt { get; private set; }

        private DigestSetting() { }

        public static DigestSetting CreateDefault() => new DigestSetting
        {
            Enabled = false,
            Frequency = DigestFrequency.Weekly,
            HourOfDay = 8,
            DayOfWeek = System.DayOfWeek.Sunday,
        };

        public void Update(bool enabled, DigestFrequency frequency, int hourOfDay, System.DayOfWeek dayOfWeek)
        {
            Enabled = enabled;
            Frequency = frequency;
            HourOfDay = hourOfDay;
            DayOfWeek = dayOfWeek;
        }

        public void MarkRun(System.DateTime when) => LastRunAt = when;
    }
}
