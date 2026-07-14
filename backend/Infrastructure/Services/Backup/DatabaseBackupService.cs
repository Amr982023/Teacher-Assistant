using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.ServicesInterfaces;
using Application.Settings;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services.Backup
{
    /// <summary>
    /// SQL Server native backup using T-SQL BACKUP DATABASE.
    /// Persists the last backup timestamp to "last_backup.txt" inside
    /// OutputPath so the app only backs up once per (roughly) 23-hour
    /// window, no matter how many times it is restarted.
    /// Retention policy deletes .bak files older than BackupSettings.RetentionDays.
    /// </summary>
    public class DatabaseBackupService : IDatabaseBackupService
    {
        private readonly IConfiguration _configuration;
        private readonly BackupSettings _settings;
        private readonly ILogger<DatabaseBackupService> _logger;

        private const string TimestampFileName = "last_backup.txt";
        private const double MinHoursBetweenBackups = 23.0;

        public DatabaseBackupService(IConfiguration configuration, IOptions<BackupSettings> settings,
            ILogger<DatabaseBackupService> logger)
        {
            _configuration = configuration;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<string> CreateBackupAsync(CancellationToken ct = default)
        {
            Directory.CreateDirectory(_settings.OutputPath);

            var timestampFile = Path.Combine(_settings.OutputPath, TimestampFileName);

            if (File.Exists(timestampFile))
            {
                var raw = await File.ReadAllTextAsync(timestampFile, ct);
                if (DateTime.TryParse(raw, out var lastBackup))
                {
                    var elapsed = DateTime.UtcNow - lastBackup;
                    if (elapsed.TotalHours < MinHoursBetweenBackups)
                    {
                        _logger.LogInformation(
                            "Backup skipped — last backup was {Hours:F1}h ago (minimum gap: {Min}h).",
                            elapsed.TotalHours, MinHoursBetweenBackups);
                        return string.Empty;
                    }
                }
            }

            var connectionString = _configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("DefaultConnection not found in configuration.");

            var builder = new SqlConnectionStringBuilder(connectionString);
            var databaseName = builder.InitialCatalog;

            if (string.IsNullOrWhiteSpace(databaseName))
                throw new InvalidOperationException(
                    "Cannot determine database name from connection string. Ensure 'Initial Catalog' is specified.");

            var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var fileName = $"CenterApp_{stamp}.bak";
            var fullPath = Path.Combine(_settings.OutputPath, fileName);

            var sql = $"""
                BACKUP DATABASE [{databaseName}]
                TO DISK = @BackupPath
                WITH COMPRESSION, STATS = 10, NAME = N'CenterApp Scheduled Backup';
                """;

            _logger.LogInformation("Starting backup of [{Database}] → {Path}", databaseName, fullPath);

            await using var connection = new SqlConnection(connectionString);
            connection.InfoMessage += (_, e) => _logger.LogDebug("Backup progress: {Message}", e.Message);
            await connection.OpenAsync(ct);

            await using var command = new SqlCommand(sql, connection) { CommandTimeout = 600 };
            command.Parameters.AddWithValue("@BackupPath", fullPath);
            await command.ExecuteNonQueryAsync(ct);

            await File.WriteAllTextAsync(timestampFile, DateTime.UtcNow.ToString("O"), ct);

            var fileInfo = new FileInfo(fullPath);
            _logger.LogInformation("Backup completed: {FileName} ({SizeMB:F1} MB)", fileName,
                fileInfo.Length / 1_048_576.0);

            return fullPath;
        }

        public Task<int> ApplyRetentionPolicyAsync(CancellationToken ct = default)
        {
            if (!Directory.Exists(_settings.OutputPath))
                return Task.FromResult(0);

            var cutoff = DateTime.UtcNow.AddDays(-_settings.RetentionDays);
            var deleted = 0;

            foreach (var file in Directory.EnumerateFiles(_settings.OutputPath, "*.bak"))
            {
                ct.ThrowIfCancellationRequested();
                var info = new FileInfo(file);
                if (info.CreationTimeUtc >= cutoff) continue;

                try
                {
                    info.Delete();
                    deleted++;
                    _logger.LogInformation("Retention: deleted old backup {File}", info.Name);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Retention: failed to delete {File}", info.FullName);
                }
            }

            return Task.FromResult(deleted);
        }

        public IReadOnlyList<BackupFileInfo> ListBackups()
        {
            if (!Directory.Exists(_settings.OutputPath))
                return Array.Empty<BackupFileInfo>();

            return Directory.EnumerateFiles(_settings.OutputPath, "*.bak")
                .Select(f => new FileInfo(f))
                .OrderByDescending(f => f.CreationTimeUtc)
                .Select(f => new BackupFileInfo(f.Name, f.Length, f.CreationTimeUtc))
                .ToList();
        }
    }
}
