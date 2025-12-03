using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Exceptions;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace BeEspectro.Services
{
    public class TwilioSettings
    {
        public string? AccountSid { get; set; }
        public string? AuthToken { get; set; }

        // Números “from”
        public string? FromSms { get; set; }        // +15551234567
        public string? FromWhatsApp { get; set; }   // whatsapp:+14155238886 (sandbox) ou whatsapp:+55...
        public string? FromVoice { get; set; }      // +15551234567 habilitado para voz

        // Para voz com TTS via TwiML simples
        public string? VoiceCallerIdName { get; set; }
    }

    // ---------------- SMS ----------------
    public class TwilioSmsService : ISmsService
    {
        private readonly TwilioSettings _cfg;
        public TwilioSmsService(IOptions<TwilioSettings> cfg)
        {
            _cfg = cfg.Value ?? new TwilioSettings();
            if (!string.IsNullOrWhiteSpace(_cfg.AccountSid) && !string.IsNullOrWhiteSpace(_cfg.AuthToken))
                TwilioClient.Init(_cfg.AccountSid, _cfg.AuthToken);
        }

        public async Task<(bool ok, string response)> SendAsync(string toE164, string message)
        {
            try
            {
                var msg = await MessageResource.CreateAsync(new CreateMessageOptions(new PhoneNumber(toE164))
                {
                    From = new PhoneNumber(_cfg.FromSms),
                    Body = message
                });

                // MessageResource tem ErrorCode/ErrorMessage
                if (msg.ErrorCode.HasValue)
                    return (false, $"twilio-sms-error {msg.ErrorCode}: {msg.ErrorMessage}");

                return (true, $"sid={msg.Sid}, status={msg.Status}");
            }
            catch (ApiException ex)
            {
                return (false, $"twilio-sms-api {ex.Code}: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"twilio-sms-ex {ex.Message}");
            }
        }
    }

    // -------------- WhatsApp --------------
    public class TwilioWhatsAppService : IWhatsAppService
    {
        private readonly TwilioSettings _cfg;
        public TwilioWhatsAppService(IOptions<TwilioSettings> cfg)
        {
            _cfg = cfg.Value ?? new TwilioSettings();
            if (!string.IsNullOrWhiteSpace(_cfg.AccountSid) && !string.IsNullOrWhiteSpace(_cfg.AuthToken))
                TwilioClient.Init(_cfg.AccountSid, _cfg.AuthToken);
        }

        public async Task<(bool ok, string response)> SendTextAsync(string toWhatsAppE164, string message)
        {
            try
            {
                var to = new PhoneNumber($"whatsapp:{toWhatsAppE164}");
                var from = new PhoneNumber(_cfg.FromWhatsApp); // ex: "whatsapp:+14155238886"

                var msg = await MessageResource.CreateAsync(new CreateMessageOptions(to)
                {
                    From = from,
                    Body = message
                });

                if (msg.ErrorCode.HasValue)
                    return (false, $"twilio-wa-error {msg.ErrorCode}: {msg.ErrorMessage}");

                return (true, $"sid={msg.Sid}, status={msg.Status}");
            }
            catch (ApiException ex)
            {
                return (false, $"twilio-wa-api {ex.Code}: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"twilio-wa-ex {ex.Message}");
            }
        }
    }

    // ---------------- Voice (TTS) ----------------
    public class TwilioVoiceService : IVoiceService
    {
        private readonly TwilioSettings _cfg;
        public TwilioVoiceService(IOptions<TwilioSettings> cfg)
        {
            _cfg = cfg.Value ?? new TwilioSettings();
            if (!string.IsNullOrWhiteSpace(_cfg.AccountSid) && !string.IsNullOrWhiteSpace(_cfg.AuthToken))
                TwilioClient.Init(_cfg.AccountSid, _cfg.AuthToken);
        }

        public async Task<(bool ok, string response)> CallTtsAsync(string toE164, string text)
        {
            try
            {
                // TwiML inline simples para dizer o texto
                var twiml =
                    $"<Response><Say voice=\"alice\">{System.Net.WebUtility.HtmlEncode(text)}</Say></Response>";

                var call = await CallResource.CreateAsync(new CreateCallOptions(
                    to: new PhoneNumber(toE164),
                    from: new PhoneNumber(_cfg.FromVoice))
                {
                    Twiml = new Twiml(twiml)
                });

                // CallResource NÃO possui ErrorCode. Se chegou aqui, a criação foi aceita.
                // O status final (completed/failed) vem depois via webhooks; aqui retornamos o SID.
                return (true, $"sid={call.Sid}, status={call.Status}");
            }
            catch (ApiException ex)
            {
                // Quando a Twilio rejeita a criação (ex.: número inválido), cai aqui
                return (false, $"twilio-voice-api {ex.Code}: {ex.Message}");
            }
            catch (Exception ex)
            {
                return (false, $"twilio-voice-ex {ex.Message}");
            }
        }
    }
}
