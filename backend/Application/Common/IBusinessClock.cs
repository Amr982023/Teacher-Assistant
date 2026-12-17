using System;

namespace Application.Common
{
    /// <summary>
    /// One place that decides what "today" means for money.
    ///
    /// Everything financial is stored in UTC, but the centre does not close its day at
    /// UTC midnight: Cairo is +2 (or +3 with daylight saving). Using DateTime.UtcNow for
    /// "this month" pushed every payment taken after local midnight into the previous
    /// day and month. A movement is given a DateOnly business date at write time, in the
    /// centre's timezone, and that date never changes afterwards.
    /// </summary>
    public interface IBusinessClock
    {
        /// <summary>The configured timezone id, for display in the UI.</summary>
        string TimeZoneId { get; }

        DateTime UtcNow { get; }

        /// <summary>Today in the centre's timezone.</summary>
        DateOnly Today { get; }

        DateOnly ToBusinessDate(DateTime utc);

        /// <summary>UTC instant of 00:00 local on the given day.</summary>
        DateTime StartOfDayUtc(DateOnly day);

        /// <summary>UTC instant of 00:00 local on the following day (exclusive upper bound).</summary>
        DateTime EndOfDayUtcExclusive(DateOnly day);
    }
}
