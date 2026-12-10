using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Api.Middleware;
using Api.Security;
using Application.DependencyInjection;
using Application.Services;
using Application.ServicesInterfaces;
using Application.Settings;
using Domain.Common.Roles;
using Domain.Interfaces.UOW;
using Infrastructure;
using Infrastructure.DependencyInjection;
using Infrastructure.Repository.UOW;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql.EntityFrameworkCore.PostgreSQL;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Settings
// ---------------------------------------------------------------------------
var emailSettings = new EmailSettings();
builder.Configuration.GetSection("EmailSettings").Bind(emailSettings);

var centerSettings = new CenterSettings();
builder.Configuration.GetSection("CenterSettings").Bind(centerSettings);
builder.Services.AddSingleton(centerSettings);

var jwtSettings = new JwtSettings();
builder.Configuration.GetSection("Jwt").Bind(jwtSettings);

// ---------------------------------------------------------------------------
// Persistence
// ---------------------------------------------------------------------------
var databaseProvider = builder.Configuration.GetValue<string>("DatabaseProvider") ?? "MSSQL";
var connectionString = databaseProvider.ToUpper() == "POSTGRESQL"
    ? builder.Configuration.GetConnectionString("PostgreSQL")
    : builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<CenterDbContext>(options =>
{
    if (databaseProvider.ToUpper() == "POSTGRESQL")
    {
        options.UseNpgsql(connectionString, npgsqlOptions =>
            npgsqlOptions.MigrationsAssembly("Infrastructure.PostgreSQL.Migrations"));
    }
    else
    {
        options.UseSqlServer(connectionString);
    }
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
// ---------------------------------------------------------------------------
// Application services (business logic, already implemented in the original
// WinForms Presentation layer — reused as-is) + new Auth/Role services.
// ---------------------------------------------------------------------------
builder.Services.AddApplicationServices();

// Infrastructure: password hashing, JWT issuing, Email/WhatsApp notifications,
// SQL Server backup worker, license activation.
builder.Services.AddInfrastructure(emailSettings, builder.Configuration);

// ---------------------------------------------------------------------------
// Auth: JWT bearer + bitwise-permission policies
// ---------------------------------------------------------------------------
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(2)
        };
    });

builder.Services.AddSingleton<IAuthorizationHandler, PermissionAuthorizationHandler>();
builder.Services.AddAuthorization(options =>
{
    // One policy per permission bit, so [RequirePermission(Permissions.X)] just works.
    foreach (var permission in Permissions.All)
    {
        options.AddPolicy(RequirePermissionAttribute.PolicyName(permission.Value),
            policy => policy.Requirements.Add(new PermissionRequirement(permission.Value)));
    }
});

// ---------------------------------------------------------------------------
// MVC / Swagger / CORS
// ---------------------------------------------------------------------------
builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        o.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Center App API",
        Version = "v1",
        Description = "Teacher-assistant / language-center management API — by Novexus Solutions."
    });

    var jwtScheme = new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Scheme = "bearer",
        BearerFormat = "JWT",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Description = "Paste the JWT access token (without the word 'Bearer')."
    };
    c.AddSecurityDefinition("Bearer", jwtScheme);
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        { new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            { Reference = new Microsoft.OpenApi.Models.OpenApiReference { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "Bearer" } },
          Array.Empty<string>() }
    });
});

const string CorsPolicy = "DefaultCors";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy =>
    {
        var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                      ?? new[] { "http://localhost:5173" };
        policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// ---------------------------------------------------------------------------
// Ensure the SQL Server database + schema exist before serving traffic.
// (Prefer `dotnet ef database update` in production; this is a convenience
// fallback so a freshly-cloned single-exe still boots against a blank server.)
// ---------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CenterDbContext>();
    db.Database.Migrate();
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(CorsPolicy);

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseMiddleware<LicenseMiddleware>();
app.UseAuthorization();

app.MapControllers();

// SPA fallback: any route that isn't an API call or a real static file serves
// the React app's index.html, so client-side routing (React Router) works
// when the user refreshes on a deep link like /students/42.
app.MapFallbackToFile("index.html");

app.Run();
