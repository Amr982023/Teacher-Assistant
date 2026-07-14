namespace Application.Settings
{
    public class BackupSettings
    {
        public string OutputPath { get; set; } = "Backups";
        public int RetentionDays { get; set; } = 14;
        public double IntervalHours { get; set; } = 24;
    }
}
