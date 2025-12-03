using System.Threading.Tasks;

namespace BeEspectro.Services
{
    public class NoopSmsService : ISmsService
    {
        public Task<(bool ok, string response)> SendAsync(string toE164, string message)
            => Task.FromResult((true, $"noop-sms ok to {toE164}"));
    }

    public class NoopWhatsAppService : IWhatsAppService
    {
        public Task<(bool ok, string response)> SendTextAsync(string toWhatsAppE164, string message)
            => Task.FromResult((true, $"noop-wa ok to {toWhatsAppE164}"));
    }

    public class NoopVoiceService : IVoiceService
    {
        public Task<(bool ok, string response)> CallTtsAsync(string toE164, string text)
            => Task.FromResult((true, $"noop-voice ok to {toE164}"));
    }
}
