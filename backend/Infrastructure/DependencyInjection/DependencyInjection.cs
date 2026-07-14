using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Email;
using Application.ServicesInterfaces;
using Application.ServicesInterfaces.Email;
using Application.ServicesInterfaces.Security;
using Application.Settings;
using Infrastructure.Security;
using Infrastructure.Services;
using Infrastructure.Services.Backup;
using Infrastructure.Services.License;
using Infrastructure.Services.Security;
using Infrastructure.Workers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services, EmailSettings emailSettings, IConfiguration configuration)
        {
            // Security
            services.AddSingleton<IPasswordHasher, PasswordHasher>();

            // Options
            services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
            services.Configure<BackupSettings>(configuration.GetSection("Backup"));
            services.Configure<WhatsAppSettings>(configuration.GetSection("WhatsApp"));

            // Email
            services.AddSingleton(emailSettings);
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<EmailNotificationService>();

            // Auth / RBAC
            services.AddScoped<IJwtService, JwtService>();

            // Notifications (SMTP-first, then WhatsApp)
            services.AddScoped<IWhatsAppService, WhatsAppQueueService>();
            services.AddScoped<INotificationService, NotificationService>();

            // Database backup (SQL Server native BACKUP DATABASE)
            services.AddScoped<IDatabaseBackupService, DatabaseBackupService>();
            services.AddHostedService<DatabaseBackupWorker>();

            // Licensing (machine-locked activation)
            services.AddSingleton<ILicenseService, LicenseService>();

            return services;
        }
    }
}

