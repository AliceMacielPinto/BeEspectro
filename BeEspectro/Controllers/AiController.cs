using BeEspectro.Data;
using BeEspectro.Models;
using BeEspectro.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeEspectro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AiController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AiController(AppDbContext context)
        {
            _context = context;
        }

        // 🗣️ Usuário conversa com a IA
        [HttpPost("Ask")]
        public IActionResult Ask([FromBody] AiMessageDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Question))
                return BadRequest("Pergunta inválida.");

            var normalized = dto.Question.Trim().ToLower();

            var known = _context.AiMessages
                .AsNoTracking()
                .FirstOrDefault(a => a.Question.ToLower() == normalized);

            if (known != null)
                return Ok(new { answer = known.Answer, learned = false });

            // se não souber, salva a pergunta pra aprender depois
            var newMsg = new AiMessage
            {
                Question = dto.Question,
                Answer = "Ainda não sei responder isso, mas vou aprender em breve 😊"
            };

            _context.AiMessages.Add(newMsg);
            _context.SaveChanges();

            return Ok(new { answer = newMsg.Answer, learned = true });
        }

        // 🧠 Treinar IA com resposta
        [HttpPost("Train")]
        public IActionResult Train([FromBody] AiMessageDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Question) || string.IsNullOrWhiteSpace(dto.Answer))
                return BadRequest("Pergunta e resposta são obrigatórias.");

            var normalized = dto.Question.Trim().ToLower();

            var existing = _context.AiMessages
                .FirstOrDefault(a => a.Question.ToLower() == normalized);

            if (existing != null)
            {
                existing.Answer = dto.Answer;
                _context.SaveChanges();
                return Ok(new { message = "Resposta atualizada com sucesso!" });
            }

            _context.AiMessages.Add(new AiMessage
            {
                Question = dto.Question,
                Answer = dto.Answer
            });
            _context.SaveChanges();

            return Ok(new { message = "Nova resposta aprendida!" });
        }

        // 📋 Listar todas perguntas conhecidas
        [HttpGet("List")]
        public IActionResult List()
        {
            var list = _context.AiMessages.OrderByDescending(a => a.Id).ToList();
            return Ok(list);
        }
    }
}
