namespace Application.Settings
{
    public class WhatsAppSettings
    {
        public string QueueFolder { get; set; } = @"C:\NovexusSolutions\CenterApp\WhatsAppQueue";
        public int BetweenMessageDelayMs { get; set; } = 6000;
    }
}
