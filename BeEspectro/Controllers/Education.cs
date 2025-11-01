using BeEspectro.Data;
using BeEspectro.Models;
using BeEspectro.Services;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static BeEspectro.Models.ClassBeEspectro;


namespace BeEspectro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EducationController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _email;   // <- volta a injeção
        private readonly List<ClassBeEspectro.Erro> erros = new();

        public EducationController(AppDbContext context, IEmailService email)
        {
            _context = context;
            _email = email;
        }

        // ----------------- CREATE -----------------
        [HttpPost("CreateEducation")]
        public IActionResult CreateEducation([FromForm] EducationContentDto dto)
        {
            try
            {
                erros.Clear();

                if (dto == null)
                    return BadRequest("Conteúdo inválido.");

                // Normaliza o tipo de conteúdo
                var contentType = string.IsNullOrWhiteSpace(dto.ContentType)
                    ? "Artigo"
                    : char.ToUpper(dto.ContentType[0]) + dto.ContentType.Substring(1).ToLower();

                // Detecta se o conteúdo é vídeo (YouTube, Vimeo, etc.)
                string detectedFileType = dto.FileType;
                if (!string.IsNullOrEmpty(dto.Url))
                {
                    var lowerUrl = dto.Url.ToLower();
                    if (lowerUrl.Contains("youtube.com") || lowerUrl.Contains("youtu.be") || lowerUrl.Contains("vimeo.com"))
                    {
                        detectedFileType = "Vídeo";
                    }
                }

                // Monta entidade principal
                var education = new EducationContent
                {
                    Title = dto.Title?.Trim(),
                    Description = dto.Description?.Trim(),
                    Author = dto.Author?.Trim(),
                    ContentType = contentType,
                    FileType = detectedFileType,
                    Url = dto.Url?.Trim(),
                    Transcript = dto.TextContent,
                    Tags = dto.Tags?.Trim(),
                    CourseName = dto.CourseName?.Trim(),
                    ModuleOrder = dto.ModuleOrder,
                    EventDate = dto.EventDate,
                    EventTime = dto.EventTime,
                    EventLocation = dto.EventLocation?.Trim(),
                    CreatedBy = dto.CreatedBy?.Trim(),
                    Status = "Pendente",
                    CreatedAt = DateTime.Now
                };

                // Upload de arquivo (PDF, DOC etc.)
                if (dto.File != null && dto.File.Length > 0)
                {
                    var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "education");
                    if (!Directory.Exists(uploadDir))
                        Directory.CreateDirectory(uploadDir);

                    var fileName = $"{Guid.NewGuid()}_{dto.File.FileName}";
                    var filePath = Path.Combine(uploadDir, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        dto.File.CopyTo(stream);
                    }

                    education.FilePath = $"/uploads/education/{fileName}";
                }

                // Upload de imagem
                if (dto.Image != null && dto.Image.Length > 0)
                {
                    var uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "education");
                    if (!Directory.Exists(uploadDir))
                        Directory.CreateDirectory(uploadDir);

                    var fileName = $"{Guid.NewGuid()}_{dto.Image.FileName}";
                    var filePath = Path.Combine(uploadDir, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        dto.Image.CopyTo(stream);
                    }

                    education.ImageFile = $"/uploads/education/{fileName}";
                }

                _context.EducationContents.Add(education);
                _context.SaveChanges();

                return Ok(education);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- UPDATE -----------------
        [HttpPut("UpdateEducation/{id}")]
        public async Task<IActionResult> UpdateEducation(int id, [FromForm] EducationUpdateDto dto)
        {
            try
            {
                erros.Clear();

                var existing = _context.EducationContents.Find(id);
                if (existing == null)
                    return NotFound("Conteúdo não encontrado.");

                // Campos de texto
                existing.Title = dto.Title;
                existing.Description = dto.Description;
                existing.Author = dto.Author;
                existing.ContentType = dto.ContentType;
                existing.FileType = dto.FileType;
                existing.Url = dto.Url;
                existing.Transcript = dto.Transcript;
                existing.Tags = dto.Tags;
                existing.CourseName = dto.CourseName;
                existing.ModuleOrder = dto.ModuleOrder;
                existing.EventDate = dto.EventDate;
                if (TimeSpan.TryParse(dto.EventTime, out var parsedTime))
                    existing.EventTime = parsedTime;
                else
                    existing.EventTime = null; // limpa caso seja inválido ou vazio
                existing.EventLocation = dto.EventLocation;
                existing.TextContent = dto.TextContent;

                // Upload imagem
                if (dto.ImageFile != null)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = $"{Guid.NewGuid()}_{dto.ImageFile.FileName}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.ImageFile.CopyToAsync(stream);
                    }

                    existing.ImageFile = $"/uploads/{fileName}";
                }

                // Upload arquivo comum
                if (dto.FilePath != null)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = $"{Guid.NewGuid()}_{dto.FilePath.FileName}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.FilePath.CopyToAsync(stream);
                    }

                    existing.FilePath = $"/uploads/{fileName}";
                }

                // Status e auditoria
                existing.Status = "Pendente";
                existing.Moderator = null;
                existing.ModeratedAt = null;
                existing.RejectionReason = null;
                existing.CreatedAt = DateTime.Now;

                _context.EducationContents.Update(existing);
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    message = "Conteúdo atualizado e reenviado para moderação.",
                    content = existing
                });
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- DELETE (com moderação) -----------------
        [HttpDelete("DeleteEducation/{id}")]
        public IActionResult DeleteEducation(int id)
        {
            try
            {
                erros.Clear();

                var existing = _context.EducationContents.Find(id);
                if (existing == null)
                    return NotFound("Conteúdo não encontrado.");

                // Em vez de excluir do banco, envia para moderação
                existing.Status = "Exclusão Pendente";
                existing.Moderator = null;
                existing.ModeratedAt = null;
                existing.RejectionReason = null;

                _context.EducationContents.Update(existing);
                _context.SaveChanges();

                return Ok(new { message = "Solicitação de exclusão enviada para moderação.", existing });
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- REQUEST DELETE -----------------
        [HttpPut("RequestDelete/{id}")]
        public IActionResult RequestDelete(int id, [FromBody] string userEmail)
        {
            try
            {
                erros.Clear();

                if (string.IsNullOrWhiteSpace(userEmail))
                    return BadRequest("Usuário não informado.");

                var content = _context.EducationContents.FirstOrDefault(c => c.Id == id);
                if (content == null)
                    return NotFound("Conteúdo não encontrado.");

                // Marca o conteúdo como pendente de exclusão
                content.Status = "Exclusão Pendente";
                content.DeletionRequestedBy = userEmail;
                content.DeletionRequestedAt = DateTime.Now;

                _context.SaveChanges();

                return Ok(new { message = "Solicitação de exclusão enviada para moderação." });
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- APPROVE -----------------
        [HttpPut("ApproveEducation/{id}")]
        public async Task<IActionResult> ApproveEducation(int id, [FromBody] string moderator)
        {
            try
            {
                erros.Clear();

                if (string.IsNullOrWhiteSpace(moderator))
                    return BadRequest("O moderador é obrigatório.");

                var content = _context.EducationContents.FirstOrDefault(c => c.Id == id);
                if (content == null)
                    return NotFound("Conteúdo não encontrado.");

                // Verifica tipo de aprovação
                if (content.Status == "Exclusão Pendente")
                {
                    // Caso especial: exclusão confirmada
                    _context.EducationContents.Remove(content);
                    _context.SaveChanges();

                    // Notifica autor
                    if (!string.IsNullOrEmpty(content.CreatedBy))
                    {
                        var body = $"Olá!\n\nSeu conteúdo \"{content.Title}\" foi excluído definitivamente após revisão do moderador {moderator}.\n\nEquipe Espectro";
                        await _email.SendAsync(content.CreatedBy, "Conteúdo excluído", body);
                    }

                    return Ok(new { message = $"Conteúdo {id} excluído definitivamente após aprovação do moderador.", deleted = true });
                }
                else
                {
                    // Caso padrão: aprovação de novo conteúdo ou edição
                    content.Status = "Aprovado";
                    content.Moderator = moderator;
                    content.ModeratedAt = DateTime.Now;

                    _context.SaveChanges();

                    // Notificação de aprovação
                    if (!string.IsNullOrEmpty(content.CreatedBy))
                    {
                        var body = $"Olá!\n\nSeu conteúdo \"{content.Title}\" foi aprovado por {moderator}.\n\nEquipe Espectro";
                        await _email.SendAsync(content.CreatedBy, "Conteúdo aprovado", body);
                    }

                    return Ok(new { message = $"Conteúdo {id} aprovado com sucesso.", content });
                }
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }


        // ----------------- REJECT -----------------
        [HttpPut("RejectEducation/{id}")]
        public async Task<IActionResult> RejectEducation(int id, [FromBody] RejectRequest req)
        {
            try
            {
                erros.Clear();

                if (string.IsNullOrWhiteSpace(req.Moderator))
                    return BadRequest("O moderador é obrigatório.");

                if (string.IsNullOrWhiteSpace(req.Reason))
                    return BadRequest("O motivo da rejeição é obrigatório.");

                var content = _context.EducationContents.FirstOrDefault(c => c.Id == id);
                if (content == null)
                    return NotFound("Conteúdo não encontrado.");

                // Caso especial: rejeição de exclusão
                if (content.Status == "Exclusão Pendente")
                {
                    content.Status = "Aprovado"; // volta ao status anterior
                    content.RejectionReason = req.Reason;
                    content.Moderator = req.Moderator;
                    content.ModeratedAt = DateTime.Now;

                    _context.SaveChanges();

                    // Notifica autor
                    if (!string.IsNullOrEmpty(content.CreatedBy))
                    {
                        var body = $"Olá!\n\nSua solicitação de exclusão do conteúdo \"{content.Title}\" foi rejeitada.\nMotivo: {req.Reason}\n\nEquipe Espectro";
                        await _email.SendAsync(content.CreatedBy, "Exclusão rejeitada", body);
                    }

                    return Ok(new { message = $"Solicitação de exclusão rejeitada pelo moderador {req.Moderator}.", content });
                }
                else
                {
                    // Caso padrão: rejeição de criação ou edição
                    content.Status = "Rejeitado";
                    content.RejectionReason = req.Reason;
                    content.Moderator = req.Moderator;
                    content.ModeratedAt = DateTime.Now;

                    _context.SaveChanges();

                    // Notificação
                    if (!string.IsNullOrEmpty(content.CreatedBy))
                    {
                        var body = $"Olá!\n\nSeu conteúdo \"{content.Title}\" foi rejeitado.\nMotivo: {req.Reason}\n\nEquipe Espectro";
                        await _email.SendAsync(content.CreatedBy, "Conteúdo rejeitado", body);
                    }

                    return Ok(new { message = $"Conteúdo {id} rejeitado com sucesso.", content });
                }
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- LIST PENDING DELETIONS -----------------
        [HttpGet("GetDeletionPendingEducations")]
        public IActionResult GetDeletionPendingEducations()
        {
            try
            {
                var items = _context.EducationContents
                    .Where(c => c.Status == "Exclusão Pendente")
                    .Select(c => new
                    {
                        c.Id,
                        c.Title,
                        c.Description,
                        c.Author,
                        c.ContentType,
                        c.FileType,
                        c.Url,
                        c.FilePath,
                        c.ImageFile,
                        c.Tags,
                        c.CreatedBy,
                        c.CreatedAt,
                        c.Status,
                        c.Moderator,
                        c.ModeratedAt,
                        c.RejectionReason,
                        c.DeletionRequestedBy,
                        c.DeletionRequestedAt
                    })
                    .OrderByDescending(c => c.DeletionRequestedAt)
                    .ToList();

                return Ok(items);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- GET BY ID -----------------
        [HttpGet("GetEducation/{id}")]
        public IActionResult GetEducation(int id, [FromQuery] string? userEmail = null)
        {
            try
            {
                var education = _context.EducationContents
                    .Include(c => c.Progresses)
                    .Where(c => c.Id == id)
                    .Select(c => new
                    {
                        c.Id,
                        c.Title,
                        c.Description,
                        c.Author,
                        c.ContentType,
                        c.FileType,
                        c.Url,
                        c.FilePath,
                        c.ImageFile,
                        c.Tags,
                        c.CourseName,
                        c.EventDate,
                        c.EventLocation,
                        c.CreatedBy,
                        c.Status,
                        c.Moderator,
                        c.ModeratedAt,
                        c.RejectionReason,
                        c.CreatedAt,

                        AverageRating = c.Progresses
                            .Where(p => p.Rating.HasValue)
                            .Average(p => (double?)p.Rating) ?? 0,

                        Reviews = c.Progresses
                            .Where(p => p.Rating.HasValue || !string.IsNullOrEmpty(p.Comment))
                            .OrderByDescending(p => p.LastAccess)
                            .Select(p => new
                            {
                                p.UserEmail,
                                p.Rating,
                                p.Comment,
                                p.LastAccess
                            })
                            .ToList(),

                        // 🚀 Progresso do usuário
                        Progress = userEmail != null
                            ? c.Progresses.Any(p => p.UserEmail == userEmail && p.IsRead) ? 1.0 : 0.0
                            : 0.0
                    })
                    .FirstOrDefault();

                if (education == null)
                    return NotFound("Conteúdo não encontrado.");

                return Ok(education);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- LISTINGS ----------------
        [HttpGet("GetAllEducations")]
        public IActionResult GetAllEducations()
        {
            try
            {
                var list = _context.EducationContents.ToList();
                if (!list.Any())
                    return NotFound("Nenhum conteúdo encontrado.");
                return Ok(list);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetAllEducationsByUser/{email}")]
        public IActionResult GetAllEducationsByUser(string email)
        {
            try
            {
                var list = _context.EducationContents.Where(c => c.CreatedBy == email).ToList();
                if (!list.Any())
                    return NotFound("Nenhum conteúdo encontrado para este usuário.");
                return Ok(list);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetApprovedEducations")]
        public IActionResult GetApprovedEducations([FromQuery] string? userEmail = null)
        {
            try
            {
                var list = _context.EducationContents
                    .Include(c => c.Progresses)
                    .Where(c => c.Status == "Aprovado")
                    .Select(c => new
                    {
                        c.Id,
                        c.Title,
                        c.Description,
                        c.Author,
                        c.ContentType,
                        c.FileType,
                        c.Url,
                        c.FilePath,
                        c.ImageFile,
                        c.Tags,
                        c.CourseName,
                        c.EventDate,
                        c.EventLocation,
                        c.CreatedBy,
                        c.CreatedAt,
                        c.Status,

                        // ⭐ Avaliação média e total de comentários
                        AverageRating = c.Progresses
                            .Where(p => p.Rating.HasValue)
                            .Average(p => (double?)p.Rating) ?? 0,

                        TotalReviews = c.Progresses
                            .Count(p => p.Rating.HasValue || !string.IsNullOrEmpty(p.Comment)),

                        // 💬 Última avaliação (resumo)
                        LastReview = c.Progresses
                            .Where(p => !string.IsNullOrEmpty(p.Comment))
                            .OrderByDescending(p => p.LastAccess)
                            .Select(p => new
                            {
                                p.UserEmail,
                                p.Rating,
                                p.Comment,
                                p.LastAccess
                            })
                            .FirstOrDefault(),

                        // 📈 Progresso com suporte a parcial (compatível com double normal)
                        ProgressLevel = userEmail != null
                            ? c.Progresses
                                .Where(p => p.UserEmail == userEmail)
                                .Select(p => (double?)(p.ProgressLevel > 0 ? p.ProgressLevel : (p.IsRead ? 1.0 : 0.0)))
                                .FirstOrDefault()
                                .GetValueOrDefault()
                            : 0.0,

                        ProgressValue = userEmail != null
                            ? c.Progresses
                                .Where(p => p.UserEmail == userEmail)
                                .Select(p => (double?)(p.ProgressLevel > 0 ? p.ProgressLevel : (p.IsRead ? 1.0 : 0.0)))
                                .FirstOrDefault()
                                .GetValueOrDefault()
                            : 0.0,

                        ProgressPercent = userEmail != null
                            ? (int)(c.Progresses
                                .Where(p => p.UserEmail == userEmail)
                                .Select(p => (double?)(p.ProgressLevel > 0 ? p.ProgressLevel : (p.IsRead ? 1.0 : 0.0)))
                                .FirstOrDefault()
                                .GetValueOrDefault() * 100)
                            : 0
                    })
                    .OrderByDescending(c => c.CreatedAt)
                    .ToList();

                if (!list.Any())
                    return NotFound("Nenhum conteúdo aprovado encontrado.");

                return Ok(list);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetPendingEducations")]
        public IActionResult GetPendingEducations()
        {
            try
            {
                var list = _context.EducationContents.Where(c => c.Status == "Pendente").ToList();
                if (!list.Any())
                    return NotFound("Nenhum conteúdo pendente encontrado.");
                return Ok(list);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- SEARCH -----------------
        [HttpGet("SearchEducations")]
        public IActionResult SearchEducations([FromQuery] string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                    return BadRequest("Termo de busca não pode ser vazio.");

                query = query.ToLower();
                var results = _context.EducationContents.Where(c =>
                    (c.Title ?? "").ToLower().Contains(query) ||
                    (c.Description ?? "").ToLower().Contains(query) ||
                    (c.Author ?? "").ToLower().Contains(query) ||
                    (c.Tags ?? "").ToLower().Contains(query) ||
                    (c.CourseName ?? "").ToLower().Contains(query) ||
                    (c.EventLocation ?? "").ToLower().Contains(query)
                ).ToList();

                if (!results.Any())
                    return NotFound("Nenhum conteúdo encontrado.");
                return Ok(results);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- EVENTS / COURSES -----------------
        [HttpGet("GetUpcomingEducations")]
        public IActionResult GetUpcomingEducations()
        {
            try
            {
                var now = DateTime.Now;

                // Primeiro busca os eventos aprovados no banco (sem comparar TimeSpan)
                var eventsQuery = _context.EducationContents
                    .Include(c => c.Progresses)
                    .Where(c => c.ContentType == "Evento"
                             && c.Status == "Aprovado"
                             && c.EventDate != null)
                    .AsEnumerable(); // 🔹 passa a operar em memória a partir daqui

                // Depois, filtra em memória pela data/hora atual
                var events = eventsQuery
                    .Where(c =>
                        c.EventDate > now.Date ||
                        (c.EventDate == now.Date &&
                         (c.EventTime == null || c.EventTime >= now.TimeOfDay))
                    )
                    .Select(c => new
                    {
                        c.Id,
                        c.Title,
                        c.Description,
                        c.Author,
                        c.ContentType,
                        c.FileType,
                        c.Url,
                        c.FilePath,
                        c.ImageFile,
                        c.Tags,
                        c.EventDate,
                        c.EventTime,
                        c.EventLocation,
                        c.CreatedBy,
                        c.CreatedAt,
                        c.Status,

                        AverageRating = c.Progresses
                            .Where(p => p.Rating.HasValue)
                            .Average(p => (double?)p.Rating) ?? 0,

                        TotalReviews = c.Progresses
                            .Count(p => p.Rating.HasValue || !string.IsNullOrEmpty(p.Comment)),

                        LastReview = c.Progresses
                            .Where(p => !string.IsNullOrEmpty(p.Comment))
                            .OrderByDescending(p => p.LastAccess)
                            .Select(p => new
                            {
                                p.UserEmail,
                                p.Rating,
                                p.Comment,
                                p.LastAccess
                            })
                            .FirstOrDefault()
                    })
                    .OrderBy(c => c.EventDate)
                    .ThenBy(c => c.EventTime)
                    .ToList();

                if (!events.Any())
                    return NotFound("Nenhum evento futuro encontrado.");

                return Ok(events);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetCourses")]
        public IActionResult GetCourses([FromQuery] string? courseName = null, [FromQuery] string? userEmail = null)
        {
            try
            {
                var list = _context.EducationContents
                    .Include(c => c.Progresses)
                    .Where(c => c.ContentType == "Curso" && c.Status == "Aprovado")
                    .Where(c => string.IsNullOrWhiteSpace(courseName) || c.CourseName.Contains(courseName))
                    .Select(c => new
                    {
                        c.Id,
                        c.Title,
                        c.Description,
                        c.Author,
                        c.ContentType,
                        c.FileType,
                        c.Url,
                        c.FilePath,
                        c.ImageFile,
                        c.Tags,
                        c.CourseName,
                        c.ModuleOrder,
                        c.CreatedAt,
                        c.CreatedBy,

                        // ⭐ Média e total de avaliações
                        AverageRating = c.Progresses
                            .Where(p => p.Rating.HasValue)
                            .Average(p => (double?)p.Rating) ?? 0,

                        TotalReviews = c.Progresses
                            .Count(p => p.Rating.HasValue || !string.IsNullOrEmpty(p.Comment)),

                        // 🔹 Progresso do usuário com suporte a andamento
                        ProgressLevel = userEmail != null
                            ? c.Progresses
                                .Where(p => p.UserEmail == userEmail)
                                .Select(p => (double?)(p.ProgressLevel > 0 ? p.ProgressLevel : (p.IsRead ? 1.0 : 0.0)))
                                .FirstOrDefault()
                                .GetValueOrDefault()
                            : 0.0,

                        ProgressValue = userEmail != null
                            ? c.Progresses
                                .Where(p => p.UserEmail == userEmail)
                                .Select(p => (double?)(p.ProgressLevel > 0 ? p.ProgressLevel : (p.IsRead ? 1.0 : 0.0)))
                                .FirstOrDefault()
                                .GetValueOrDefault()
                            : 0.0,

                        ProgressPercent = userEmail != null
                            ? (int)(c.Progresses
                                .Where(p => p.UserEmail == userEmail)
                                .Select(p => (double?)(p.ProgressLevel > 0 ? p.ProgressLevel : (p.IsRead ? 1.0 : 0.0)))
                                .FirstOrDefault()
                                .GetValueOrDefault() * 100)
                            : 0
                    })
                    .OrderBy(c => c.ModuleOrder ?? int.MaxValue)
                    .ToList();

                if (!list.Any())
                    return NotFound("Nenhum curso encontrado.");

                return Ok(list);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- LISTAGEM COMPLETA COM AVALIAÇÕES -----------------
        [HttpGet("GetEducationsWithRatings")]
        public IActionResult GetEducationsWithRatings(
            [FromQuery] string? contentType,
            [FromQuery] string? search)
        {
            try
            {
                var query = _context.EducationContents
                    .Include(c => c.Progresses)
                    .Where(c => c.Status == "Aprovado");

                // Filtro opcional por tipo (Artigo, Curso, Evento)
                if (!string.IsNullOrWhiteSpace(contentType))
                    query = query.Where(c => c.ContentType.ToLower() == contentType.ToLower());

                // Filtro opcional por termo de busca
                if (!string.IsNullOrWhiteSpace(search))
                {
                    var lowerSearch = search.ToLower();
                    query = query.Where(c =>
                        (c.Title ?? "").ToLower().Contains(lowerSearch) ||
                        (c.Description ?? "").ToLower().Contains(lowerSearch) ||
                        (c.Author ?? "").ToLower().Contains(lowerSearch) ||
                        (c.Tags ?? "").ToLower().Contains(lowerSearch) ||
                        (c.CourseName ?? "").ToLower().Contains(lowerSearch) ||
                        (c.EventLocation ?? "").ToLower().Contains(lowerSearch)
                    );
                }

                // Monta resposta consolidada
                var list = query
                    .Select(c => new
                    {
                        c.Id,
                        c.Title,
                        c.Description,
                        c.Author,
                        c.ContentType,
                        c.FileType,
                        c.Url,
                        c.FilePath,
                        c.ImageFile,
                        c.Tags,
                        c.CourseName,
                        c.EventDate,
                        c.EventLocation,
                        c.CreatedBy,
                        c.CreatedAt,
                        c.Status,

                        // Média e quantidade de avaliações
                        AverageRating = c.Progresses
                            .Where(p => p.Rating.HasValue)
                            .Average(p => (double?)p.Rating) ?? 0,

                        TotalReviews = c.Progresses
                            .Count(p => p.Rating.HasValue || !string.IsNullOrEmpty(p.Comment)),

                        // Últimos comentários (máx. 3)
                        LatestReviews = c.Progresses
                            .Where(p => !string.IsNullOrEmpty(p.Comment))
                            .OrderByDescending(p => p.LastAccess)
                            .Take(3)
                            .Select(p => new
                            {
                                p.UserEmail,
                                p.Rating,
                                p.Comment,
                                p.LastAccess
                            })
                            .ToList()
                    })
                    .OrderByDescending(c => c.CreatedAt)
                    .ToList();

                if (!list.Any())
                    return NotFound("Nenhum conteúdo encontrado.");

                return Ok(list);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- PROGRESS / FAVORITES / RATINGS -----------------
        [HttpPost("MarkEducationProgress/{educationId}")]
        public IActionResult MarkEducationProgress(
    int educationId,
    [FromQuery] string userEmail,
    [FromQuery] bool isRead = false,
    [FromQuery] double progressLevel = 0.0)
        {
            try
            {
                var progress = _context.EducationProgresses
                    .FirstOrDefault(p => p.ContentId == educationId && p.UserEmail == userEmail);

                if (progress == null)
                {
                    progress = new EducationProgress
                    {
                        ContentId = educationId,
                        UserEmail = userEmail,
                        IsRead = isRead,
                        ProgressLevel = progressLevel,
                        LastAccess = DateTime.Now
                    };
                    _context.EducationProgresses.Add(progress);
                }
                else
                {
                    progress.IsRead = isRead || progressLevel >= 1.0;
                    progress.ProgressLevel = Math.Clamp(progressLevel, 0.0, 1.0);
                    progress.LastAccess = DateTime.Now;
                    _context.EducationProgresses.Update(progress);
                }

                _context.SaveChanges();

                return Ok(progress);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message, stack = ex.ToString() });
            }
        }

        [HttpPost("ToggleEducationFavorite/{educationId}")]
        public IActionResult ToggleEducationFavorite(int educationId, [FromQuery] string userEmail)
        {
            try
            {
                var progress = _context.EducationProgresses.FirstOrDefault(p => p.ContentId == educationId && p.UserEmail == userEmail);
                if (progress == null)
                {
                    progress = new EducationProgress { ContentId = educationId, UserEmail = userEmail, IsFavorite = true };
                    _context.EducationProgresses.Add(progress);
                }
                else
                {
                    progress.IsFavorite = !progress.IsFavorite;
                    _context.EducationProgresses.Update(progress);
                }
                _context.SaveChanges();
                return Ok(progress);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpPost("RateEducation/{educationId}")]
        public IActionResult RateEducation(int educationId, [FromBody] RateRequest req)
        {
            try
            {
                if (req.Rating < 1 || req.Rating > 5)
                    return BadRequest("Avaliação deve ser entre 1 e 5.");

                var progress = _context.EducationProgresses.FirstOrDefault(p => p.ContentId == educationId && p.UserEmail == req.UserEmail);
                if (progress == null)
                {
                    progress = new EducationProgress { ContentId = educationId, UserEmail = req.UserEmail, Rating = req.Rating, Comment = req.Comment, LastAccess = DateTime.Now };
                    _context.EducationProgresses.Add(progress);
                }
                else
                {
                    progress.Rating = req.Rating;
                    progress.Comment = req.Comment;
                    progress.LastAccess = DateTime.Now;
                    _context.EducationProgresses.Update(progress);
                }
                _context.SaveChanges();
                return Ok(progress);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- CERTIFICATES -----------------
        [HttpPost("GenerateCertificate/{educationId}")]
        public IActionResult GenerateCertificate(int educationId, [FromQuery] string userEmail)
        {
            try
            {
                erros.Clear();

                if (string.IsNullOrWhiteSpace(userEmail))
                    return BadRequest("O e-mail do usuário é obrigatório.");

                var course = _context.EducationContents
                    .FirstOrDefault(c => c.Id == educationId && c.ContentType == "Curso");

                if (course == null)
                    return NotFound("Curso não encontrado.");

                var progress = _context.EducationProgresses
                    .FirstOrDefault(p => p.ContentId == educationId && p.UserEmail == userEmail && p.IsRead);

                if (progress == null)
                    return BadRequest("Usuário ainda não concluiu o curso.");

                // Nome do usuário (ou e-mail)
                var userName = _context.Users
                    .Where(u => u.Email == userEmail)
                    .Select(u => u.Name)
                    .FirstOrDefault() ?? userEmail;

                // Diretório e nome do arquivo
                var certDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "certificates");
                if (!Directory.Exists(certDir))
                    Directory.CreateDirectory(certDir);

                var fileName = $"{userEmail}_{educationId}_certificado"
                    .Replace("@", "_")
                    .Replace(".", "_");

                if (!fileName.EndsWith(".pdf"))
                    fileName += ".pdf";

                var filePath = Path.Combine(certDir, fileName);

                // Imagens e metadados
                var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "logo_espectro.png");
                var assinaturaPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "assinatura_digital.png");
                var codigoAutenticacao = $"BE-{DateTime.Now:yyyy}-{new Random().Next(10000, 99999)}";
                var cargaHoraria = "8 horas";

                // ----- Geração do PDF -----
                var pdfBytes = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        // A4 horizontal
                        page.Size(842, 595);
                        page.Margin(20); // 🔹 reduz margens
                        page.DefaultTextStyle(x => x.FontSize(11));

                        // Moldura e centralização
                        page.Content()
                            .Border(2)
                            .BorderColor("#1976d2")
                            .Padding(25)
                            .AlignMiddle()
                            .AlignCenter()
                            .Column(col =>
                            {
                                col.Spacing(4); // 🔹 menos espaço entre blocos

                                // LOGO
                                if (System.IO.File.Exists(logoPath))
                                {
                                    col.Item()
                                       .AlignCenter()
                                       .Height(55)
                                       .Width(160)
                                       .Image(logoPath, ImageScaling.FitArea);
                                }

                                // TÍTULO
                                col.Item()
                                   .AlignCenter()
                                   .Text("CERTIFICADO DE CONCLUSÃO")
                                   .FontSize(22)
                                   .Bold()
                                   .FontColor("#1976d2")
                                   .AlignCenter();

                                // LINHA
                                col.Item().AlignCenter().Text("Certificamos que")
                                    .FontSize(13)
                                    .AlignCenter();

                                // NOME
                                col.Item().AlignCenter()
                                    .Text(userName)
                                    .FontSize(20)
                                    .Bold()
                                    .FontColor("#333333")
                                    .AlignCenter();

                                // CURSO
                                col.Item().AlignCenter()
                                    .Text("Concluiu com êxito o curso:")
                                    .FontSize(13)
                                    .AlignCenter();

                                col.Item().AlignCenter()
                                    .Text(course.Title)
                                    .FontSize(18)
                                    .Bold()
                                    .FontColor("#1976d2")
                                    .AlignCenter();

                                // CARGA HORÁRIA E DATA
                                col.Item().AlignCenter()
                                    .Text($"Duração: {cargaHoraria}  •  Conclusão: {DateTime.Now:dd/MM/yyyy}")
                                    .FontSize(11)
                                    .AlignCenter();

                                // TEXTO INSTITUCIONAL
                                col.Item().AlignCenter()
                                    .Text("Este certificado reconhece o compromisso e a dedicação nos estudos, contribuindo para a promoção da inclusão e do conhecimento sobre o Transtorno do Espectro Autista.")
                                    .FontSize(10)
                                    .FontColor("#555555")
                                    .AlignCenter();

                                // ASSINATURA
                                if (System.IO.File.Exists(assinaturaPath))
                                {
                                    col.Item()
                                       .AlignCenter()
                                       .Height(40)
                                       .Width(130)
                                       .Image(assinaturaPath, ImageScaling.FitArea);
                                }

                                col.Item().AlignCenter().Text("________________________________________")
                                    .FontSize(11)
                                    .AlignCenter();

                                col.Item().AlignCenter().Text("Equipe BeEspectro • Certificação Digital")
                                    .FontSize(9)
                                    .FontColor("#1976d2")
                                    .AlignCenter();

                                col.Item().AlignCenter().Text($"Emitido em {DateTime.Now:dd/MM/yyyy HH:mm}")
                                    .FontSize(8)
                                    .FontColor("#888888")
                                    .AlignCenter();

                                // CÓDIGO AUTENTICAÇÃO
                                col.Item().AlignCenter()
                                    .Text($"Código de autenticação: {codigoAutenticacao}")
                                    .FontSize(8)
                                    .Italic()
                                    .FontColor("#666666")
                                    .AlignCenter();
                            });
                    });
                }).GeneratePdf();

                System.IO.File.WriteAllBytes(filePath, pdfBytes);

                var url = $"/uploads/certificates/{fileName}";
                return Ok(new { message = "Certificado gerado com sucesso!", url, codigoAutenticacao });
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- REJECT -----------------
        [HttpGet("GetRejectedEducations")]
        public IActionResult GetRejectedEducations()
        {
            try
            {
                var list = _context.EducationContents.Where(c => c.Status == "Rejeitado").ToList();
                if (!list.Any())
                    return NotFound("Nenhum conteúdo rejeitado encontrado.");
                return Ok(list);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- CERTIFICATES LIST -----------------
        [HttpGet("GetCertificatesByUser")]
        public IActionResult GetCertificatesByUser([FromQuery] string userEmail)
        {
            try
            {
                erros.Clear();

                if (string.IsNullOrWhiteSpace(userEmail))
                    return BadRequest("O e-mail do usuário é obrigatório.");

                var certDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "certificates");
                if (!Directory.Exists(certDir))
                    return Ok(new List<object>()); // sem certificados ainda

                // Busca todos os arquivos do usuário
                var searchPattern = $"{userEmail.Replace("@", "_").Replace(".", "_")}_*_certificado.pdf";
                var files = Directory.GetFiles(certDir, searchPattern);

                var certificates = files.Select(f => new
                {
                    FileName = Path.GetFileName(f),
                    Url = $"/uploads/certificates/{Path.GetFileName(f)}",
                    CreatedAt = System.IO.File.GetCreationTime(f)
                }).OrderByDescending(c => c.CreatedAt).ToList();

                if (!certificates.Any())
                    return NotFound("Nenhum certificado encontrado para este usuário.");

                return Ok(certificates);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }
    }

    // DTOs
    public class RateRequest
    {
        public string UserEmail { get; set; } = "";
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }

    public class RejectRequest
    {
        public string Moderator { get; set; } = "";
        public string Reason { get; set; } = "";
    }
    public class EducationContentDto
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Author { get; set; } = "";
        public string CreatedBy { get; set; } = "";
        public string ContentType { get; set; } = "Artigo";
        public string FileType { get; set; } = "";

        // Conteúdo
        public string? TextContent { get; set; }
        public string? Url { get; set; }
        public string? Tags { get; set; }

        // Cursos/Eventos
        public string? CourseName { get; set; }
        public int? ModuleOrder { get; set; }
        public DateTime? EventDate { get; set; }
        public TimeSpan? EventTime { get; set; }
        public string? EventLocation { get; set; }

        // Uploads opcionais
        public IFormFile? File { get; set; }   // Arquivo (pdf, doc, etc.)
        public IFormFile? Image { get; set; }  // Imagem (png, jpg, etc.)
    }
}
