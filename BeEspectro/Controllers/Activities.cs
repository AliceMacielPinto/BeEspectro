using BeEspectro.Data;
using BeEspectro.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace BeEspectro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActivitiesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly List<ClassBeEspectro.Erro> erros = new();

        public ActivitiesController(AppDbContext context)
        {
            _context = context;
        }

        // ----------------- CREATE ----------------- 
        [HttpPost("CreateActivity")]
        public async Task<IActionResult> CreateActivity(
            [FromForm] string Name,
            [FromForm] DateTime Date,
            [FromForm] TimeSpan Time,
            [FromForm] int DurationMinutes,
            [FromForm] string Observations,
            [FromForm] string UserEmail,
            [FromForm] string? Professional,
            [FromForm] string? Location,
            [FromForm] bool RepeatWeekly,
            [FromForm] int? MinutesBefore,
            [FromForm] string? Color, // NOVO 
            IFormFile? File)
        {
            try
            {
                erros.Clear();

                if (string.IsNullOrWhiteSpace(Name))
                    return BadRequest("O nome da atividade é obrigatório.");
                if (Date == default)
                    return BadRequest("A data é obrigatória.");
                if (Time == default)
                    return BadRequest("O horário é obrigatório.");
                if (DurationMinutes <= 0)
                    return BadRequest("A duração deve ser maior que zero.");

                string? filePath = null;
                if (File != null && File.Length > 0)
                {
                    var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
                    var ext = Path.GetExtension(File.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext))
                        return BadRequest("Tipo de arquivo não permitido.");
                    if (File.Length > 5 * 1024 * 1024)
                        return BadRequest("Tamanho máximo de 5MB excedido.");

                    var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "activities");
                    if (!Directory.Exists(uploadsPath))
                        Directory.CreateDirectory(uploadsPath);

                    var fileName = Guid.NewGuid().ToString() + ext;
                    var fullPath = Path.Combine(uploadsPath, fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await File.CopyToAsync(stream);
                    }
                    filePath = $"uploads/activities/{fileName}";
                }

                var activity = new ClassBeEspectro.Activity
                {
                    Name = Name,
                    Date = Date,
                    Time = Time,
                    DurationMinutes = DurationMinutes,
                    Observations = Observations,
                    UserEmail = UserEmail,
                    Professional = Professional,
                    Location = Location,
                    RepeatWeekly = RepeatWeekly,
                    MinutesBefore = MinutesBefore,
                    Attachment = filePath,
                    Color = !string.IsNullOrEmpty(Color) ? Color : "#a5d6a7"
                };

                _context.Activities.Add(activity);
                _context.SaveChanges();

                // Se repetir semanalmente, criar próximas 4 ocorrências 
                if (RepeatWeekly)
                {
                    for (int i = 1; i <= 4; i++)
                    {
                        var nextActivity = new ClassBeEspectro.Activity
                        {
                            Name = activity.Name,
                            Date = activity.Date.AddDays(7 * i),
                            Time = activity.Time,
                            DurationMinutes = activity.DurationMinutes,
                            Observations = activity.Observations,
                            UserEmail = activity.UserEmail,
                            Professional = activity.Professional,
                            Location = activity.Location,
                            RepeatWeekly = activity.RepeatWeekly,
                            MinutesBefore = activity.MinutesBefore,
                            Attachment = activity.Attachment,
                            Color = activity.Color
                        };
                        _context.Activities.Add(nextActivity);
                    }
                    _context.SaveChanges();
                }

                return Ok(activity);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- UPDATE ----------------- 
        [HttpPut("UpdateActivity/{id}")]
        public async Task<IActionResult> UpdateActivity(
            int id,
            [FromForm] string Name,
            [FromForm] DateTime Date,
            [FromForm] TimeSpan Time,
            [FromForm] int DurationMinutes,
            [FromForm] string Observations,
            [FromForm] string UserEmail,
            [FromForm] string? Professional,
            [FromForm] string? Location,
            [FromForm] bool RepeatWeekly,
            [FromForm] int? MinutesBefore,
            [FromForm] string? Color, // NOVO 
            IFormFile? File)
        {
            try
            {
                erros.Clear();
                var existing = _context.Activities.Find(id);
                if (existing == null)
                    return NotFound("Atividade não encontrada.");

                existing.Name = Name;
                existing.Date = Date;
                existing.Time = Time;
                existing.DurationMinutes = DurationMinutes;
                existing.Observations = Observations;
                existing.UserEmail = UserEmail;
                existing.Professional = Professional;
                existing.Location = Location;
                existing.RepeatWeekly = RepeatWeekly;
                existing.MinutesBefore = MinutesBefore;
                existing.Color = !string.IsNullOrEmpty(Color) ? Color : existing.Color;

                if (File != null && File.Length > 0)
                {
                    var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg", ".png" };
                    var ext = Path.GetExtension(File.FileName).ToLowerInvariant();
                    if (!allowedExtensions.Contains(ext))
                        return BadRequest("Tipo de arquivo não permitido.");
                    if (File.Length > 5 * 1024 * 1024)
                        return BadRequest("Tamanho máximo de 5MB excedido.");

                    var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "activities");
                    if (!Directory.Exists(uploadsPath))
                        Directory.CreateDirectory(uploadsPath);

                    var fileName = Guid.NewGuid().ToString() + ext;
                    var fullPath = Path.Combine(uploadsPath, fileName);
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await File.CopyToAsync(stream);
                    }
                    existing.Attachment = $"uploads/activities/{fileName}";
                }

                _context.Activities.Update(existing);
                _context.SaveChanges();

                return Ok(existing);
            }
            catch (Exception ex)
            {
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- TOGGLE COMPLETED ----------------- 
        [HttpPost("ToggleCompleted/{id}")]
        public IActionResult ToggleCompleted(int id, [FromQuery] bool isCompleted, [FromQuery] string? comment)
        {
            try
            {
                erros.Clear();
                var activity = _context.Activities.Find(id);
                if (activity == null)
                    return NotFound("Atividade não encontrada.");

                activity.IsCompleted = isCompleted;
                activity.CompletionComment = comment;

                _context.Activities.Update(activity);
                _context.SaveChanges();

                return Ok(new
                {
                    Message = isCompleted
                        ? $"✅ Atividade { id} marcada como realizada.Ótimo trabalho!" 
                        : $"⏳ Atividade { id} marcada como não realizada.", 
                    Activity = activity
                });
        } 
            catch (Exception ex) 
            { 
                erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), "")); 
                return StatusCode(500, erros);
    }
}

// ----------------- GET ACTIVITIES BY USER ----------------- 
[HttpGet("GetActivitiesByUser/{email}")]
public IActionResult GetActivitiesByUser(
    string email,
    [FromQuery] DateTime? startDate,
    [FromQuery] DateTime? endDate,
    [FromQuery] string? status,
    [FromQuery] string? professional)
{
    try
    {
        var query = _context.Activities
            .Where(a => a.UserEmail == email);

        if (startDate.HasValue)
            query = query.Where(a => a.Date >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(a => a.Date <= endDate.Value);

        if (!string.IsNullOrEmpty(status))
        {
            if (status.ToLower() == "completed")
                query = query.Where(a => a.IsCompleted);
            else if (status.ToLower() == "pending")
                query = query.Where(a => !a.IsCompleted);
        }

        if (!string.IsNullOrEmpty(professional))
            query = query.Where(a => a.Professional != null && a.Professional.Contains(professional));

        var list = query
            .AsEnumerable()
            .OrderBy(a => a.Date)
            .ThenBy(a => a.Time)
            .ToList();

        return Ok(list);
    }
    catch (Exception ex)
    {
        erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
        return StatusCode(500, erros);
    }
}

// ----------------- GET ACTIVITY BY ID ----------------- 
[HttpGet("GetActivity/{id}")]
public IActionResult GetActivity(int id)
{
    var activity = _context.Activities.Find(id);
    if (activity == null) return NotFound("Atividade não encontrada.");
    return Ok(activity);
}

// ----------------- DELETE ----------------- 
[HttpDelete("DeleteActivity/{id}")]
public IActionResult DeleteActivity(int id)
{
    var activity = _context.Activities.Find(id);
    if (activity == null) return NotFound("Atividade não encontrada.");

    _context.Activities.Remove(activity);
    _context.SaveChanges();

    return Ok($"Atividade {id} removida com sucesso.");
}

// ----------------- GET PROGRESS BY USER ----------------- 
[HttpGet("GetProgressByUser/{email}")]
public IActionResult GetProgressByUser(string email)
{
    try
    {
        var activities = _context.Activities
            .Where(a => a.UserEmail == email)
            .ToList();

        if (!activities.Any())
            return Ok(new { Message = "Nenhuma atividade encontrada para este usuário." });

        int total = activities.Count;
        int completed = activities.Count(a => a.IsCompleted);
        double percent = total > 0 ? (completed * 100.0 / total) : 0;

        var lastComments = activities
            .Where(a => !string.IsNullOrEmpty(a.CompletionComment))
            .OrderByDescending(a => a.Date)
            .Take(5)
            .Select(a => new { a.Name, a.CompletionComment });

        return Ok(new
        {
            TotalActivities = total,
            CompletedActivities = completed,
            Percentage = Math.Round(percent, 2),
            LastComments = lastComments
        });
    }
    catch (Exception ex)
    {
        erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
        return StatusCode(500, erros);
    }
}

// ----------------- GET ACTIVITIES AS CALENDAR EVENTS ----------------- 
[HttpGet("GetCalendarEventsByUser/{email}")]
public IActionResult GetCalendarEventsByUser(string email)
{
    try
    {
        var activities = _context.Activities
            .Where(a => a.UserEmail == email)
            .ToList();

        var events = activities.Select(a =>
        {
            var start = a.Date.Date + a.Time;
            var end = start.AddMinutes(a.DurationMinutes > 0 ? a.DurationMinutes : 30);

            return new
            {
                Id = a.ActivityId,
                Title = a.Name,
                Localization = a.Location,
                StartDate = start.ToString("yyyy-MM-ddTHH:mm"),
                EndDate = end.ToString("yyyy-MM-ddTHH:mm"),
                Observation = a.Observations,
                AlertMinutes = a.MinutesBefore?.ToString(),
                Color = !string.IsNullOrEmpty(a.Color) ? a.Color : "#a5d6a7",
                Participant = a.Professional,
                DateCreation = a.CreatedAt.ToString("yyyy-MM-ddTHH:mm"),
                UserCreation = a.UserEmail
            };
        });

        return Ok(events);
    }
    catch (Exception ex)
    {
        erros.Add(new ClassBeEspectro.Erro(500, ex.Message, ex.ToString(), ""));
        return StatusCode(500, erros);
    }
} 
    } 
}