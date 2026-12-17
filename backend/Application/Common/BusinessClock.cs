using System;
using Application.Settings;

namespace Application.Common
{
    public sealed class BusinessClock : IBusinessClock
    {
        private readonly TimeZoneInfo _timeZone;

        public BusinessClock(CenterSettings settings)
        {
            TimeZoneId = string.IsNullOrWhiteSpace(settings.TimeZoneId) ? "Africa/Cairo" : settings.TimeZoneId.Trim();
            _timeZone = Resolve(TimeZoneId);
        }

        public string TimeZoneId { get; }

        public DateTime UtcNow => DateTime.UtcNow;

        public DateOnly Today => ToBusinessDate(UtcNow);

        public DateOnly ToBusinessDate(DateTime utc)
        {
            var normalised = utc.Kind == DateTimeKind.Utc ? utc : DateTime.SpecifyKind(utc, DateTimeKind.Utc);
            var local = TimeZoneInfo.ConvertTimeFromUtc(normalised, _timeZone);
            return DateOnly.FromDateTime(local);
        }

        public DateTime StartOfDayUtc(DateOnly day)
        {
            var localMidnight = day.ToDateTime(TimeOnly.MinValue);

            // A DST transition can make local midnight invalid or ambiguous.
            // Resolve forward an hour rather than throwing inside a money path.
            while (_timeZone.IsInvalidTime(localMidnight))
                localMidnight = localMidnight.AddHours(1);

            return TimeZoneInfo.ConvertTimeToUtc(
                DateTime.SpecifyKind(localMidnight, DateTimeKind.Unspecified), _timeZone);
        }

        public DateTime EndOfDayUtcExclusive(DateOnly day) => StartOfDayUtc(day.AddDays(1));

        private static TimeZoneInfo Resolve(string id)
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(id);
            }
            catch (TimeZoneNotFoundException)
            {
                // Windows hosts use different ids for the same zone.
                try { return TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time"); }
                catch (TimeZoneNotFoundException) { return TimeZoneInfo.Utc; }
            }
            catch (InvalidTimeZoneException)
            {
                return TimeZoneInfo.Utc;
            }
        }
    }
}
