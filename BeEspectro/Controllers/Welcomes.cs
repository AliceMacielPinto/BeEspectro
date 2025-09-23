using BeEspectro.Data;
using BeEspectro.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace BeEspectro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WelcomesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly List<ClassBeEspectro.Erro> erros = new();

        public WelcomesController(AppDbContext context)
        {
            _context = context;
        }

        // ----------------- CREATE ----------------- 
        [HttpPost("CreateWelcome")]
        public IActionResult CreateWelcome([FromBody] ClassBeEspectro.Welcomes welcome)
        {
            try
            {
                erros.Clear();
                if (welcome == null)
                    return BadRequest("Acolhimento inválido.");

                if (string.IsNullOrWhiteSpace(welcome.Title) || welcome.Title.Length > 80)
                    return BadRequest("O título é obrigatório e deve ter no máximo 80 caracteres.");

                if (!string.IsNullOrEmpty(welcome.Url) && !Uri.IsWellFormedUriString(welcome.Url, UriKind.Absolute))
                    return BadRequest("A URL fornecida é inválida.");

                _context.Welcomes.Add(welcome);
                _context.SaveChanges();

                return Ok(welcome);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new ClassBeEspectro.Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ ALL BY USER ----------------- 
        [HttpGet("GetWelcomesByUser/{Email}")]
        public IActionResult GetWelcomesByUser(string Email)
        {
            try
            {
                erros.Clear();
                var welcomes = _context.Welcomes
                    .Where(w => w.UserCreation == Email)
                    .ToList();

                foreach (var item in welcomes)
                {
                    Console.WriteLine($"[LOG] Usuário {Email} acessou a seção {item.Id} em {DateTime.Now}");
                }

                return Ok(welcomes);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new ClassBeEspectro.Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ BY ID ----------------- 
        [HttpGet("GetWelcome/{id}")]
        public IActionResult GetWelcome(int id)
        {
            try
            {
                erros.Clear();
                var welcome = _context.Welcomes.Find(id);
                if (welcome == null)
                    return NotFound("Acolhimento não encontrado.");

                Console.WriteLine($"[LOG] Seção {id} acessada em {DateTime.Now}");

                return Ok(welcome);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new ClassBeEspectro.Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- UPDATE ----------------- 
        [HttpPut("UpdateWelcome/{id}")]
        public IActionResult UpdateWelcome(int id, [FromBody] ClassBeEspectro.Welcomes welcome)
        {
            try
            {
                erros.Clear();
                var existing = _context.Welcomes.Find(id);
                if (existing == null)
                    return NotFound("Acolhimento não encontrado.");

                if (string.IsNullOrWhiteSpace(welcome.Title) || welcome.Title.Length > 80)
                    return BadRequest("O título é obrigatório e deve ter no máximo 80 caracteres.");

                if (!string.IsNullOrEmpty(welcome.Url) && !Uri.IsWellFormedUriString(welcome.Url, UriKind.Absolute))
                    return BadRequest("A URL fornecida é inválida.");

                existing.Title = welcome.Title;
                existing.Description = welcome.Description;
                existing.ContentType = welcome.ContentType;
                existing.Url = welcome.Url;
                existing.File = welcome.File;
                existing.ButtonText = welcome.ButtonText;
                existing.ButtonAction = welcome.ButtonAction;
                existing.AltText = welcome.AltText;
                existing.Transcript = welcome.Transcript;
                existing.Tags = welcome.Tags;

                _context.Welcomes.Update(existing);
                _context.SaveChanges();

                return Ok(existing);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new ClassBeEspectro.Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- DELETE ----------------- 
        [HttpDelete("DeleteWelcome/{id}")]
        public IActionResult DeleteWelcome(int id)
        {
            try
            {
                erros.Clear();
                var welcome = _context.Welcomes.Find(id);
                if (welcome == null)
                    return NotFound("Acolhimento não encontrado.");

                _context.Welcomes.Remove(welcome);
                _context.SaveChanges();

                return Ok($"Acolhimento {id} removido com sucesso.");
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new ClassBeEspectro.Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- MARCAR COMO LIDO ----------------- 
        [HttpPost("MarkAsRead/{id}")]
        public IActionResult MarkAsRead(int id, [FromQuery] string userEmail)
        {
            try
            {
                erros.Clear();
                var welcome = _context.Welcomes.Find(id);
                if (welcome == null)
                    return NotFound("Acolhimento não encontrado.");

                Console.WriteLine($"[PROGRESSO] Usuário {userEmail} marcou seção {id} como lida em {DateTime.Now}");

                return Ok($"Seção {id} marcada como lida para o usuário {userEmail}.");
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new ClassBeEspectro.Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }
    }
}