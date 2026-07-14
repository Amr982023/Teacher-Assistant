using System;
using System.Threading;
using System.Threading.Tasks;
using Application.ServicesInterfaces;
using Application.Settings;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Workers
{
    public class DatabaseBackupWorker : BackgroundService
    {
        private readonly IServiceProvider _services;
        private readonly ILogger<DatabaseBackupWorker> _logger;
        private readonly TimeSpan _interval;

        public DatabaseBackupWorker(IServiceProvider services, IOptions<BackupSettings> settings,
            ILogger<DatabaseBackupWorker> logger)
        {
            _services = services;
            _logger = logger;
            _interval = TimeSpan.FromHours(Math.Max(1, settings.Value.IntervalHours));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("DatabaseBackupWorker started. Interval: every {Hours:F0}h.", _interval.TotalHours);

            while (!stoppingToken.IsCancellationRequested)
            {
                await RunCycleAsync(stoppingToken);
                try
                {
                    await Task.Delay(_interval, stoppingToken);
                }
                catch (TaskCanceledException)
                {
                    break;
                }
            }

            _logger.LogInformation("DatabaseBackupWorker stopped.");
        }

        private async Task RunCycleAsync(CancellationToken ct)
        {
            try
            {
                using var scope = _services.CreateScope();
                var svc = scope.ServiceProvider.GetRequiredService<IDatabaseBackupService>();
                var path = await svc.CreateBackupAsync(ct);
                if (!string.IsNullOrEmpty(path))
                {
                    var deleted = await svc.ApplyRetentionPolicyAsync(ct);
                    if (deleted > 0)
                        _logger.LogInformation("Retention: {Count} old backup(s) removed.", deleted);
                }
            }
            catch (OperationCanceledException)
            {
                // normal shutdown
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DatabaseBackupWorker cycle failed. Will retry next interval.");
            }
        }
    }
}
