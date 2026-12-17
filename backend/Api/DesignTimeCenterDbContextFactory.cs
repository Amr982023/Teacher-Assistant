using System;
using System.IO;
using Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Api
{
    /// <summary>
    /// Used only by the EF command line (`dotnet ef ...`), never at runtime.
    ///
    /// It reads the real connection string from appsettings so that
    /// `dotnet ef database update` targets the database you configured, not a
    /// placeholder. `dotnet ef migrations add` only builds the model and never opens
    /// a connection, so it works with no database present.
    ///
    /// Which database it hits therefore depends on the environment you run it in:
    /// run it from backend/Api with the production settings and it will update
    /// production, so take the backup first.
    /// </summary>
    public class DesignTimeCenterDbContextFactory : IDesignTimeDbContextFactory<CenterDbContext>
    {
        public CenterDbContext CreateDbContext(string[] args)
        {
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");

            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true)
                .AddJsonFile($"appsettings.{environment}.json", optional: true)
                .AddEnvironmentVariables()
                .Build();

            var provider = configuration.GetValue<string>("DatabaseProvider") ?? "MSSQL";
            var isPostgres = provider.ToUpperInvariant() == "POSTGRESQL";

            var connectionString = isPostgres
                ? configuration.GetConnectionString("PostgreSQL")
                : configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                connectionString = isPostgres
                    ? "Host=localhost;Database=design_time_only;Username=design;Password=design"
                    : "Server=.;Database=design_time_only;Trusted_Connection=True;TrustServerCertificate=True";
            }

            var builder = new DbContextOptionsBuilder<CenterDbContext>();

            if (isPostgres)
                builder.UseNpgsql(connectionString, npgsql =>
                    npgsql.MigrationsAssembly("Infrastructure.PostgreSQL.Migrations"));
            else
                builder.UseSqlServer(connectionString);

            return new CenterDbContext(builder.Options);
        }
    }
}
