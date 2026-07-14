using Application.ServicesInterfaces;

namespace Api.Middleware
{
    public class LicenseMiddleware
    {
        private readonly RequestDelegate _next;

        public LicenseMiddleware(RequestDelegate next) => _next = next;

        public async Task InvokeAsync(HttpContext ctx, ILicenseService license)
        {
            var path = ctx.Request.Path.Value ?? "";
            var isApiCall = path.StartsWith("/api", StringComparison.OrdinalIgnoreCase);
            var isExempt =
                path.StartsWith("/api/auth", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/api/license", StringComparison.OrdinalIgnoreCase) ||
                path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase);

            if (isApiCall && !isExempt && !license.IsActivated())
            {
                ctx.Response.StatusCode = StatusCodes.Status451UnavailableForLegalReasons;
                ctx.Response.ContentType = "application/json";
                await ctx.Response.WriteAsJsonAsync(new
                {
                    message = "This application has not been activated. Please enter your license key.",
                    machineFingerprint = license.GetMachineFingerprint()
                });
                return;
            }

            await _next(ctx);
        }
    }
}
