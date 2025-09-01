using BeEspectro.Data;
using BeEspectro.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using static BeEspectro.Models.ClassBeEspectro;
using Google.Apis.Auth;
using Microsoft.Extensions.Caching.Memory;
using BeEspectro.Services;
using Microsoft.Extensions.Logging;

namespace BeEspectro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Reminder : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private List<Erro> erros = new List<Erro>();

        // construtor:
        private readonly IEmailService _email;

        private readonly string jwtSecret = "PiG70VZJulwX5reBI95IL8lr3rIbvlX02i0y";
        public Reminder(AppDbContext context, IMemoryCache cache, IEmailService email)
        {
            _context = context;
            _cache = cache;
            _email = email;
        }

        // ----------------- CREATE -----------------
        [HttpPost("CreateReminder")]
        public IActionResult CreateReminder([FromBody] Reminders reminders)
        {
            try
            {
                erros.Clear();
                if (reminders == null)
                    return BadRequest("Lembrete inválido.");

                _context.Reminders.Add(reminders);
                _context.SaveChanges();

                return Ok(reminders);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ ALL -----------------
        [HttpGet("GetRemindersByUser/{Email}")]
        public IActionResult GetRemindersByUser(string Email)
        {
            try
            {
                erros.Clear();
                var reminders = _context.Reminders.Where(e => e.UserCreation == Email).ToList();
                return Ok(reminders);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ BY ID -----------------
        [HttpGet("GetReminder/{id}")]
        public IActionResult GetReminder(int id)
        {
            try
            {
                erros.Clear();
                var reminders = _context.Reminders.Find(id);
                if (reminders == null)
                    return NotFound("Lembrete não encontrado.");

                return Ok(reminders);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- UPDATE -----------------
        [HttpPut("UpdateReminder/{id}")]
        public IActionResult UpdateReminder(int id, [FromBody] Reminders reminders)
        {
            try
            {
                erros.Clear();
                var existingReminders = _context.Reminders.Find(id);
                if (existingReminders == null)
                    return NotFound("Lembrete não encontrado.");

                // Atualiza os campos
                existingReminders.Title = reminders.Title;
                existingReminders.Description = reminders.Description;
                existingReminders.Date = reminders.Date;
                existingReminders.Time = reminders.Time;
                existingReminders.Active = reminders.Active;

                _context.Reminders.Update(existingReminders);
                _context.SaveChanges();

                return Ok(existingReminders);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- DELETE -----------------
        [HttpDelete("DeleteReminder/{id}")]
        public IActionResult DeleteReminder(int id)
        {
            try
            {
                erros.Clear();
                var reminders = _context.Reminders.Find(id);
                if (reminders == null)
                    return NotFound("Lembrete não encontrado.");

                _context.Reminders.Remove(reminders);
                _context.SaveChanges();

                return Ok($"Lembrete {id} removido com sucesso.");
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

    }
}
