using System.Threading.Tasks;

namespace BeEspectro.Services
{
    public interface ISmsService
    {
        Task<(bool ok, string response)> SendAsync(string toE164, string message);
    }

    public interface IWhatsAppService
    {
        Task<(bool ok, string response)> SendTextAsync(string toWhatsAppE164, string message);
    }

    public interface IVoiceService
    {
        Task<(bool ok, string response)> CallTtsAsync(string toE164, string text);
    }
}
