using BeEspectro.Data;
using BeEspectro.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System.Net;
using System.Security.Claims;
using System.Text;
using BeEspectro.Models;
using static BeEspectro.Models.ClassBeEspectro;
using System.Linq;
using BeEspectro.Services;

namespace BeEspectro.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SosController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IEmailService? _email;

        // serviços opcionais para entrega 
        private readonly ISmsService? _sms;
        private readonly IWhatsAppService? _wa;
        private readonly IVoiceService? _voice;

        private readonly IConfiguration _config;
        private readonly IWebHostEnvironment _env;

        // injeta _sms, _wa e _voice (todos opcionais) 
        public SosController(
            AppDbContext db,
            IEmailService? email,
            IConfiguration config,
            IWebHostEnvironment env,
            ISmsService? sms = null,
            IWhatsAppService? wa = null,
            IVoiceService? voice = null)
        {
            _db = db;
            _email = email;
            _config = config;
            _env = env;
            _sms = sms;
            _wa = wa;
            _voice = voice;
        }

        // ================= Helpers ================= 
        private string? CurrentEmail()
        {
            var email =
                User?.FindFirst("email")?.Value ??
                User?.FindFirst(ClaimTypes.Email)?.Value ??
                User?.FindFirst("preferred_username")?.Value ??
                User?.FindFirst("unique_name")?.Value ??
                User?.Identity?.Name;

            return string.IsNullOrWhiteSpace(email) ? null : email;
        }

        private static string NormalizePhone(string? p)
        {
            if (string.IsNullOrWhiteSpace(p)) return "";
            var sb = new StringBuilder(p.Length);
            foreach (var ch in p)
                if (char.IsDigit(ch)) sb.Append(ch);
            return sb.ToString();
        }

        // Converte um telefone em formato livre para E.164. 
        // Suposições: se vier com +, mantém; se vier 11 dígitos (DDD+9+número) assume BR e prefixa +55. 
        // Se vier começando por "55", prefixa +. Se vier "00", troca por +. 
        private static string? ToE164Br(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;

            var t = raw.Trim();

            // já está em E.164 
            if (t.StartsWith("+")) return t;

            // 00xx... -> +xx... 
            if (t.StartsWith("00"))
                return "+" + new string(t.Skip(2).Where(char.IsDigit).ToArray());

            // só dígitos 
            var digits = new string(t.Where(char.IsDigit).ToArray());

            if (digits.StartsWith("55"))
                return "+" + digits;

            // 11 dígitos (DDD + número de cel no BR) 
            if (digits.Length == 11)
                return "+55" + digits;

            // fallback: se tiver 10+ dígitos, ainda assume BR 
            if (digits.Length >= 10)
                return "+55" + digits;

            // não conseguimos formar algo válido 
            return null;
        }

        // ================= DTOs ================= 
        public class SosProfileDto
        {
            public string? DefaultMessage { get; set; }
            public string? FirstAidInstructions { get; set; }
            public bool? EnableVoiceActivation { get; set; }
            public bool? EnableLongPressActivation { get; set; }
            public bool? AllowOfflineQueue { get; set; }
        }

        public class SosContactCreateDto
        {
            public string Name { get; set; } = string.Empty;
            public string? Email { get; set; }
            public string? Phone { get; set; }
            public string PreferredChannel { get; set; } = "email"; // email|sms|whatsapp|call|push 
            public bool IsPrimary { get; set; } = false;
            public bool IsActive { get; set; } = true;
        }

        public class SosContactUpdateDto : SosContactCreateDto { }

        public class SosTriggerDto
        {
            public string? Message { get; set; }
            public double? Latitude { get; set; }
            public double? Longitude { get; set; }
            public double? AccuracyMeters { get; set; }
            public string TriggerSource { get; set; } = "longpress"; // longpress|voice|ui|api 
            public bool ConfirmedByUser { get; set; } = true;
        }

        // ========== IMPORTAÇÃO DO CÍRCULO ========== 
        public class CircleCandidateDto
        {
            public int Id { get; set; }                  // Id do registro em MyCircle 
            public string Name { get; set; } = "";
            public string? Email { get; set; }
            public string? Phone { get; set; }
            public bool AlreadyInContacts { get; set; }  // true se já existe um SosContact equivalente 
        }

        public class ImportCircleRequest
        {
            public List<int>? CircleIds { get; set; }
            public List<int>? Ids { get; set; }            // alias opcional 
            public List<int>? MyCircleIds { get; set; }    // alias opcional 
            public List<int>? SelectedIds { get; set; }    // alias opcional 

            public string? DefaultChannel { get; set; }    // email|whatsapp|sms|call|ligacao|3... 
            public bool MarkAsActive { get; set; } = true;
            public bool OverwriteIfExists { get; set; } = false;
        }

        // ================= Profile ================= 
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var email = CurrentEmail();
            if (email is null) return BadRequest("Email do usuário não identificado.");

            var profile = await _db.SosProfiles.AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserEmail == email);

            if (profile is null)
            {
                profile = new SosProfile
                {
                    UserEmail = email,
                    DefaultMessage = "Alerta de emergência enviado pelo BeEspectro.",
                    FirstAidInstructions = "Mantenha a calma e siga as instruções conhecidas da pessoa.",
                    EnableVoiceActivation = true,
                    EnableLongPressActivation = true,
                    AllowOfflineQueue = true
                };
            }

            return Ok(profile);
        }

        [HttpPut("profile")]
        public async Task<IActionResult> UpsertProfile([FromBody] SosProfileDto dto)
        {
            var email = CurrentEmail();
            if (email is null) return BadRequest("Email do usuário não identificado.");

            var profile = await _db.SosProfiles.FirstOrDefaultAsync(x => x.UserEmail == email);
            if (profile is null)
            {
                profile = new SosProfile { UserEmail = email };
                _db.SosProfiles.Add(profile);
            }

            if (dto.DefaultMessage != null) profile.DefaultMessage = dto.DefaultMessage;
            if (dto.FirstAidInstructions != null) profile.FirstAidInstructions = dto.FirstAidInstructions;
            if (dto.EnableVoiceActivation.HasValue) profile.EnableVoiceActivation = dto.EnableVoiceActivation.Value;
            if (dto.EnableLongPressActivation.HasValue) profile.EnableLongPressActivation =
dto.EnableLongPressActivation.Value;
            if (dto.AllowOfflineQueue.HasValue) profile.AllowOfflineQueue = dto.AllowOfflineQueue.Value;
            profile.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(profile);
        }

        // ================= Contacts ================= 
        [HttpGet("contacts")]
        public async Task<IActionResult> GetContacts()
        {
            var email = CurrentEmail();
            if (email is null) return BadRequest("Email do usuário não identificado.");

            var items = await _db.SosContacts
                .Where(c => c.UserEmail == email)
                .OrderByDescending(c => c.IsPrimary)
                .ThenBy(c => c.Name)
                .ToListAsync();
            return Ok(items);
        }

        [HttpPost("contacts")]
        public async Task<IActionResult> CreateContact([FromBody] SosContactCreateDto dto)
        {
            var email = CurrentEmail();
            if (email is null) return BadRequest("Email do usuário não identificado.");

            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Nome é obrigatório.");

            if (string.IsNullOrWhiteSpace(dto.Email) && string.IsNullOrWhiteSpace(dto.Phone))
                return BadRequest("Informe ao menos Email ou Telefone.");

            var contact = new SosContact
            {
                UserEmail = email,
                Name = dto.Name.Trim(),
                Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),
                Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim(),
                PreferredChannel = NormalizeChannel(dto.PreferredChannel),
                IsPrimary = dto.IsPrimary,
                IsActive = dto.IsActive,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.SosContacts.Add(contact);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetContacts), new { id = contact.Id }, contact);
        }

        [HttpPut("contacts/{id:int}")]
        public async Task<IActionResult> UpdateContact([FromRoute] int id, [FromBody] SosContactUpdateDto dto)
        {
            var email = CurrentEmail();
            if (email is null) return BadRequest("Email do usuário não identificado.");

            var contact = await _db.SosContacts.FirstOrDefaultAsync(c => c.Id == id && c.UserEmail == email);
            if (contact is null) return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.Name)) contact.Name = dto.Name.Trim();
            contact.Email = string.IsNullOrWhiteSpace(dto.Email) ? contact.Email : dto.Email!.Trim();
            contact.Phone = string.IsNullOrWhiteSpace(dto.Phone) ? contact.Phone : dto.Phone!.Trim();
            if (!string.IsNullOrWhiteSpace(dto.PreferredChannel))
                contact.PreferredChannel = NormalizeChannel(dto.PreferredChannel);
            contact.IsPrimary = dto.IsPrimary;
            contact.IsActive = dto.IsActive;
            contact.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            return Ok(contact);
        }

        [HttpDelete("contacts/{id:int}")]
        public async Task<IActionResult> DeleteContact([FromRoute] int id)
        {
            var email = CurrentEmail();
            if (email is null) return BadRequest("Email do usuário não identificado.");

            var contact = await _db.SosContacts.FirstOrDefaultAsync(c => c.Id == id && c.UserEmail == email);
            if (contact is null) return NotFound();

            _db.SosContacts.Remove(contact);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // ========== CÍRCULO → CANDIDATOS ========== 
        [HttpGet("circle/candidates")]
        public async Task<IActionResult> GetCircleCandidates()
        {
            var email = CurrentEmail();
            if (email is null) return BadRequest("Email do usuário não identificado.");

            var circle = await _db.MyCircle
                .Where(m => m.UserEmail == email)
                .ToListAsync();

            var contacts = await _db.SosContacts
                .Where(c => c.UserEmail == email)
                .ToListAsync();

            var result = circle.Select(m =>
            {
                var mail = string.IsNullOrWhiteSpace(m.Email) ? null : m.Email.Trim();
                var phone = string.IsNullOrWhiteSpace(m.Phone) ? null : m.Phone.Trim();
                var phoneNorm = NormalizePhone(phone);

                var exists = contacts.Any(c =>
                    (!string.IsNullOrWhiteSpace(mail) && !string.IsNullOrWhiteSpace(c.Email) && c.Email!.Trim().ToLower() ==
mail.ToLower())
                    ||
                    (!string.IsNullOrWhiteSpace(phoneNorm) && !string.IsNullOrWhiteSpace(c.Phone) &&
NormalizePhone(c.Phone) == phoneNorm)
                );

                return new CircleCandidateDto
                {
                    Id = m.Id,
                    Name = string.IsNullOrWhiteSpace(m.Name) ? (mail ?? phone ?? "Contato do Círculo") : m.Name,
                    Email = mail,
                    Phone = phone,
                    AlreadyInContacts = exists
                };
            })
            .OrderByDescending(x => x.AlreadyInContacts)
            .ThenBy(x => x.Name)
            .ToList();

            return Ok(result);
        }

        // ========== IMPORTAR SELEÇÃO DO CÍRCULO ========== 
        [HttpPost("contacts/import-from-circle")]
        public async Task<IActionResult> ImportFromCircle([FromBody] ImportCircleRequest req)
        {
            var email = CurrentEmail();
            if (email is null)
                return BadRequest("Email do usuário não identificado.");

            // --- resolve lista de ids a partir de aliases aceitos --- 
            List<int>? ids = null;
            if (req?.CircleIds != null && req.CircleIds.Count > 0) ids = req.CircleIds;
            else if (req?.Ids != null && req.Ids.Count > 0) ids = req.Ids;
            else if (req?.MyCircleIds != null && req.MyCircleIds.Count > 0) ids = req.MyCircleIds;
            else if (req?.SelectedIds != null && req.SelectedIds.Count > 0) ids = req.SelectedIds;

            if (ids == null || ids.Count == 0)
                return BadRequest("Informe ao menos um Id do círculo para importar.");

            // normaliza canal padrão vindo do body 
            var defaultChannel = NormalizeChannel(req?.DefaultChannel); // fallback: "email" 

            var circle = await _db.MyCircle
                .Where(m => m.UserEmail == email && ids.Contains(m.Id))
                .ToListAsync();

            if (circle.Count == 0)
                return Ok(new { imported = 0, updated = 0, skipped = 0 });

            var existing = await _db.SosContacts
                .Where(c => c.UserEmail == email)
                .ToListAsync();

            int imported = 0, updated = 0, skipped = 0;

            foreach (var m in circle)
            {
                var mail = string.IsNullOrWhiteSpace(m.Email) ? null : m.Email.Trim();
                var phone = string.IsNullOrWhiteSpace(m.Phone) ? null : m.Phone.Trim();

                if (string.IsNullOrWhiteSpace(mail) && string.IsNullOrWhiteSpace(phone))
                {
                    skipped++;
                    continue;
                }

                // procura contato existente por email (case-insensitive) ou por telefone normalizado 
                SosContact? found = null;
                if (!string.IsNullOrWhiteSpace(mail))
                {
                    var low = mail.ToLowerInvariant();
                    found = existing.FirstOrDefault(x =>
                        !string.IsNullOrWhiteSpace(x.Email) &&
                        x.Email!.Trim().ToLowerInvariant() == low);
                }
                if (found == null && !string.IsNullOrWhiteSpace(phone))
                {
                    var norm = NormalizePhone(phone);
                    found = existing.FirstOrDefault(x =>
                        !string.IsNullOrWhiteSpace(x.Phone) &&
                        NormalizePhone(x.Phone) == norm);
                }

                if (found == null)
                {
                    // se não tem e-mail, força SMS; se tem e-mail, usa canal padrão normalizado 
                    var chosenChannel = !string.IsNullOrWhiteSpace(mail) ? defaultChannel : "sms";

                    var item = new SosContact
                    {
                        UserEmail = email,
                        Name = string.IsNullOrWhiteSpace(m.Name)
                            ? (mail ?? phone ?? "Contato do Círculo")
                            : m.Name,
                        Email = mail,
                        Phone = phone,
                        PreferredChannel = NormalizeChannel(chosenChannel),
                        IsPrimary = false,
                        IsActive = req?.MarkAsActive ?? true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    _db.SosContacts.Add(item);
                    existing.Add(item);
                    imported++;
                }
                else
                {
                    if (req?.OverwriteIfExists == true)
                    {
                        found.Name = string.IsNullOrWhiteSpace(m.Name)
                            ? (mail ?? phone ?? found.Name)
                            : m.Name;

                        if (!string.IsNullOrWhiteSpace(mail)) found.Email = mail;
                        if (!string.IsNullOrWhiteSpace(phone)) found.Phone = phone;

                        // só define canal se estiver vazio; mantém preferências do usuário se já existir 
                        if (string.IsNullOrWhiteSpace(found.PreferredChannel))
                        {
                            var chosenChannel = !string.IsNullOrWhiteSpace(mail) ? defaultChannel : "sms";
                            found.PreferredChannel = NormalizeChannel(chosenChannel);
                        }

                        found.IsActive = req?.MarkAsActive ?? true;
                        found.UpdatedAt = DateTime.UtcNow;
                        updated++;
                    }
                    else
                    {
                        skipped++;
                    }
                }
            }

            await _db.SaveChangesAsync();
            return Ok(new { imported, updated, skipped });
        }

        // --- helpers --- 
        private static string NormalizeChannel(string? value)
        {
            var v = (value ?? "email").Trim().ToLowerInvariant();
            // aceita números como possíveis enums serializados 
            if (v == "0") return "email";
            if (v == "1") return "whatsapp";
            if (v == "2") return "sms";
            if (v == "3") return "call";

            return v switch
            {
                "email" => "email",
                "whatsapp" => "whatsapp",
                "sms" => "sms",
                "call" => "call",
                "ligacao" => "call",
                "ligação" => "call",
                _ => "email"
            };
        }

        // ================= Trigger (alerta) ================= 
        [HttpPost("trigger")]
        public async Task<IActionResult> TriggerAlert([FromBody] SosTriggerDto dto)
        {
            var email = CurrentEmail();
            if (email is null) return BadRequest("Email do usuário não identificado.");

            var contacts = await _db.SosContacts
                .Where(c => c.UserEmail == email && c.IsActive)
                .OrderByDescending(c => c.IsPrimary)
                .ThenBy(c => c.Name)
                .ToListAsync();

            if (contacts.Count == 0)
                return BadRequest("Nenhum contato de emergência ativo.");

            var profile = await _db.SosProfiles.FirstOrDefaultAsync(x => x.UserEmail == email);
            var messageBase = dto.Message?.Trim()
                ?? profile?.DefaultMessage?.Trim()
                ?? "Alerta de emergência enviado pelo BeEspectro.";

            var alert = new SosAlert
            {
                UserEmail = email,
                Message = messageBase,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                AccuracyMeters = dto.AccuracyMeters,
                TriggerSource = dto.TriggerSource?.Trim().ToLower() ?? "ui",
                ConfirmedByUser = dto.ConfirmedByUser,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var c in contacts)
            {
                alert.Recipients.Add(new SosAlertRecipient
                {
                    ContactName = c.Name,
                    ContactEmail = c.Email,
                    ContactPhone = c.Phone,
                    Channel = c.PreferredChannel,
                    DeliveryStatus = "queued"
                });
            }

            _db.SosAlerts.Add(alert);
            await _db.SaveChangesAsync();

            int sent = 0, failed = 0;
            foreach (var r in alert.Recipients)
            {
                try
                {
                    var ok = await TryDeliverAsync(alert, r, profile);
                    r.DeliveryStatus = ok ? "sent" : "failed";
                    r.SentAt = ok ? DateTime.UtcNow : r.SentAt;
                    if (ok) sent++; else failed++;
                }
                catch (Exception ex)
                {
                    r.DeliveryStatus = "failed";
                    r.DeliveryResponse = ex.Message;
                    failed++;
                }
            }

            await _db.SaveChangesAsync();

            return Ok(new
            {
                alertId = alert.Id,
                total = alert.Recipients.Count,
                sent,
                failed
            });
        }

        // ================= Histórico de Alertas ================= 
        [HttpGet("history")]
        public async Task<IActionResult> GetHistory([FromQuery] int days = 30)
        {
            var email = CurrentEmail();
            if (email is null)
                return BadRequest("Email do usuário não identificado.");

            // período padrão: últimos 30 dias 
            var since = DateTime.UtcNow.AddDays(-Math.Max(1, days));

            var alerts = await _db.SosAlerts
                .AsNoTracking()
                .Where(a => a.UserEmail == email && a.CreatedAt >= since)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new
                {
                    a.Id,
                    a.UserEmail,
                    a.Message,
                    a.Latitude,
                    a.Longitude,
                    a.AccuracyMeters,
                    a.TriggerSource,
                    a.ConfirmedByUser,
                    a.CreatedAt,
                    Recipients = a.Recipients
                        .Select(r => new
                        {
                            r.ContactName,
                            r.ContactEmail,
                            r.ContactPhone,
                            r.Channel,
                            r.DeliveryStatus,
                            r.DeliveryResponse,
                            r.SentAt
                        })
                        .ToList()
                })
                .ToListAsync();

            return Ok(new { total = alerts.Count, items = alerts });
        }

        // ================= Entrega (Email/SMS/WhatsApp/Call/Push) ================= 
        private async Task<bool> TryDeliverAsync(SosAlert alert, SosAlertRecipient r, SosProfile? profile)
        {
            var urlMapa = (alert.Latitude.HasValue && alert.Longitude.HasValue)
                ?
$"https://maps.google.com/?q={alert.Latitude.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)},{alert.Longitude.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)}"
                : null;

            // versão texto da mensagem (para SMS/WA/voz) 
            var plain = new StringBuilder()
                .AppendLine("Alerta de Emergência — BeEspectro")
                .AppendLine($"Usuário: {alert.UserEmail}")
                .AppendLine($"Mensagem: {alert.Message}")
                .AppendLine(urlMapa != null ? $"Localização: {urlMapa}" : "")
                .AppendLine(!string.IsNullOrWhiteSpace(profile?.FirstAidInstructions)
                    ? $"1º socorros: {profile!.FirstAidInstructions}" : "")
                .ToString().Trim();

            var subject = " 🚨 Alerta de Emergência — BeEspectro"; 


            var sb = new StringBuilder();
            sb.AppendLine("<p><b>Alerta de Emergência</b></p>");
            sb.AppendLine($"<p><b>Usuário:</b> {WebUtility.HtmlEncode(alert.UserEmail)}</p>");
            sb.AppendLine($"<p><b>Mensagem:</b> {WebUtility.HtmlEncode(alert.Message ?? string.Empty)}</p>");

            if (urlMapa != null)
                sb.AppendLine($"<p><b>Localização:</b> <a href=\"{urlMapa}\">{urlMapa}</a></p>");

            if (!string.IsNullOrWhiteSpace(profile?.FirstAidInstructions))
                sb.AppendLine($"<p><b>Instruções de primeiros socorros:</ b >< br />{ WebUtility.HtmlEncode(profile!.FirstAidInstructions!)}</ p > "); 


            sb.AppendLine("<p>— BeEspectro</p>");
            var htmlBody = sb.ToString();

            switch (NormalizeChannel(r.Channel))
            {
                case "email":
                    if (_email != null && !string.IsNullOrWhiteSpace(r.ContactEmail))
                    {
                        await _email.SendAsync(r.ContactEmail!, subject, htmlBody);
                        r.DeliveryResponse = "email: ok";
                        return true;
                    }
                    r.DeliveryResponse = "email: serviço não configurado ou email vazio";
                    return false;

                case "sms":
                    if (_sms != null && !string.IsNullOrWhiteSpace(r.ContactPhone))
                    {
                        var to = ToE164Br(r.ContactPhone);
                        if (string.IsNullOrWhiteSpace(to))
                        {
                            r.DeliveryResponse = "sms: telefone inválido para E.164";
                            return false;
                        }
                        var (ok, resp) = await _sms.SendAsync(to, plain);
                        r.DeliveryResponse = resp ?? (ok ? "sms: ok" : "sms: falha");
                        return ok;
                    }
                    r.DeliveryResponse = "sms: serviço não configurado ou telefone vazio";
                    return false;

                case "whatsapp":
                    if (_wa != null && !string.IsNullOrWhiteSpace(r.ContactPhone))
                    {
                        var to = ToE164Br(r.ContactPhone);
                        if (string.IsNullOrWhiteSpace(to))
                        {
                            r.DeliveryResponse = "whatsapp: telefone inválido para E.164";
                            return false;
                        }
                        var (ok, resp) = await _wa.SendTextAsync(to, plain);
                        r.DeliveryResponse = resp ?? (ok ? "wa: ok" : "wa: falha");
                        return ok;
                    }
                    r.DeliveryResponse = "whatsapp: serviço não configurado ou telefone vazio";
                    return false;

                case "call":
                    if (_voice != null && !string.IsNullOrWhiteSpace(r.ContactPhone))
                    {
                        var to = ToE164Br(r.ContactPhone);
                        if (string.IsNullOrWhiteSpace(to))
                        {
                            r.DeliveryResponse = "call: telefone inválido para E.164";
                            return false;
                        }
                        var (ok, resp) = await _voice.CallTtsAsync(to, plain);
                        r.DeliveryResponse = resp ?? (ok ? "call: ok" : "call: falha");
                        return ok;
                    }
                    r.DeliveryResponse = "call: serviço não configurado ou telefone vazio";
                    return false;

                case "push":
                    r.DeliveryResponse = "push: não implementado";
                    return false;

                default:
                    r.DeliveryResponse = "canal inválido";
                    return false;
            }
        }
    }
}