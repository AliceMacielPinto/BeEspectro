using BeEspectro.Data;
using BeEspectro.Models;
using Microsoft.AspNetCore.Identity.Data;
using BeEspectro.Data;
using BeEspectro.Models;
using BeEspectro.Models.DTOs;
using BeEspectro.Services;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Numerics;
using System.Security.Claims;
using System.Text;
using System.Xml.Linq;
using static BeEspectro.Models.ClassBeEspectro;

namespace BeEspectro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Doctor : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private List<Erro> erros = new List<Erro>();

        // construtor: 
        private readonly IEmailService _email;

        private readonly string jwtSecret =
"PiG70VZJulwX5reBI95IL8lr3rIbvlX02i0y";
        public Doctor(AppDbContext context, IMemoryCache
cache, IEmailService email)
        {
            _context = context;
            _cache = cache;
            _email = email;
        }

        // ----------------- CREATE ----------------- 
        [HttpPost("CreateMedico")]
        public IActionResult CreateMedico([FromBody] Doctors
doctor)
        {
            try
            {
                erros.Clear();
                if (doctor == null)
                    return BadRequest("Médico inválido.");
                doctor.DateCreation =
DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
                doctor.Status = "Pendente";

                _context.Doctors.Add(doctor);
                _context.SaveChanges();

                return Ok(doctor);
            }
            catch (Exception ex)
            {
                var mensagemCompleta =
ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta,
ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ============================================= ========= 
        // NOVO LOGIN PARA MÉDICOS 
        // ============================================= ========= 
        [HttpPost("LoginMedico")] 
        public IActionResult LoginMedico([FromBody] DoctorLoginDto login) 
        { 
            var medico = _context.Doctors.FirstOrDefault(m => m.Email == login.Email && m.CRM == login.CRM); 
 
            if (medico == null || medico.Status != "Aprovado") 
                return Unauthorized("Médico não encontrado ou não aprovado."); 
 
            var claims = new[] 
            { 
                new Claim(ClaimTypes.Name, medico.Email), 
                new Claim(ClaimTypes.Role, "Doctor"), 
                new Claim("TypeOfUser", "3"), 
                new Claim("name", medico.Name ?? "") 
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret) );
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                medico = medico.Name,
                email = medico.Email,
                crm = medico.CRM
            });
        }

        // ----------------- READ ALL ----------------- 
        [HttpGet("GetAllMedicos")] 
        public IActionResult GetAllMedicos() 
        { 
            try 
            { 
                erros.Clear(); 
                var medicos = _context.Doctors.Where(m => m.Status == "Aprovado").ToList(); 
                return Ok(medicos); 
            } 
            catch (Exception ex) 
            { 
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message; 
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), "")); 
                return StatusCode(500, erros); 
            } 
        } 
        [HttpGet("GetAllMedicosBySpeciality")] 
        public IActionResult GetAllMedicosBySpeciality() 
        { 
            try 
            { 
                erros.Clear(); 
                var medicos = _context.Doctors.Where(m => m.Status == "Aprovado").ToList(); 
                return Ok(medicos); 
            } 
            catch (Exception ex) 
            { 
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message; 
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), "")); 
                return StatusCode(500, erros); 
            } 
        } 
 
        // ----------------- READ BY ID ----------------- 
        [HttpGet("GetMedico/{id}")] 
        public IActionResult GetMedico(int id) 
        { 
            try 
            { 
                erros.Clear(); 
                var medico = _context.Doctors.Find(id); 
                if (medico == null) 
                    return NotFound("Médico não encontrado."); 
 
                return Ok(medico); 
            } 
            catch (Exception ex) 
            { 
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message; 
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), "")); 
             return StatusCode(500, erros); 
            } 
        } 
 
        // ----------------- UPDATE ----------------- 
        [HttpPut("UpdateMedico/{id}")] 
        public IActionResult UpdateMedico(int id, [FromBody] Doctors medico) 
        { 
            try 
            { 
                erros.Clear(); 
                var existingMedico = _context.Doctors.Find(id); 
                if (existingMedico == null) 
                    return NotFound("Médico não encontrado."); 
 
                existingMedico.Name = medico.Name; 
                existingMedico.Email = medico.Email; 
                existingMedico.CRM = medico.CRM; 
                existingMedico.Specialty = medico.Specialty; 
                existingMedico.City = medico.City; 
                existingMedico.Address = medico.Address; 
                existingMedico.YearsExperience = medico.YearsExperience; 
                existingMedico.Phone = medico.Phone; 
                existingMedico.PhotoUrl = medico.PhotoUrl; 
                existingMedico.Education = medico.Education; 
                existingMedico.Approach = medico.Approach; 
 
                _context.Doctors.Update(existingMedico); 
                _context.SaveChanges(); 
 
                return Ok(existingMedico); 
            } 
            catch (Exception ex) 
            { 
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message; 
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), "")); 
                return StatusCode(500, erros); 
            } 
        } 
 
        // ----------------- DELETE ----------------- 
        [HttpDelete("DeleteMedico/{id}")] 
        public IActionResult DeleteMedico(int id) 
        { 
            try 
            { 
                erros.Clear(); 
                var medico = _context.Doctors.Find(id); 
                if (medico == null) 
                    return NotFound("Médico não encontrado."); 
 
                _context.Doctors.Remove(medico); 
                _context.SaveChanges(); 
 
                return Ok($"Médico {id} removido com sucesso."); 
            } 
            catch (Exception ex) 
            { 
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message; 
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), "")); 
                return StatusCode(500, erros); 
            } 
        } 
 
        [HttpGet("GetAllUnApprovedMedicos")] 
        public IActionResult GetAllUnApprovedMedicos() 
        { 
            try 
            { 
                erros.Clear(); 
                var medicos = _context.Doctors.Where(m => m.Status == "Pendente").ToList(); 
                return Ok(medicos); 
            } 
            catch (Exception ex) 
            {               
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message; 
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), "")); 
                return StatusCode(500, erros); 
            } 
        } 
 
        // ----------------- APPROVE ----------------- 
        [HttpPatch("AprovarMedico/{id}")] 
        public IActionResult AprovarMedico(int id) 
        { 
            try 
            { 
                erros.Clear(); 
                var medico = _context.Doctors.Find(id); 
                if (medico == null) 
                    return NotFound("Médico não encontrado."); 
 
                medico.Status = "Aprovado"; 
 
                _context.Doctors.Update(medico); 
                _context.SaveChanges(); 
 
                return Ok($"Médico {medico.Name} aprovado com sucesso."); 
            } 
            catch (Exception ex) 
            { 
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message; 
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), "")); 
                return StatusCode(500, erros); 
            } 
        } 
 
        // ----------------- REJECT ----------------- 
        [HttpPatch("RejeitarMedico/{id}")] 
        public IActionResult RejeitarMedico(int id) 
        { 
            try 
            { 
                erros.Clear(); 
                var medico = _context.Doctors.Find(id); 
                if (medico == null) 
                    return NotFound("Médico não encontrado."); 
 
                medico.Status = "Rejeitado"; 
 
                _context.Doctors.Update(medico); 
                _context.SaveChanges(); 
 
                return Ok($"Médico {medico.Name} rejeitado com sucesso."); 
            } 
            catch (Exception ex) 
            { 
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message; 
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), "")); 
                return StatusCode(500, erros); 
            } 
        } 
 
        // SERVIÇOS ELISIANA 
        // OBTER UM PROFISSIONAL POR ID  
        [HttpGet("GetProfessional/{id}")] 
        public async Task<ActionResult<Doctors>> GetById(int id) 
        { 
            var professional = await _context.Doctors 
                                             .Include(p => p.Reviews) 
                                             .FirstOrDefaultAsync(p => p.Id == id); 
 
            if (professional == null) 
                return NotFound(new { message = "Profissional não encontrado" }); 
 
            return Ok(professional); 
        } 
 
        // ADICIONAR AVALIAÇÃO  
        [HttpPost("AddReview/{id}")] 
        public async Task<ActionResult> AddReview(int id, [FromBody] ProfessionalReview review) 
        { 
            var professional = await _context.Doctors.FindAsync(id); 
            if (professional == null) 
                return NotFound(new { message = "Profissional não encontrado" }); 
 
            review.ProfessionalId = id; 
            review.DateCreated = DateTime.Now; 
 
            _context.ProfessionalReviews.Add(review); 
            await _context.SaveChangesAsync(); 
 
            return Ok(review); 
        } 
 
        // LISTAR AVALIAÇÕES DE UM PROFISSIONAL  
        [HttpGet("GetReviews/{id}")] 
        public async Task<ActionResult<IEnumerable<ProfessionalReview>>> GetReviews(int id) 
        { 
            var reviews = await _context.ProfessionalReviews 
                                        .Include(r => r.User) 
                                        .Where(r => r.ProfessionalId == id) 
                                        .ToListAsync(); 
 
            return Ok(reviews); 
        } 
 
        // CONSULTAS 
        // ----------------- CREATE CONSULTA ----------------- 
        [HttpPost("CreateConsulta")] 
        public IActionResult CreateConsulta([FromBody] Consultas consulta) 
        { 
            try 
            { 
                erros.Clear(); 
                if (consulta == null) 
                    return BadRequest("Consulta inválida."); 
 
                // Status inicial 
                consulta.Status = "Aguardando Aprovação"; 
 
                _context.Consultas.Add(consulta); 
                _context.SaveChanges(); 
 
                return Ok(consulta); 
            } 
            catch (Exception ex) 
            { 
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message; 
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), "")); 
                return StatusCode(500, erros); 
            } 
        } 
 
        // ----------------- GET CONSULTAS BY USER ----------------- 
        [HttpGet("GetConsultasByUser/{userId}")] 
        public IActionResult GetConsultasByUser(int userId) 
        { 
            try 
            { 
                erros.Clear(); 
                var consultas = _context.Consultas 
                    .Where(c => c.UserId == userId) 
                    .ToList(); 
                return Ok(consultas); 
            } 
            catch (Exception ex) 
            { 
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message; 
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), "")); 
                return StatusCode(500, erros); 
            } 
        } 
 
        // ----------------- GET CONSULTAS BY MEDICO ----------------- 
        [HttpGet("GetConsultasByMedico/{medicoId}")] 
        public IActionResult GetConsultasByMedico(int medicoId) 
        { 
            try 
            { 
                erros.Clear(); 
                var consultas = _context.Consultas 
                    .Where(c => c.MedicoId == medicoId) 
                    .ToList(); 
                return Ok(consultas); 
            } 
            catch (Exception ex) 
            { 
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message; 
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), "")); 
                return StatusCode(500, erros); 
            } 
        } 
 
        // ----------------- UPDATE STATUS ----------------- 
        [HttpPut("UpdateConsultaStatus/{id}")] 
        public IActionResult UpdateConsultaStatus(int id, [FromBody] string status) 
        { 
            try 
            { 
                erros.Clear(); 
                var consulta = _context.Consultas.FirstOrDefault(c => c.Id == id); 
 
                if (consulta == null) 
                    return NotFound("Consulta não encontrada."); 
 
                consulta.Status = status; 
                _context.SaveChanges(); 
 
                return Ok(consulta); 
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