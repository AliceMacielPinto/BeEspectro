using BeEspectro.Data;
using BeEspectro.Models;
using BeEspectro.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using static BeEspectro.Models.ClassBeEspectro;
using static BeEspectro.Models.Dtos.CommunicationDto;

namespace BeEspectro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommunicationController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private List<Erro> erros = new List<Erro>();

        public CommunicationController(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        // ----------------- CREATE CATEGORY -----------------
        // CREATE CATEGORY
        [HttpPost("CreateCategory")]
        public IActionResult CreateCategory([FromBody] CategoryDto dto)
        {
            try
            {
                erros.Clear();
                if (dto == null) return BadRequest("Categoria inválida.");

                var category = new Category { Name = dto.Name, IconUrl = dto.IconUrl };
                _context.Categories.Add(category);
                _context.SaveChanges();

                return Ok(category);
            }
            catch (Exception ex)
            {
                erros.Add(new Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // GET ALL CATEGORIES
        [HttpGet("GetCategories")]
        public IActionResult GetCategories()
        {
            try
            {
                erros.Clear();
                var categories = _context.Categories.Include(c => c.Pictograms).ToList();
                return Ok(categories);
            }
            catch (Exception ex)
            {
                erros.Add(new Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // CREATE PICTOGRAM
        [HttpPost("CreatePictogram")]
        public IActionResult CreatePictogram([FromBody] PictogramDto dto)
        {
            try
            {
                erros.Clear();
                if (dto == null) return BadRequest("Pictograma inválido.");

                var pictogram = new Pictogram
                {
                    Name = dto.Name,
                    ImageUrl = dto.ImageUrl,
                    VoiceUrl = dto.VoiceUrl,
                    CategoryId = dto.CategoryId
                };

                _context.Pictograms.Add(pictogram);
                _context.SaveChanges();

                return Ok(pictogram);
            }
            catch (Exception ex)
            {
                erros.Add(new Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // GET PICTOGRAMS BY CATEGORY
        [HttpGet("GetPictograms/{categoryId}")]
        public IActionResult GetPictograms(int categoryId)
        {
            try
            {
                erros.Clear();
                var pictograms = _context.Pictograms.Where(p => p.CategoryId == categoryId).ToList();
                return Ok(pictograms);
            }
            catch (Exception ex)
            {
                erros.Add(new Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetAllPictograms")]
        public IActionResult GetAllPictograms()
        {
            try
            {
                erros.Clear();
                var pictograms = _context.Pictograms.ToList();
                return Ok(pictograms);
            }
            catch (Exception ex)
            {
                erros.Add(new Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // SEND MESSAGE
        [HttpPost("SendMessage")]
        public IActionResult SendMessage([FromBody] MessageDto dto)
        {
            try
            {
                erros.Clear();
                if (dto == null) return BadRequest("Mensagem inválida.");

                var message = new Message
                {
                    UserProfileId = dto.UserProfileId,
                    Text = dto.Text,
                    SentAt = DateTime.UtcNow,
                    Pictograms = _context.Pictograms
                        .Where(p => dto.PictogramIds.Contains(p.Id))
                        .ToList()
                };

                _context.Messages.Add(message);
                _context.SaveChanges();

                return Ok(message);
            }
            catch (Exception ex)
            {
                erros.Add(new Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // GET MESSAGES BY USER
        [HttpGet("GetMessages/{userId}")]
        public IActionResult GetMessages(int userId)
        {
            try
            {
                erros.Clear();
                var messages = _context.Messages
                    .Include(m => m.Pictograms)
                    .Where(m => m.UserProfileId == userId)
                    .OrderByDescending(m => m.SentAt)
                    .ToList();

                return Ok(messages);
            }
            catch (Exception ex)
            {
                erros.Add(new Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ADD FAVORITE
        [HttpPost("AddFavorite")]
        public IActionResult AddFavorite([FromBody] FavoriteItemDto dto)
        {
            try
            {
                erros.Clear();
                if (dto == null) return BadRequest("Favorito inválido.");

                var favorite = new FavoriteItem
                {
                    UserId = dto.UserId,
                    Text = dto.Text,
                    Pictograms = _context.Pictograms
                        .Where(p => dto.PictogramIds.Contains(p.Id))
                        .ToList()
                };

                _context.FavoriteItems.Add(favorite);
                _context.SaveChanges();

                return Ok(favorite);
            }
            catch (Exception ex)
            {
                erros.Add(new Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetFavorites/{userId}")]
        public IActionResult GetFavorites(int userId)
        {
            try
            {
                erros.Clear();
                var favorites = _context.FavoriteItems
                    .Include(f => f.Pictograms)
                    .Where(f => f.UserId == userId)
                    .ToList();

                return Ok(favorites);
            }
            catch (Exception ex)
            {
                erros.Add(new Erro(500, ex.Message, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }
    }
}
