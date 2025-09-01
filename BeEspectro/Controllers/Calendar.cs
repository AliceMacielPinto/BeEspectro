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
    public class Calendar : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private List<Erro> erros = new List<Erro>();

        // construtor:
        private readonly IEmailService _email;

        private readonly string jwtSecret = "PiG70VZJulwX5reBI95IL8lr3rIbvlX02i0y";
        public Calendar(AppDbContext context, IMemoryCache cache, IEmailService email)
        {
            _context = context;
            _cache = cache;
            _email = email;
        }

        // ----------------- CREATE -----------------
        [HttpPost("CreateEvent")]
        public IActionResult CreateEvent([FromBody] EventCalendar evento)
        {
            try
            {
                erros.Clear();
                if (evento == null)
                    return BadRequest("Evento inválido.");

                _context.EventCalendar.Add(evento);
                _context.SaveChanges();

                return Ok(evento);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ ALL -----------------
        [HttpGet("GetEventsByUser/{Email}")]
        public IActionResult GetEventsByUser(string Email)
        {
            try
            {
                erros.Clear();
                var eventos = _context.EventCalendar.Where(e => e.UserCreation == Email).ToList();
                return Ok(eventos);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ BY ID -----------------
        [HttpGet("GetEvent/{id}")]
        public IActionResult GetEvent(int id)
        {
            try
            {
                erros.Clear();
                var evento = _context.EventCalendar.Find(id);
                if (evento == null)
                    return NotFound("Evento não encontrado.");

                return Ok(evento);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- UPDATE -----------------
        [HttpPut("UpdateEvent/{id}")]
        public IActionResult UpdateEvent(int id, [FromBody] EventCalendar evento)
        {
            try
            {
                erros.Clear();
                var existingEvent = _context.EventCalendar.Find(id);
                if (existingEvent == null)
                    return NotFound("Evento não encontrado.");

                // Atualiza os campos
                existingEvent.Title = evento.Title;
                existingEvent.Localization = evento.Localization;
                existingEvent.StartDate = evento.StartDate;
                existingEvent.EndDate = evento.EndDate;
                existingEvent.Observation = evento.Observation;
                existingEvent.AlertMinutes = evento.AlertMinutes;
                existingEvent.Color = evento.Color;
                existingEvent.Participant = evento.Participant;
            
                _context.EventCalendar.Update(existingEvent);
                _context.SaveChanges();

                return Ok(existingEvent);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- DELETE -----------------
        [HttpDelete("DeleteEvent/{id}")]
        public IActionResult DeleteEvent(int id)
        {
            try
            {
                erros.Clear();
                var evento = _context.EventCalendar.Find(id);
                if (evento == null)
                    return NotFound("Evento não encontrado.");

                _context.EventCalendar.Remove(evento);
                _context.SaveChanges();

                return Ok($"Evento {id} removido com sucesso.");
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
