using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class NotificationSetting
    {
        public int Id { get; private set; }
        public string Key { get; private set; } = default!;
        public string DisplayName { get; private set; } = default!;
        public bool Enabled { get; private set; }

        private NotificationSetting() { }

        public static NotificationSetting Create(string key, string displayName, bool enabled = true)
            => new NotificationSetting { Key = key, DisplayName = displayName, Enabled = enabled };

        public void SetEnabled(bool enabled) => Enabled = enabled;
    }
}
