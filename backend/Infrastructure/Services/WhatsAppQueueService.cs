using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Application.ServicesInterfaces;
using Application.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Infrastructure.Services
{
    /// <summary>
    /// Sends WhatsApp messages by writing JSON files to a shared queue folder.
    /// A companion desktop helper (running on the same machine, watching the
    /// same folder) picks up each file and sends it via WhatsApp Desktop +
    /// UI automation. See appsettings.json → "WhatsApp" for configuration.
    /// </summary>
    public sealed class WhatsAppQueueService : IWhatsAppService
    {
        private readonly WhatsAppSettings _settings;
        private readonly ILogger<WhatsAppQueueService> _logger;

        public WhatsAppQueueService(IOptions<WhatsAppSettings> settings, ILogger<WhatsAppQueueService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public Task SendAsync(string phone, string message)
            => SendBulkAsync(new[] { (phone, message) });

        public async Task SendBulkAsync(IEnumerable<(string phone, string message)> messages)
        {
            var list = messages?.ToList() ?? new List<(string phone, string message)>();
            if (list.Count == 0)
            {
                _logger.LogWarning("[WhatsApp] SendBulkAsync called with empty list.");
                return;
            }

            Directory.CreateDirectory(_settings.QueueFolder);

            _logger.LogInformation("[WhatsApp] Queuing {Count} message(s) to {Folder}", list.Count, _settings.QueueFolder);

            for (int i = 0; i < list.Count; i++)
            {
                var (phone, message) = list[i];

                string normalized;
                try
                {
                    normalized = NormalizePhone(phone);
                }
                catch (ArgumentException ex)
                {
                    _logger.LogWarning("[WhatsApp] Skipping invalid phone '{Phone}': {Reason}", phone, ex.Message);
                    continue;
                }

                try
                {
                    await QueueOneAsync(_settings.QueueFolder, normalized, message);
                    _logger.LogInformation("[WhatsApp] Queued → {Phone} ({Index}/{Total})", normalized, i + 1, list.Count);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "[WhatsApp] Failed to queue → {Phone}: {Reason}", normalized, ex.Message);
                }

                if (i < list.Count - 1)
                    await Task.Delay(_settings.BetweenMessageDelayMs);
            }

            _logger.LogInformation("[WhatsApp] All messages queued.");
        }

        private static async Task QueueOneAsync(string folder, string phone, string message)
        {
            var payload = new { id = Guid.NewGuid().ToString(), phone, message };
            var json = JsonSerializer.Serialize(payload);
            var fileName = $"send_{DateTime.UtcNow:yyyyMMddHHmmss}_{Guid.NewGuid():N}.json";
            await File.WriteAllTextAsync(Path.Combine(folder, fileName), json);
        }

        private string NormalizePhone(string phone)
        {
            var digits = new string(phone.Where(char.IsDigit).ToArray());

            if (string.IsNullOrEmpty(digits))
                throw new ArgumentException("Phone number contains no digits.", nameof(phone));

            // Egyptian local format: 01xxxxxxxxx (11 digits) → 201xxxxxxxxx
            if (digits.Length == 11 && digits.StartsWith("01"))
                digits = "2" + digits;

            if (digits.Length < 10)
                _logger.LogWarning("[WhatsApp] Unusually short phone after normalisation: {Phone}", digits);

            return digits;
        }
    }
}
