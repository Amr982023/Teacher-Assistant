namespace Application.Settings
{
    public class JwtSettings
    {
        public string Secret { get; set; } = default!;
        public string Issuer { get; set; } = "NovexusSolutions.CenterApp";
        public string Audience { get; set; } = "NovexusSolutions.CenterApp.Client";
        public int ExpiryMinutes { get; set; } = 480;
    }
}
