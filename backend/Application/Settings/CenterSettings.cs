using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Settings
{
    public class CenterSettings
    {
        public string CenterName { get; set; } = "Center Management System";

        /// <summary>
        /// The timezone the centre actually lives in. Money, drawer sessions and every
        /// "today"/"this month" boundary are computed in it. IANA id on Linux, resolved
        /// to its Windows equivalent when the host uses Windows zone ids.
        /// </summary>
        public string TimeZoneId { get; set; } = "Africa/Cairo";

        /// <summary>ISO currency code used by the front end for every amount.</summary>
        public string Currency { get; set; } = "EGP";
    }
}
