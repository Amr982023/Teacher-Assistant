using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.ServicesInterfaces
{
    /// <summary>
    /// Queues WhatsApp messages for delivery by the desktop "WhatsApp Helper"
    /// companion process, which watches the queue folder and sends each
    /// message through WhatsApp Desktop (this mirrors the pattern already
    /// used successfully in the LinguaCore project).
    /// </summary>
    public interface IWhatsAppService
    {
        Task SendAsync(string phone, string message);
        Task SendBulkAsync(IEnumerable<(string phone, string message)> messages);
    }
}
