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


namespace BeEspectro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class beEspectro : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private List<Erro> erros = new List<Erro>();

        private readonly string jwtSecret = "PiG70VZJulwX5reBI95IL8lr3rIbvlX02i0y";
        public beEspectro(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        [HttpPost("CreateUser")]
        public IActionResult CreateUser([FromBody] User user)
        {
            try
            {
                erros.Clear();

                if (user == null)
                    return BadRequest("Usuário inválido.");

                // lógica de ID sequencial
                // int newId = 1;
                //if (_context.Users.Any())
                //    newId = _context.Users.Max(u => u.UserId) + 1;

                //  user.UserId = newId;
                // Verifica se já existe email cadastrado
                if (_context.Users.Any(u => u.Email == user.Email))
                    return Conflict("Email já cadastrado.");

                _context.Users.Add(user);
                _context.SaveChanges();

                return Ok(user);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpPut("UpdateUser/{Email}")]
        public IActionResult UpdateUser(string Email, [FromBody] User user)
        {
            try
            {
                erros.Clear();

                if (user == null)
                    return BadRequest("Usuário inválido.");

                // Busca o usuário existente pelo email
                var existingUser = _context.Users.FirstOrDefault(u => u.Email == Email);
                if (existingUser == null)
                    return NotFound("Usuário não encontrado.");

                // Atualiza todos os campos manualmente, exceto UserId
                existingUser.Name = user.Name;
                existingUser.LastName = user.LastName;
                existingUser.DateOfBirth = user.DateOfBirth;
                existingUser.CPF = user.CPF;
                existingUser.PhoneNumber = user.PhoneNumber;
                existingUser.Phone = user.Phone;
                existingUser.LegalGuardian = user.LegalGuardian;
               // existingUser.LoginUser = user.LoginUser;
               // existingUser.Password = user.Password;
              //  existingUser.TypeOfUser = user.TypeOfUser;
               // existingUser.AuthorizesDataSharing = user.AuthorizesDataSharing;
               // existingUser.Specialty = user.Specialty;
                // existingUser.AuthotizationDate = user.AuthotizationDate;
                //existingUser.DateCreation = user.DateCreation;
                existingUser.Email = user.Email;
                existingUser.Photo = user.Photo;

                _context.SaveChanges();

                return Ok(existingUser);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }


        [HttpGet("GetUser/{email}")]
        public IActionResult GetUser(string email)
        {
            try
            {
                erros.Clear();

                var user = _context.Users.FirstOrDefault(u => u.Email == email);

                if (user == null)
                    return NotFound($"Usuário com o email {email} não encontrado.");

                return Ok(user);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] UserLoginRequest login)
        {
            try
            {
                erros.Clear();

                if (login == null || string.IsNullOrEmpty(login.LoginUser) || string.IsNullOrEmpty(login.Password))
                    return BadRequest("E-mail e senha são obrigatórios.");

                var user = _context.Users.FirstOrDefault(u => u.LoginUser == login.LoginUser);

                if (user == null)
                    return Unauthorized("Usuário ou senha inválidos.");

                // Atenção: aqui comparando senha simples (texto plano)
                if (user.Password != login.Password)
                    return Unauthorized("Usuário ou senha inválidos.");

                // Gerar token JWT
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(jwtSecret);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                    new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Name, $"{user.Name} {user.LastName}"),
                    new Claim("TypeOfUser", user.TypeOfUser.ToString())
                    }),
                    Expires = System.DateTime.UtcNow.AddHours(2), // token válido por 2h
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = tokenHandler.WriteToken(token);

                return Ok(new
                {
                    success = true,
                    token = tokenString,
                    user = new
                    {
                        user.UserId,
                        user.Name,
                        user.LastName,
                        user.Email,
                        user.TypeOfUser
                    }
                });
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpPost("LoginWithGoogle")]
        public async Task<IActionResult> LoginWithGoogle([FromBody] GoogleLoginRequest request)
        {
            try
            {
                // Valida o token JWT recebido do Google
                var payload = await GoogleJsonWebSignature.ValidateAsync(request.Token);

                // Aqui você pode verificar se o usuário já existe no banco
                var user = _context.Users.FirstOrDefault(u => u.Email == payload.Email);
                if (user == null)
                {
                    user = new User
                    {
                        Name = payload.Name,
                        Email = payload.Email,
                        // pode gerar uma senha aleatória ou deixar null
                    };
                    _context.Users.Add(user);
                    await _context.SaveChangesAsync();
                }

                return Ok(new { success = true, name = user.Name, email = user.Email });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        public class GoogleLoginRequest
        {
            public string Token { get; set; }
        }

        [HttpPost("ForgotPassword")]
        public IActionResult ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            if (string.IsNullOrEmpty(request.Email))
                return BadRequest("E-mail é obrigatório.");

            var user = _context.Users.FirstOrDefault(u => u.Email == request.Email);
            if (user == null)
                return NotFound("Usuário não encontrado.");

            // Gerar código
            var code = new Random().Next(100000, 999999).ToString();

            // Salvar em cache por 10 minutos
            _cache.Set($"reset_{request.Email}", code, TimeSpan.FromMinutes(10));

            // Enviar por e-mail
            SendEmail(user.Email, "Código de recuperação", $"Seu código é: {code}");

            return Ok(new { success = true, message = "Código de recuperação enviado por e-mail." });
        }

        [HttpPost("VerifyCode")]
        public IActionResult VerifyCode([FromBody] VerifyCodeRequest request)
        {
            if (!_cache.TryGetValue($"reset_{request.Email}", out string cachedCode))
                return BadRequest("Código expirado ou não encontrado.");

            if (cachedCode != request.Code)
                return BadRequest("Código inválido.");

            var user = _context.Users.FirstOrDefault(u => u.Email == request.Email);
            if (user == null)
                return NotFound("Usuário não encontrado.");

            // Atualiza a senha
            user.Password = request.NewPassword; // ⚠️ ideal aplicar hash depois
            _context.SaveChanges();

            // Remove o código do cache após uso
            _cache.Remove($"reset_{request.Email}");

            return Ok(new { success = true, message = "Senha redefinida com sucesso." });
        }
        private void SendEmail(string toEmail, string subject, string body)
        {
            using (var client = new System.Net.Mail.SmtpClient("smtp.gmail.com", 587))
            {
                client.EnableSsl = true;
                client.Credentials = new System.Net.NetworkCredential("appespectro@gmail.com", "womt hdaz gezj bypx");

                var mailMessage = new System.Net.Mail.MailMessage();
                mailMessage.From = new System.Net.Mail.MailAddress("appespectro@gmail.com", "Espectro App");
                mailMessage.To.Add(toEmail);
                mailMessage.Subject = subject;
                mailMessage.Body = body;

                client.Send(mailMessage);
            }
        }
        public class ForgotPasswordRequest
        {
            public string Email { get; set; }
        }

        public class VerifyCodeRequest
        {
            public string Email { get; set; }
            public string Code { get; set; }
            public string NewPassword { get; set; }
        }

        [HttpPost("CreateMyCircle/{UserEmail}")]
        public IActionResult CreateMyCircle(string UserEmail, [FromBody] MyCircle myCircle)
        {
            try
            {
                erros.Clear();

                if (myCircle == null)
                    return BadRequest("Dados do usuário inválidos.");

                // Define o dono do círculo
                myCircle.UserEmail = UserEmail;
                myCircle.DateCreation = DateTime.Now;

                // Verifica se já existe esse email no círculo do mesmo usuário
                bool exists = _context.MyCircle.Any(m => m.UserEmail == UserEmail && m.Email == myCircle.Email);
                if (exists)
                    return Conflict("Usuário já está no seu círculo.");

                // Adiciona e salva
                _context.MyCircle.Add(myCircle);
                _context.SaveChanges();

                return Ok(myCircle);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetMyCircle/{UserEmail}")]
        public IActionResult GetMyCircle(string UserEmail)
        {
            try
            {
                erros.Clear();

                if (string.IsNullOrEmpty(UserEmail))
                    return BadRequest("Usuário inválido.");

                // Busca todos os usuários do círculo do UserEmail
                var circleUsers = _context.MyCircle
                    .Where(m => m.UserEmail == UserEmail)
                    .ToList();

                if (circleUsers.Count == 0)
                    return NotFound("Nenhum usuário encontrado no seu círculo.");

                return Ok(circleUsers);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("SearchUsers")]
        public IActionResult SearchUsers([FromQuery] string searchTerm)
        {
            try
            {
                erros.Clear();

                if (string.IsNullOrWhiteSpace(searchTerm))
                    return BadRequest("O termo de pesquisa não pode estar vazio.");

                // Busca usuários cujo Nome ou Email contenham o termo
                var term = searchTerm.ToLower();
                var users = _context.Users
                    .Where(u => u.Name.ToLower().Contains(term) || u.Email.ToLower().Contains(term))
                    .ToList();

                if (users.Count == 0)
                    return NotFound("Nenhum usuário encontrado com esse termo.");

                return Ok(users);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException?.Message ?? ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpDelete("DeleteUser/{email}")]
        public IActionResult DeleteUser(string email)
        {
            try
            {
                erros.Clear();

                if (string.IsNullOrWhiteSpace(email))
                    return BadRequest("Email inválido.");

                // Busca o usuário pelo email
                var user = _context.Users.FirstOrDefault(u => u.Email == email);
                if (user == null)
                    return NotFound("Usuário não encontrado.");

                // Remove o usuário
                _context.Users.Remove(user);
                _context.SaveChanges();

                return Ok(new { message = "Usuário deletado com sucesso." });
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpPost("CreateSearch")]
        public IActionResult CreateSearch([FromBody] Searchs search)
        {
            try
            {
                erros.Clear();

                if (search == null)
                    return BadRequest("Pesquisa inválida.");

                if (_context.Searchs.Any(u => u.Id == search.Id))
                    return Conflict("Id já cadastrado.");

                _context.Searchs.Add(search);
                _context.SaveChanges();

                return Ok(search);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetSearch/{Id}")]
        public IActionResult GetSearch(int Id)
        {
            try
            {
                erros.Clear();

                var search = _context.Searchs.FirstOrDefault(s => s.Id == Id);

                if (search == null)
                    return NotFound($"Pesquisa com o Id {search} não encontrado.");

                return Ok(search);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetApprovedSearches")]
        public IActionResult GetApprovedSearches()
        {
            try
            {
                var approvedSearches = _context.Searchs
                    .Where(s => s.Status == "APROVADO")
                    .ToList();

                if (approvedSearches == null || !approvedSearches.Any())
                    return NotFound("Nenhuma pesquisa aprovada encontrada.");

                return Ok(approvedSearches);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpPut("UpdateSearch/{Id}")]
        public IActionResult UpdateSearch(int Id, [FromBody] Searchs search)
        {
            try
            {
                erros.Clear();

                if (search == null)
                    return BadRequest("Pesquisa inválida.");

                var existingSearch = _context.Searchs.FirstOrDefault(s => s.Id == Id);
                if (existingSearch == null)
                    return NotFound("Pesquisa não encontrado.");

                existingSearch.Title = search.Title;
                existingSearch.Description = search.Description;
                existingSearch.File = search.File;
                existingSearch.Status = search.Status;

                _context.SaveChanges();

                return Ok(existingSearch);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }
    }
}
