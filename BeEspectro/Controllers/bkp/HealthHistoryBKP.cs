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
using BeEspectro.Data;
using BeEspectro.Models.HealthHistory;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;


namespace BeEspectro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthHistoryBKPController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private List<Erro> erros = new List<Erro>();

        // construtor:
        private readonly IEmailService _email;

        private readonly string jwtSecret = "PiG70VZJulwX5reBI95IL8lr3rIbvlX02i0y";
        public HealthHistoryBKPController(AppDbContext context, IMemoryCache cache, IEmailService email)
        {
            _context = context;
            _cache = cache;
            _email = email;
        }

        // ----------------- CREATE -----------------
        [HttpPost("CreateExam")]
        public IActionResult CreateExam([FromBody] Exams exam)
        {
            try
            {
                erros.Clear();
                if (exam == null)
                    return BadRequest("Exame inválido.");

                _context.Exams.Add(exam);
                _context.SaveChanges();

                return Ok(exam);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ ALL -----------------
        [HttpGet("GetExamsByUser/{Email}")]
        public IActionResult GetExamsByUser(string Email)
        {
            try
            {
                erros.Clear();
                var exames = _context.Exams.Where(e => e.UserCreation == Email).ToList();
                return Ok(exames);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ BY ID -----------------
        [HttpGet("GetExam/{id}")]
        public IActionResult GetExam(int id)
        {
            try
            {
                erros.Clear();
                var exame = _context.Exams.Find(id);
                if (exame == null)
                    return NotFound("Exame não encontrado.");

                return Ok(exame);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- UPDATE -----------------
        [HttpPut("UpdateExam/{id}")]
        public IActionResult UpdateExam(int id, [FromBody] Exams exam)
        {
            try
            {
                erros.Clear();
                var existingExam = _context.Exams.Find(id);
                if (existingExam == null)
                    return NotFound("Exame não encontrado.");

                // Atualiza os campos
                existingExam.Title = exam.Title;
                existingExam.Description = exam.Description;
                existingExam.Observation = exam.Observation;
                existingExam.ResponsibleDoctor = exam.ResponsibleDoctor;
                existingExam.File = exam.File;
                existingExam.TypeOfFile = exam.TypeOfFile;
                existingExam.Link = exam.Link;

                _context.Exams.Update(existingExam);
                _context.SaveChanges();

                return Ok(existingExam);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- DELETE -----------------
        [HttpDelete("DeleteExam/{id}")]
        public IActionResult DeleteExam(int id)
        {
            try
            {
                erros.Clear();
                var exame = _context.Exams.Find(id);
                if (exame == null)
                    return NotFound("Exame não encontrado.");

                _context.Exams.Remove(exame);
                _context.SaveChanges();

                return Ok($"Exame {id} removido com sucesso.");
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ============================ 
        // THERAPIES 
        // ============================ 

        [Authorize]
        [HttpPost("Therapies")]
        public async Task<IActionResult> CreateTherapy(
            [FromForm] string Title,
            [FromForm] string Description,
            [FromForm] DateTime Date,
            [FromForm] string PatientEmail,
            [FromForm] string ResponsibleDoctorEmail,
            [FromForm] string? Location,
            [FromForm] string? Observations,
            IFormFile? File)
        {
            var userEmail = User.Identity?.Name;
            if (string.IsNullOrEmpty(userEmail)) return Unauthorized();

            var roleClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            var typeOfUserClaim = User.Claims.FirstOrDefault(c => c.Type.Contains("TypeOfUser"))?.Value;
            var isDoctor = roleClaim == "Doctor" || typeOfUserClaim == "3";

            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Email == userEmail);

            // Upload 
            string? fileName = null;
            if (File != null && File.Length > 0)
            {
                var extension = Path.GetExtension(File.FileName).ToLower();
                if (!new[] { ".pdf", ".jpg", ".jpeg", ".png" }.Contains(extension))
                    return BadRequest("Arquivo inválido.");
                if (File.Length > 5 * 1024 * 1024)
                    return BadRequest("Tamanho máximo 5MB.");

                var uploadsPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Uploads");
                Directory.CreateDirectory(uploadsPath);

                fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadsPath, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await File.CopyToAsync(stream);
            }

            var therapy = new HealthTherapy
            {
                Title = Title,
                Description = Description,
                File = fileName,
                Date = Date,
                PatientEmail = PatientEmail,
                UserEmail = userEmail,
                //ResponsibleDoctorEmail = ResponsibleDoctorEmail,
                Location = Location,
                Observations = Observations,
                DateCreated = DateTime.Now,
                Status = "Pendente"
            };

            if (isDoctor && doctor != null && doctor.Status == "Aprovado" && !string.IsNullOrEmpty(doctor.CRM))
            {
                therapy.Status = "Aprovado";
            //    therapy.Doctor = doctor.Name;
             //   therapy.ApprovedBy = doctor.Name;
              //  therapy.ApprovedAt = DateTime.Now;
            }

            _context.HealthTherapies.Add(therapy);
            await _context.SaveChangesAsync();
            return Ok(therapy);
        }

        [Authorize]
        [HttpGet("Therapies/ById/{id:int}")]
        public async Task<IActionResult> GetTherapyById(int id)
        {
            var therapy = await _context.HealthTherapies.FindAsync(id);
            if (therapy == null) return NotFound();
            return Ok(therapy);
        }

        [Authorize]
        [HttpGet("Therapies/ByEmail/{email}")]
        public async Task<IActionResult> GetTherapiesByEmail(string email)
        {
            var userEmail = User.Identity?.Name;
            var roleClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            var typeOfUserClaim = User.Claims.FirstOrDefault(c => c.Type.Contains("TypeOfUser"))?.Value;
            var isDoctor = roleClaim == "Doctor" || typeOfUserClaim == "3";

            // Permite médico visualizar todas as terapias 
            if (isDoctor)
            {
                var all = await _context.HealthTherapies
                    .Where(t => t.PatientEmail == email || t.UserEmail == email)
                    .ToListAsync();
                return Ok(all);
            }

            // Paciente só vê se for dono do registro 
            var list = await _context.HealthTherapies
                .Where(t =>
                    (t.PatientEmail == userEmail || t.UserEmail == userEmail) &&
                    t.Status == "Aprovado" // paciente só vê aprovadas 
                )
                .ToListAsync();

            return Ok(list);
        }

        [Authorize]
        [HttpPut("Therapies/Update/{id}")]
        public async Task<IActionResult> UpdateTherapy(int id,
            [FromForm] string Title,
            [FromForm] string Description,
            [FromForm] string Doctor,
            [FromForm] string UserEmail,
            [FromForm] DateTime Date,
            [FromForm] string? Location,
            [FromForm] string? Observations,
            IFormFile? File)
        {
            var therapy = await _context.HealthTherapies.FindAsync(id);
            if (therapy == null) return NotFound();

            therapy.Title = Title;
            therapy.Description = Description;
           // therapy.Doctor = Doctor;
            therapy.UserEmail = UserEmail;
            therapy.Date = Date;
            therapy.Location = Location;
            therapy.Observations = Observations;

            if (File != null && File.Length > 0)
            {
                var extension = Path.GetExtension(File.FileName).ToLower();
                if (!new[] { ".pdf", ".jpg", ".jpeg", ".png" }.Contains(extension))
                    return BadRequest("Arquivo inválido.");
                if (File.Length > 5 * 1024 * 1024)
                    return BadRequest("Tamanho máximo 5MB.");

                var uploadsPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Uploads");
                Directory.CreateDirectory(uploadsPath);

                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadsPath, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await File.CopyToAsync(stream);

                therapy.File = fileName;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Terapia atualizada com sucesso!" });
        }

        [Authorize]
        [HttpGet("Therapies/Pending")]
        public async Task<IActionResult> GetPendingTherapies()
        {
            var list = await _context.HealthTherapies
                .Where(t => t.Status == "Pendente")
                .ToListAsync();

            return Ok(list);
        }

        [Authorize]
        [HttpPost("Therapies/Approve/{id}")]
        public async Task<IActionResult> ApproveTherapy(int id)
        {
            var therapy = await _context.HealthTherapies.FindAsync(id);
            if (therapy == null) return NotFound();

            therapy.Status = "Aprovado";
        //    therapy.ApprovedBy = User.Identity?.Name ?? "Sistema";
        //    therapy.ApprovedAt = DateTime.Now;
        //    therapy.RejectionReason = null; // limpa motivo se aprovado 

            await _context.SaveChangesAsync();
            return Ok(new { message = "Terapia aprovada com sucesso!" });
        }

        [Authorize]
        [HttpPost("Therapies/Reject/{id}")]
        public async Task<IActionResult> RejectTherapy(int id, [FromForm] string Reason)
        {
            var therapy = await _context.HealthTherapies.FindAsync(id);
            if (therapy == null) return NotFound();

            therapy.Status = "Rejeitado";
           // therapy.ApprovedBy = User.Identity?.Name ?? "Sistema";
           // therapy.ApprovedAt = DateTime.Now;
           // therapy.RejectionReason = Reason;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Terapia rejeitada com sucesso!" });
        }

        [Authorize]
        [HttpDelete("Therapies/Delete/{id}")]
        public async Task<IActionResult> DeleteTherapy(int id)
        {
            var therapy = await _context.HealthTherapies.FindAsync(id);
            if (therapy == null) return NotFound();

            _context.HealthTherapies.Remove(therapy);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Terapia excluída com sucesso!" });
        }

        // ============================ 
        // TREATMENTS 
        // ============================ 

        [Authorize]
        [HttpPost("Treatments")]
        public async Task<IActionResult> CreateTreatment(
            [FromForm] string Title,
            [FromForm] string Description,
            [FromForm] DateTime StartDate,
            [FromForm] DateTime? EndDate,
            [FromForm] string PatientEmail,
            [FromForm] string ResponsibleDoctorEmail,
            [FromForm] string? Location,
            [FromForm] string? Observations,
            IFormFile? File)
        {
            var userEmail = User.Identity?.Name;
            if (string.IsNullOrEmpty(userEmail)) return Unauthorized();

            var roleClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            var typeOfUserClaim = User.Claims.FirstOrDefault(c => c.Type.Contains("TypeOfUser"))?.Value;
            var isDoctor = roleClaim == "Doctor" || typeOfUserClaim == "3";

            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Email == userEmail);

            // Upload 
            string? fileName = null;
            if (File != null && File.Length > 0)
            {
                var extension = Path.GetExtension(File.FileName).ToLower();
                if (!new[] { ".pdf", ".jpg", ".jpeg", ".png" }.Contains(extension))
                    return BadRequest("Arquivo inválido.");
                if (File.Length > 5 * 1024 * 1024)
                    return BadRequest("Tamanho máximo 5MB.");

                var uploadsPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Uploads");
                Directory.CreateDirectory(uploadsPath);

                fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadsPath, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await File.CopyToAsync(stream);
            }

            var treatment = new HealthTreatment
            {
                Title = Title,
                Description = Description,
                File = fileName,
                StartDate = StartDate,
                EndDate = EndDate,
                PatientEmail = PatientEmail,
                UserEmail = userEmail,
                //ResponsibleDoctorEmail = ResponsibleDoctorEmail,
                Location = Location,
                Observations = Observations,
                DateCreated = DateTime.Now,
                Status = "Pendente"
            };

            if (isDoctor && doctor != null && doctor.Status == "Aprovado" && !string.IsNullOrEmpty(doctor.CRM))
            {
                treatment.Status = "Ativo";
               // treatment.Doctor = doctor.Name;
               // treatment.ApprovedBy = doctor.Name;
               // treatment.ApprovedAt = DateTime.Now;
            }

            _context.HealthTreatments.Add(treatment);
            await _context.SaveChangesAsync();
            return Ok(treatment);
        }

        [Authorize]
        [HttpGet("Treatments/ById/{id:int}")]
        public async Task<IActionResult> GetTreatmentById(int id)
        {
            var treatment = await _context.HealthTreatments.FindAsync(id);
            if (treatment == null) return NotFound();
            return Ok(treatment);
        }

        [Authorize]
        [HttpGet("Treatments/ByEmail/{email}")]
        public async Task<IActionResult> GetTreatmentsByEmail(string email)
        {
            var userEmail = User.Identity?.Name;
            var roleClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            var typeOfUserClaim = User.Claims.FirstOrDefault(c => c.Type.Contains("TypeOfUser"))?.Value;
            var isDoctor = roleClaim == "Doctor" || typeOfUserClaim == "3";

            if (string.IsNullOrEmpty(userEmail))
                return Unauthorized();

            // Se for médico → pode ver todos os tratamentos do paciente 
            if (isDoctor)
            {
                var all = await _context.HealthTreatments
                    .Where(t => t.PatientEmail == email || t.UserEmail == email)
                    .ToListAsync();
                return Ok(all);
            }

            // Se for paciente → só vê os próprios e somente aprovados/ativos 
            var list = await _context.HealthTreatments
                .Where(t =>
                    (t.PatientEmail == userEmail || t.UserEmail == userEmail) &&
                    (t.Status == "Ativo" || t.Status == "Finalizado") // regra de paciente 
                )
                .ToListAsync();

            return Ok(list);
        }

        [Authorize]
        [HttpPut("Treatments/Update/{id}")]
        public async Task<IActionResult> UpdateTreatment(int id,
            [FromForm] string Title,
            [FromForm] string Description,
            [FromForm] string Doctor,
            [FromForm] string UserEmail,
            [FromForm] DateTime StartDate,
            [FromForm] DateTime? EndDate,
            [FromForm] string? Observations,
            IFormFile? File)
        {
            var treatment = await _context.HealthTreatments.FindAsync(id);
            if (treatment == null) return NotFound();

            treatment.Title = Title;
            treatment.Description = Description;
           // treatment.Doctor = Doctor;
            treatment.UserEmail = UserEmail;
            treatment.StartDate = StartDate;
            treatment.EndDate = EndDate;
            treatment.Observations = Observations;

            if (File != null && File.Length > 0)
            {
                var extension = Path.GetExtension(File.FileName).ToLower();
                if (!new[] { ".pdf", ".jpg", ".jpeg", ".png" }.Contains(extension))
                    return BadRequest("Arquivo inválido.");
                if (File.Length > 5 * 1024 * 1024)
                    return BadRequest("Tamanho máximo 5MB.");

                var uploadsPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Uploads");
                Directory.CreateDirectory(uploadsPath);

                var fileName = $"{Guid.NewGuid()}{extension}";
                var filePath = Path.Combine(uploadsPath, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await File.CopyToAsync(stream);

                treatment.File = fileName;
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Tratamento atualizado com sucesso!" });
        }

        [Authorize]
        [HttpGet("Treatments/Pending")]
        public async Task<IActionResult> GetPendingTreatments()
        {
            var list = await _context.HealthTreatments
                .Where(t => t.Status == "Pendente")
                .ToListAsync();

            return Ok(list);
        }

        [Authorize]
        [HttpPost("Treatments/Approve/{id}")]
        public async Task<IActionResult> ApproveTreatment(int id)
        {
            var treatment = await _context.HealthTreatments.FindAsync(id);
            if (treatment == null) return NotFound();

            treatment.Status = "Ativo";
           // treatment.ApprovedBy = User.Identity?.Name ?? "Sistema";
         //   treatment.ApprovedAt = DateTime.Now;
         //   treatment.RejectionReason = null;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Tratamento aprovado com sucesso!" });
        }

        [Authorize]
        [HttpPost("Treatments/Reject/{id}")]
        public async Task<IActionResult> RejectTreatment(int id, [FromForm] string Reason)
        {
            var treatment = await _context.HealthTreatments.FindAsync(id);
            if (treatment == null) return NotFound();

            treatment.Status = "Rejeitado";
         //   treatment.ApprovedBy = User.Identity?.Name ?? "Sistema";
         //   treatment.ApprovedAt = DateTime.Now;
         //   treatment.RejectionReason = Reason;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Tratamento rejeitado com sucesso!" });
        }

        [Authorize]
        [HttpDelete("Treatments/Delete/{id}")]
        public async Task<IActionResult> DeleteHealthTreatment(int id)
        {
            var treatment = await _context.HealthTreatments.FindAsync(id);
            if (treatment == null) return NotFound();

            _context.HealthTreatments.Remove(treatment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tratamento excluído com sucesso!" });
        }

        // MEDICAMENTOS
        // ----------------- CREATE -----------------
        [HttpPost("CreateMedicine")]
        public IActionResult CreateMedicine([FromBody] Medicines medicine)
        {
            try
            {
                erros.Clear();
                if (medicine == null)
                    return BadRequest("Medicamento inválido.");

                _context.Medicines.Add(medicine);
                _context.SaveChanges();

                return Ok(medicine);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ ALL -----------------
        [HttpGet("GetMedicinesByUser/{Email}")]
        public IActionResult GetMedicinesByUser(string Email)
        {
            try
            {
                erros.Clear();
                var medicnes = _context.Medicines.Where(e => e.PatientEmail == Email).ToList();
                return Ok(medicnes);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ BY ID -----------------
        [HttpGet("GetMedicine/{id}")]
        public IActionResult GetMedicine(int id)
        {
            try
            {
                erros.Clear();
                var medicine = _context.Medicines.Find(id);
                if (medicine == null)
                    return NotFound("Medicamneto não encontrado.");

                return Ok(medicine);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- UPDATE -----------------
        [HttpPut("UpdateMedicine/{id}")]
        public IActionResult UpdateMedicine(int id, [FromBody] Medicines medicine)
        {
            try
            {
                erros.Clear();
                var existinMedicine = _context.Medicines.Find(id);
                if (existinMedicine == null)
                    return NotFound("Exame não encontrado.");

                // Atualiza os campos
                existinMedicine.PatientName = medicine.PatientName;
                existinMedicine.PatientEmail = medicine.PatientEmail;
                existinMedicine.MedicineName = medicine.MedicineName;
                existinMedicine.ResponsibleDoctor = medicine.ResponsibleDoctor;
                existinMedicine.Description = medicine.Description;
                existinMedicine.Dosage = medicine.Dosage;
                existinMedicine.PatientWeight = medicine.PatientWeight;
                existinMedicine.RecommendedDose = medicine.RecommendedDose;

                _context.Medicines.Update(existinMedicine);
                _context.SaveChanges();

                return Ok(existinMedicine);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- DELETE -----------------
        [HttpDelete("DeleteMedicine/{id}")]
        public IActionResult DeleteMedicine(int id)
        {
            try
            {
                erros.Clear();
                var medicine = _context.Medicines.Find(id);
                if (medicine == null)
                    return NotFound("Medicamneto não encontrado.");

                _context.Medicines.Remove(medicine);
                _context.SaveChanges();

                return Ok($"Medicamento {id} removido com sucesso.");
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // Anotações
        // ----------------- CREATE -----------------
        [HttpPost("CreateNote")]
        public IActionResult CreateNote([FromBody] Notes note)
        {
            try
            {
                erros.Clear();
                if (note == null)
                    return BadRequest("Anotação inválido.");

                _context.Notes.Add(note);
                _context.SaveChanges();

                return Ok(note);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ ALL -----------------
        [HttpGet("GetNotesByUser/{Email}")]
        public IActionResult GetNotesByUser(string Email)
        {
            try
            {
                erros.Clear();
                var notes = _context.Notes.Where(e => e.UserCreation == Email).ToList();
                return Ok(notes);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- READ BY ID -----------------
        [HttpGet("GetNote/{id}")]
        public IActionResult GetNote(int id)
        {
            try
            {
                erros.Clear();
                var note = _context.Notes.Find(id);
                if (note == null)
                    return NotFound("Anotação não encontrado.");

                return Ok(note);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- UPDATE -----------------
        [HttpPut("UpdateNote/{id}")]
        public IActionResult UpdateNote(int id, [FromBody] Notes note)
        {
            try
            {
                erros.Clear();
                var existingNote = _context.Notes.Find(id);
                if (existingNote == null)
                    return NotFound("Anotação não encontrado.");

                // Atualiza os campos
                existingNote.Title = note.Title;
                existingNote.Description = note.Description;
                

                _context.Notes.Update(existingNote);
                _context.SaveChanges();

                return Ok(existingNote);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ----------------- DELETE -----------------
        [HttpDelete("DeleteNote/{id}")]
        public IActionResult DeleteNote(int id)
        {
            try
            {
                erros.Clear();
                var note = _context.Notes.Find(id);
                if (note == null)
                    return NotFound("Anotação não encontrado.");

                _context.Notes.Remove(note);
                _context.SaveChanges();

                return Ok($"Anotação {id} removido com sucesso.");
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
