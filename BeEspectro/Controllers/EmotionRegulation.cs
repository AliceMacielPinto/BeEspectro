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
using Microsoft.EntityFrameworkCore;

namespace BeEspectro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmotionRegulation : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private List<Erro> erros = new List<Erro>();

        // construtor:
        private readonly IEmailService _email;

        private readonly string jwtSecret = "PiG70VZJulwX5reBI95IL8lr3rIbvlX02i0y";
        public EmotionRegulation(AppDbContext context, IMemoryCache cache, IEmailService email)
        {
            _context = context;
            _cache = cache;
            _email = email;
        }

        // ----------------- CREATE -----------------
        [HttpPost("CreateEmotion")]
        public IActionResult CreateEmotion([FromBody] Emotions emotion)
        {
            try
            {
                erros.Clear();
                if (emotion == null)
                    return BadRequest("Emoção inválida.");

                // Garante que os filhos saibam quem é o "pai"
                foreach (var situation in emotion.EmotionSituation)
                {
                    situation.EmotionId = emotion.Id; // Id ainda é 0 aqui, mas o EF vai resolver
                }

                foreach (var action in emotion.EmotionToDo)
                {
                    action.EmotionId = emotion.Id; // idem
                }

                _context.Emotions.Add(emotion); // já inclui as coleções
                _context.SaveChanges();

                return Ok(emotion);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }


        // ----------------- READ ALL -----------------
        [HttpGet("GetEmotionsByUser/{Email}")]
        public IActionResult GetEmotionsByUser(string Email)
        {
            try
            {
                erros.Clear();

                var emotions = _context.Emotions
                    .Where(e => e.UserCreation == Email)
                    .Include(e => e.EmotionSituation)
                    .Include(e => e.EmotionToDo)
                    .ToList();

                return Ok(emotions);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ BY ID -----------------
        [HttpGet("GetEmotion/{id}")]
        public IActionResult GetEmotion(int id)
        {
            try
            {
                erros.Clear();
                var emotion = _context.Emotions.Find(id);
                if (emotion == null)
                    return NotFound("Emoção não encontrada.");

                return Ok(emotion);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }
               

        // ----------------- DELETE -----------------
        [HttpDelete("DeleteEmotion/{id}")]
        public IActionResult DeleteEmotion(int id)
        {
            try
            {
                erros.Clear();
                var emotion = _context.Emotions.Find(id);
                if (emotion == null)
                    return NotFound("Emoção não encontrada.");

                _context.Emotions.Remove(emotion);
                _context.SaveChanges();

                return Ok($"Emoção {id} removida com sucesso.");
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
