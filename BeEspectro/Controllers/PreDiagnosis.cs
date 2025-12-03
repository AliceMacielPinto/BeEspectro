using BeEspectro.Data;
using BeEspectro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BeEspectro.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PreDiagnosisController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PreDiagnosisController(AppDbContext context) => _context = context;

        // -------------------- Helpers --------------------
        private (int userId, string email)? GetCurrentUser()
        {
            var userIdClaim = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            var emailClaim = User?.FindFirstValue(ClaimTypes.Email);

            if (!string.IsNullOrWhiteSpace(userIdClaim) && int.TryParse(userIdClaim, out var uid))
                return (uid, emailClaim ?? string.Empty);

            var emailHeader = Request.Headers["X-User-Email"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(emailHeader))
            {
                var user = _context.Users.FirstOrDefault(u => u.Email == emailHeader);
                if (user != null)
                    return (user.UserId, user.Email);
            }
            return null;
        }

        private static string InferLevel(int score)
        {
            if (score <= 2) return "Baixa";
            if (score <= 7) return "Moderada";
            return "Alta";
        }

        // =================================================
        //                   PERGUNTAS
        // =================================================

        // GET: /api/PreDiagnosis/questions?formKey=mchat-rf&locale=pt-BR
        [HttpGet("questions")]
        public async Task<IActionResult> GetQuestions(
            [FromQuery] string formKey = "mchat-rf",
            [FromQuery] string locale = "pt-BR")
        {
            var list = await _context.PreDiagnosisQuestions
                .Where(q => q.IsActive && q.FormKey == formKey && q.Locale == locale)
                .OrderBy(q => q.Order)
                .Select(q => new { q.Id, q.Title, q.HelpText, q.Order, q.Category })
                .ToListAsync();

            return Ok(list);
        }

        // ---- bulk insert (para subir as 20 perguntas oficiais) ----
        public class QuestionSeedDto
        {
            [JsonPropertyName("title")]
            public string Title { get; set; }

            [JsonPropertyName("helpText")]
            public string HelpText { get; set; }

            [JsonPropertyName("order")]
            public int Order { get; set; }

            [JsonPropertyName("category")]
            public string Category { get; set; }

            [JsonPropertyName("isActive")]
            public bool IsActive { get; set; }

            [JsonPropertyName("formKey")]
            public string FormKey { get; set; }

            [JsonPropertyName("locale")]
            public string Locale { get; set; }
        }


        // Aceita: (a) array puro [ ...items... ]  OU  (b) wrapper { "questions": [ ... ] }
        [HttpPost("questions/bulk")]
        // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpsertQuestionsBulk([FromBody] JsonElement body)
        {
            List<QuestionSeedDto>? items = null;

            try
            {
                if (body.ValueKind == JsonValueKind.Array)
                {
                    items = JsonSerializer.Deserialize<List<QuestionSeedDto>>(body.GetRawText());
                }
                else if (body.ValueKind == JsonValueKind.Object &&
                         body.TryGetProperty("questions", out var qProp) &&
                         qProp.ValueKind == JsonValueKind.Array)
                {
                    items = JsonSerializer.Deserialize<List<QuestionSeedDto>>(qProp.GetRawText());
                }
            }
            catch
            {
                // deixa cair no erro padrao abaixo
            }

            if (items == null || items.Count == 0)
                return BadRequest("Lista de perguntas vazia ou formato inválido. Envie um array JSON ou um objeto { \"questions\": [...] }.");

            var formKeys = items.Select(i => i.FormKey).Distinct().ToList();
            var locales = items.Select(i => i.Locale).Distinct().ToList();

            var toRemove = await _context.PreDiagnosisQuestions
                .Where(q => formKeys.Contains(q.FormKey) && locales.Contains(q.Locale))
                .ToListAsync();
            _context.PreDiagnosisQuestions.RemoveRange(toRemove);

            var toAdd = items.Select(i => new PreDiagnosisQuestion
            {
                Title = i.Title,
                HelpText = i.HelpText,
                Order = i.Order,
                Category = i.Category,
                IsActive = i.IsActive,
                FormKey = i.FormKey,
                Locale = i.Locale
            }).ToList();

            _context.PreDiagnosisQuestions.AddRange(toAdd);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Foram adicionadas {toAdd.Count} perguntas." });
        }

        // =================================================
        //                  CONSENTIMENTO
        // =================================================
        public class ConsentDto
        {
            public string FormKey { get; set; } = "mchat-rf";
            public string Locale { get; set; } = "pt-BR";
            public bool AcceptedPrivacy { get; set; } = true;
            public bool AgreedShareWithCircle { get; set; } = false;
        }

        [HttpPost("consent")]
        [Authorize]
        public async Task<IActionResult> SaveConsent([FromBody] ConsentDto dto)
        {
            var current = GetCurrentUser();
            if (current is null) return Unauthorized();

            var entity = new ScreeningConsent
            {
                UserId = current.Value.userId,
                FormKey = dto.FormKey,
                Locale = dto.Locale,
                AcceptedPrivacy = dto.AcceptedPrivacy,
                AgreedShareWithCircle = dto.AgreedShareWithCircle,
                ConsentedAt = DateTime.UtcNow
            };

            _context.ScreeningConsents.Add(entity);
            await _context.SaveChangesAsync();
            return Ok(new { saved = true, entity.Id, entity.ConsentedAt });
        }

        // =================================================
        //                  SUBMISSÕES
        // =================================================

        [HttpPost("submit")]
        [Authorize]
        public async Task<IActionResult> Submit([FromBody] SubmitTestDto dto,
                                               [FromQuery] string formKey = "mchat-rf",
                                               [FromQuery] string locale = "pt-BR")
        {
            var current = GetCurrentUser();
            if (current is null)
                return Unauthorized("Usuário não identificado. Faça login ou informe X-User-Email.");

            if (dto?.Answers == null || dto.Answers.Count == 0)
                return BadRequest("Nenhuma resposta enviada.");

            // mapeia {questionId -> order} apenas para perguntas ativas do form/idioma
            var questionIds = dto.Answers.Select(a => a.QuestionId).ToHashSet();
            var validQuestions = await _context.PreDiagnosisQuestions
                .Where(q => q.IsActive && q.FormKey == formKey && q.Locale == locale && questionIds.Contains(q.Id))
                .Select(q => new { q.Id, q.Order })
                .ToListAsync();

            if (!validQuestions.Any())
                return BadRequest("Perguntas inválidas para este formulário/idioma.");

            var orderById = validQuestions.ToDictionary(x => x.Id, x => x.Order);

            // M-CHAT-R/F: itens 2, 5 e 12 são invertidos (SIM = risco)
            var riskyOrders = new HashSet<int> { 2, 5, 12 };

            // normaliza e aplica regra oficial do M-CHAT-R/F
            var normalized = dto.Answers
                .Where(a => orderById.ContainsKey(a.QuestionId))
                .Select(a =>
                {
                    var order = orderById[a.QuestionId];
                    var val = (a.Value ?? "NAO").Trim().ToUpper();
                    val = (val == "SIM") ? "SIM" : "NAO";

                    bool atRisk = riskyOrders.Contains(order)
                        ? (val == "SIM")       // invertidos
                        : (val == "NAO");      // padrão

                    return new { a.QuestionId, Value = val, AtRisk = atRisk, Order = order };
                })
                .OrderBy(x => x.Order)
                .ToList();

            int rawScore = normalized.Count(x => x.AtRisk);
            string level = InferLevel(rawScore);

            // Passo 1: texto de orientação "oficial" direto (fallback)
            string nextSteps;
            if (rawScore <= 2)
                nextSteps = "Triagem negativa. Não há necessidade de ação imediata, a menos que surjam novas preocupações no acompanhamento do desenvolvimento. Caso a criança tenha menos de 24 meses, recomenda-se repetir a triagem após os 24 meses.";
            else if (rawScore <= 7)
                nextSteps = "Triagem intermediária. Foram identificados alguns sinais que merecem atenção.Recomenda - se observar o desenvolvimento da criança e procurar um profissional de saúde(como pediatra, neuropediatra ou psicólogo especializado em desenvolvimento infantil) para uma avaliação mais detalhada.O acompanhamento precoce pode favorecer intervenções adequadas e orientações personalizadas.";
            else
                nextSteps = "Triagem positiva. Foram identificados vários sinais que podem estar relacionados ao Transtorno do Espectro Autista (TEA). É altamente recomendável procurar um profissional de saúde especializado (como pediatra, neuropediatra, psiquiatra ou psicólogo) para uma avaliação diagnóstica completa. A intervenção precoce pode trazer benefícios significativos para o desenvolvimento da criança.";

            // Passo 2: buscar regra cadastrada para este form/locale/score
            var rule = await _context.ScreeningRules
                .Where(r => r.FormKey == formKey && r.Locale == locale &&
                            rawScore >= r.MinScore && rawScore <= r.MaxScore)
                .OrderBy(r => r.DisplayOrder)
                .FirstOrDefaultAsync();

            var guidanceToPersist = !string.IsNullOrWhiteSpace(rule?.Guidance) ? rule!.Guidance : nextSteps;

            // Recomendações e Recursos para enriquecer o retorno
            var recommendations = await _context.ScreeningRecommendations
                .Where(r => r.FormKey == formKey && r.Locale == locale && r.Level == level)
                .OrderBy(r => r.DisplayOrder)
                .Select(r => new { r.Title, r.Body, r.LinkLabel, r.LinkUrl })
                .ToListAsync();

            var resources = await _context.HelpfulResources
                .Where(r => r.FormKey == formKey && r.Locale == locale)
                .OrderBy(r => r.DisplayOrder)
                .Select(r => new { r.Title, r.Description, r.Url })
                .ToListAsync();

            var submission = new PreDiagnosisSubmission
            {
                UserId = current.Value.userId,
                UserEmail = current.Value.email,
                ScoreYes = rawScore,
                TotalAnswered = normalized.Count,
                Guidance = guidanceToPersist,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var a in normalized)
                submission.Answers.Add(new PreDiagnosisAnswer { QuestionId = a.QuestionId, Value = a.Value });

            _context.PreDiagnosisSubmissions.Add(submission);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                submission.Id,
                submission.CreatedAt,
                Score = rawScore,
                Level = level,
                Guidance = guidanceToPersist,
                TotalAnswered = normalized.Count,
                Recommendations = recommendations,
                Resources = resources
            });
        }

        // ---------------- Histórico ----------------
        [HttpGet("my")]
        [Authorize]
        public async Task<IActionResult> GetMySubmissions()
        {
            var current = GetCurrentUser();
            if (current is null) return Unauthorized();

            var list = await _context.PreDiagnosisSubmissions
                .Where(s => s.UserId == current.Value.userId)
                .OrderByDescending(s => s.CreatedAt)
                .Select(s => new SubmissionListItemDto
                {
                    Id = s.Id,
                    CreatedAt = s.CreatedAt,
                    ScoreYes = s.ScoreYes,
                    TotalAnswered = s.TotalAnswered,
                    Guidance = s.Guidance,
                    Level = InferLevel(s.ScoreYes) 
                })
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("my/latest")]
        [Authorize]
        public async Task<IActionResult> GetMyLatest()
        {
            var current = GetCurrentUser();
            if (current is null) return Unauthorized();

            var s = await _context.PreDiagnosisSubmissions
                .Where(x => x.UserId == current.Value.userId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new
                {
                    x.Id,
                    x.CreatedAt,
                    x.ScoreYes,
                    x.TotalAnswered,
                    x.Guidance,
                    Level = InferLevel(x.ScoreYes) 
                })
                .FirstOrDefaultAsync();

            if (s is null) return NotFound();
            return Ok(s);
        }

        [HttpGet("my/{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetMySubmissionById(int id)
        {
            var current = GetCurrentUser();
            if (current is null) return Unauthorized();

            var s = await _context.PreDiagnosisSubmissions
                .Include(x => x.Answers)
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == current.Value.userId);

            if (s == null) return NotFound();

            return Ok(new
            {
                s.Id,
                s.CreatedAt,
                s.ScoreYes,
                s.TotalAnswered,
                s.Guidance,
                Level = InferLevel(s.ScoreYes), 
                answers = s.Answers.Select(a => new { a.QuestionId, a.Value })
            });
        }

        [HttpDelete("my/{id:int}")]
        [Authorize]
        public async Task<IActionResult> DeleteMySubmission(int id)
        {
            var current = GetCurrentUser();
            if (current is null) return Unauthorized();

            var s = await _context.PreDiagnosisSubmissions
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == current.Value.userId);

            if (s == null) return NotFound();

            _context.PreDiagnosisSubmissions.Remove(s);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
