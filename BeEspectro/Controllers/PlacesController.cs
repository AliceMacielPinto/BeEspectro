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
    public class PlacesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private List<Erro> erros = new List<Erro>();

        // construtor:
        private readonly IEmailService _email;

        private readonly string jwtSecret = "PiG70VZJulwX5reBI95IL8lr3rIbvlX02i0y";
        public PlacesController(AppDbContext context, IMemoryCache cache, IEmailService email)
        {
            _context = context;
            _cache = cache;
            _email = email;
        }

        // ----------------- CREATE PLACE -----------------
        [HttpPost("CreatePlace")]
        public IActionResult CreatePlace([FromBody] Places place)
        {
            try
            {
                erros.Clear();
                if (place == null)
                    return BadRequest("Lugar inválido.");

                // Adiciona o lugar
                _context.Places.Add(place);
                _context.SaveChanges();

                return Ok(place);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ ALL PLACES -----------------
        [HttpGet("GetAllPlaces")]
        public IActionResult GetAllPlaces()
        {
            try
            {
                erros.Clear();
                var places = _context.Places.ToList();

                foreach (var place in places)
                {
                    place.Evaluation = _context.Evaluation
                        .Where(ev => ev.PlaceId == place.Id)
                        .ToList();
                }

                return Ok(places);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ PLACE BY ID -----------------
        [HttpGet("GetPlace/{id}")]
        public IActionResult GetPlace(int id)
        {
            try
            {
                erros.Clear();
                var place = _context.Places.Find(id);
                if (place == null)
                    return NotFound("Lugar não encontrado.");
                               
                place.Evaluation = _context.Evaluation
                    .Where(ev => ev.PlaceId == place.Id)
                    .ToList();

                return Ok(place);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- UPDATE PLACE -----------------
        [HttpPut("UpdatePlace/{id}")]
        public IActionResult UpdatePlace(int id, [FromBody] Places updatedPlace)
        {
            try
            {
                erros.Clear();
                var existingPlace = _context.Places.Find(id);
                if (existingPlace == null)
                    return NotFound("Lugar não encontrado.");

                // Atualiza os campos do lugar
                existingPlace.PlaceName = updatedPlace.PlaceName;
                existingPlace.Adress = updatedPlace.Adress;
                existingPlace.Category = updatedPlace.Category;
                existingPlace.Phone = updatedPlace.Phone;
                existingPlace.OpeningHours = updatedPlace.OpeningHours;
                existingPlace.Latitude = updatedPlace.Latitude;
                existingPlace.Longitude = updatedPlace.Longitude;

                _context.Places.Update(existingPlace);
                _context.SaveChanges();
                                                            
                return Ok(existingPlace);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- DELETE PLACE -----------------
        [HttpDelete("DeletePlace/{id}")]
        public IActionResult DeletePlace(int id)
        {
            try
            {
                erros.Clear();
                var place = _context.Places.Find(id);
                if (place == null)
                    return NotFound("Lugar não encontrado.");

                // Remove características e avaliações associadas
                var evaluations = _context.Evaluation.Where(ev => ev.PlaceId == id).ToList();

                _context.Evaluation.RemoveRange(evaluations);
                _context.Places.Remove(place);
                _context.SaveChanges();

                return Ok($"Lugar {id} e dados relacionados removidos com sucesso.");
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- CREATE EVALUATION -----------------
        [HttpPost("CreateEvaluation")]
        public IActionResult CreateEvaluation([FromBody] Evaluation evaluation)
        {
            try
            {
                erros.Clear();
                if (evaluation == null)
                    return BadRequest("Avaliação inválida.");

                var place = _context.Places.Find(evaluation.PlaceId);
                if (place == null)
                    return NotFound("Lugar não encontrado.");

                _context.Evaluation.Add(evaluation);
                _context.SaveChanges();

                return Ok(evaluation);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- GET EVALUATIONS BY PLACE -----------------
        [HttpGet("GetEvaluationsByPlace/{placeId}")]
        public IActionResult GetEvaluationsByPlace(int placeId)
        {
            try
            {
                erros.Clear();
                var evaluations = _context.Evaluation.Where(e => e.PlaceId == placeId).ToList();
                return Ok(evaluations);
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