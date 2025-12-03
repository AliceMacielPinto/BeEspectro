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
using System.Text.RegularExpressions;


namespace BeEspectro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class beEspectro : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        private List<Erro> erros = new List<Erro>();

        // construtor:
        private readonly IEmailService _email;

        private readonly string jwtSecret = "PiG70VZJulwX5reBI95IL8lr3rIbvlX02i0y";
        public beEspectro(AppDbContext context, IMemoryCache cache, IEmailService email)
        {
            _context = context;
            _cache = cache;
            _email = email;
        }

        [HttpPost("CreateUser")]
        public IActionResult CreateUser([FromBody] User user)
        {
            try
            {
                erros.Clear();
                if (user == null)
                    return BadRequest("Usuário inválido.");

                if (_context.Users.Any(u => u.Email == user.Email))
                    return Conflict("Email já cadastrado.");

                // Verificação da senha
                if (string.IsNullOrWhiteSpace(user.Password) || !ValidarSenha(user.Password))
                    return BadRequest("A senha deve conter no mínimo 8 caracteres, incluindo letra maiúscula, letra minúscula, número e caractere especial.");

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
        private bool ValidarSenha(string senha)
        {
            // Pelo menos 8 caracteres, 1 maiúscula, 1 minúscula, 1 número, 1 caractere especial
            var regex = new Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$");
            return regex.IsMatch(senha);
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
                existingUser.Color = user.Color;
                existingUser.ModulesEnabled = user.ModulesEnabled;
               // existingUser.LoginUser = user.LoginUser;
               // existingUser.Password = user.Password;
               existingUser.TypeOfUser = user.TypeOfUser;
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

                if (user.Password != login.Password)
                    return Unauthorized("Usuário ou senha inválidos.");

                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(jwtSecret);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                        new Claim(ClaimTypes.Email, user.Email),
                        new Claim(ClaimTypes.Name, $"{user.Name} {user.LastName}"),
                        new Claim("TypeOfUser", user.TypeOfUser.ToString()),
                        new Claim("Color", user.Color.ToString())

                    }),
                    Expires = System.DateTime.UtcNow.AddHours(2),
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = tokenHandler.WriteToken(token);

                return Ok(new
                {
                    success = true,
                    requires2FA = true,
                    token = tokenString,
                    user = new
                    {
                        user.UserId,
                        user.Name,
                        user.LastName,
                        user.Email,
                        user.TypeOfUser,
                        user.Color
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
                var payload = await GoogleJsonWebSignature.ValidateAsync(request.Token);

                var user = _context.Users.FirstOrDefault(u => u.Email == payload.Email);
                if (user == null)
                {
                    user = new User
                    {
                        Name = payload.Name,
                        Email = payload.Email,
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
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            if (string.IsNullOrEmpty(request.Email))
                return BadRequest("E-mail é obrigatório.");

            var user = _context.Users.FirstOrDefault(u => u.Email == request.Email);
            if (user == null)
                return NotFound("Usuário não encontrado.");

            var code = new Random().Next(100000, 999999).ToString();
            _cache.Set($"reset_{request.Email}", code, TimeSpan.FromMinutes(10));

            // Usando o EmailService existente
            await _email.SendAsync(user.Email, "Código de recuperação", $"Seu código é: {code}");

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

            user.Password = request.NewPassword;
            _context.SaveChanges();

            _cache.Remove($"reset_{request.Email}");

            return Ok(new { success = true, message = "Senha redefinida com sucesso." });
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

                myCircle.UserEmail = UserEmail;
                myCircle.DateCreation = DateTime.Now;

                bool exists = _context.MyCircle.Any(m => m.UserEmail == UserEmail && m.Email == myCircle.Email);
                if (exists)
                    return Conflict("Usuário já está no seu círculo.");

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

        [HttpPost("Login2FA")]
        public async Task<IActionResult> Login2FA([FromBody] Login2FARequest req)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == req.Email);
            if (user == null)
                return Unauthorized(new { success = false, message = "Credenciais inválidas." });

            var code = new Random().Next(0, 999999).ToString("D6");
            _cache.Set($"2fa:{req.Email}", code, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
            });

            var html = $"<p>Seu código de verificação é:</p><h2>{code}</h2>";
            await _email.SendAsync(req.Email, "Código de verificação (2FA)", html);

            return Ok(new { success = true, requires2FA = true });
        }

        [HttpPost("SendTwoFactorCode")]
        public async Task<IActionResult> SendTwoFactorCode([FromBody] SendTwoFactorCodeRequest req)
        {
            var code = new Random().Next(0, 999999).ToString("D6");
            _cache.Set($"2fa:{req.Email}", code, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
            });

            var html = $"<p>Seu código de verificação é:</p><h2>{code}</h2>";
            await _email.SendAsync(req.Email, "Código de verificação (2FA)", html);

            return Ok(new { success = true });
        }

        [HttpPost("VerifyTwoFactorCode")]
        public IActionResult VerifyTwoFactorCode([FromBody] VerifyTwoFactorCodeRequest req)
        {
            if (!_cache.TryGetValue<string>($"2fa:{req.Email}", out var code))
                return Unauthorized(new { success = false, message = "Código expirado." });

            if (code != req.Code)
                return Unauthorized(new { success = false, message = "Código inválido." });

            _cache.Remove($"2fa:{req.Email}");

            var user = _context.Users.FirstOrDefault(u => u.Email == req.Email);
            if (user == null)
                return Unauthorized(new { success = false, message = "Usuário não encontrado." });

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
                Expires = DateTime.UtcNow.AddHours(2),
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

        [HttpGet("GetWaitingAprovationSearches")]
        public IActionResult GetWaitingAprovationSearches()
        {
            try
            {
                var approvedSearches = _context.Searchs
                    .Where(s => s.Status == "AGUARDANDO APROVAÇÃO")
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

        [HttpGet("GetAllSearches")]
        public IActionResult GetAllSearches()
        {
            try
            {
                var approvedSearches = _context.Searchs.ToList();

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

        [HttpGet("GetAllSearchesByUser/{Email}")]
        public IActionResult GetAllSearchesByUser(string Email)
        {
            try
            {
                var approvedSearches = _context.Searchs.Where(s => s.UserCreation == Email)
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
                existingSearch.SubTitle = search.SubTitle;
                existingSearch.Author = search.Author;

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

        [HttpPost("SendStatusChangeNotification")]
        public async Task<IActionResult> SendStatusChangeNotification([FromBody] StatusChangeNotificationRequest request)
        {
            if (string.IsNullOrEmpty(request.Email))
                return BadRequest("E-mail é obrigatório.");

            if (string.IsNullOrEmpty(request.SearchTitle) || string.IsNullOrEmpty(request.NewStatus))
                return BadRequest("Título da pesquisa e novo status são obrigatórios.");

            // Verifica se usuário existe (opcional)
            var user = _context.Users.FirstOrDefault(u => u.Email == request.Email);
            if (user == null)
                return NotFound("Usuário não encontrado.");

            // Monta o corpo do e-mail
            var body = $"Olá!\n\nO status da sua pesquisa \"{request.SearchTitle}\" foi alterado para: {request.NewStatus}.\n\nAtenciosamente,\nEquipe Espectro";

            // Usando seu método existente para enviar e-mail
            await _email.SendAsync(request.Email, "Alteração no status da sua pesquisa", body);

            return Ok(new { success = true, message = "Notificação enviada com sucesso." });
        }

        // EVENTS
        [HttpPost("CreateEvent")]
        public IActionResult CreateEvent([FromBody] Events events)
        {
            try
            {
                erros.Clear();

                if (events == null)
                    return BadRequest("Evento inválido.");

                if (_context.Events.Any(e => e.Id == events.Id))
                    return Conflict("Id já cadastrado.");

                _context.Events.Add(events);
                _context.SaveChanges();

                return Ok(events);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpPut("UpdateEvent/{Id}")]
        public IActionResult UpdateEvent(int Id, [FromBody] Events events)
        {
            try
            {
                erros.Clear();

                if (events == null)
                    return BadRequest("Evento inválido.");

                var existingEvent = _context.Events.FirstOrDefault(e => e.Id == Id);
                if (existingEvent == null)
                    return NotFound("Evento não encontrado.");

                existingEvent.Title = events.Title;
                existingEvent.Description = events.Description;
                existingEvent.Organizer = events.Organizer;
                existingEvent.StartDate = events.StartDate;
                existingEvent.EndDate = events.EndDate;
                existingEvent.Localization = events.Localization;
                existingEvent.ExtraInfos = events.ExtraInfos;
                existingEvent.File = events.File;
                existingEvent.TypeOfFile = events.TypeOfFile;

                _context.SaveChanges();

                return Ok(existingEvent);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetEvent/{Id}")]
        public IActionResult GetEvent(int Id)
        {
            try
            {
                erros.Clear();

                var events = _context.Events.FirstOrDefault(e => e.Id == Id);

                if (events == null)
                    return NotFound($"Evento com o Id {events} não encontrado.");

                return Ok(events);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetAllEvents")]
        public IActionResult GetAllEvents()
        {
            try
            {
                var now = DateTime.UtcNow;

                // Cultura neutra (invariant) para ParseExact
                var allEvents = _context.Events
                    .AsEnumerable() // forçar execução em memória para poder usar ParseExact
                    .Where(e =>
                    {
                        DateTime endDate;
                        // Tenta converter endDate usando formato dd/MM/yyyy
                        return DateTime.TryParseExact(e.EndDate, "dd/MM/yyyy",
                                                       System.Globalization.CultureInfo.InvariantCulture,
                                                       System.Globalization.DateTimeStyles.None,
                                                       out endDate)
                               && endDate > now;
                    })
                    .OrderBy(e =>
                    {
                        DateTime startDate;
                        return DateTime.TryParseExact(e.StartDate, "dd/MM/yyyy",
                                                      System.Globalization.CultureInfo.InvariantCulture,
                                                      System.Globalization.DateTimeStyles.None,
                                                      out startDate) ? startDate : DateTime.MaxValue;
                    })
                    .ToList();

                if (allEvents == null || !allEvents.Any())
                    return NotFound("Nenhum evento encontrado.");

                return Ok(allEvents);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }


        [HttpGet("GetAllEventsByUser/{Email}")]
        public IActionResult GetAllEventsByUser(string Email)
        {
            try
            {
                var allEvents = _context.Events.Where(e => e.UserCreation == Email)
                    .ToList();

                if (allEvents == null || !allEvents.Any())
                    return NotFound("Nenhum evento encontrado.");

                return Ok(allEvents);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // INFORMATIVOS
        [HttpPost("CreateInformative")]
        public IActionResult CreateInformative([FromBody] Informative informative)
        {
            try
            {
                erros.Clear();

                if (informative == null)
                    return BadRequest("Informativo inválido.");

                if (_context.Informatives.Any(i => i.Id == informative.Id))
                    return Conflict("Id já cadastrado.");

                _context.Informatives.Add(informative);
                _context.SaveChanges();

                return Ok(informative);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpPut("UpdateInformative/{Id}")]
        public IActionResult UpdateInformative(int Id, [FromBody] Informative informative)
        {
            try
            {
                erros.Clear();

                if (informative == null)
                    return BadRequest("Informativo inválido.");

                var existingInfo = _context.Informatives.FirstOrDefault(i => i.Id == Id);
                if (existingInfo == null)
                    return NotFound("Informativo não encontrado.");

                existingInfo.Title = informative.Title;
                existingInfo.SubTitle = informative.SubTitle;
                existingInfo.Description = informative.Description;
                existingInfo.Author = informative.Author;
                existingInfo.File = informative.File;
                existingInfo.Status = informative.Status;
                existingInfo.TypeOfFile = informative.TypeOfFile;
                existingInfo.Link = informative.Link;

                _context.SaveChanges();

                return Ok(existingInfo);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetInformative/{Id}")]
        public IActionResult GetInformative(int Id)
        {
            try
            {
                erros.Clear();

                var informative = _context.Informatives.FirstOrDefault(i => i.Id == Id);

                if (informative == null)
                    return NotFound($"Informativo com o Id {informative} não encontrado.");

                return Ok(informative);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetApprovedInformative")]
        public IActionResult GetApprovedInformative()
        {
            try
            {
                var approvedInformatives = _context.Informatives
                    .Where(s => s.Status == "APROVADO")
                    .ToList();

                if (approvedInformatives == null || !approvedInformatives.Any())
                    return NotFound("Nenhum informativo aprovado encontrado.");

                return Ok(approvedInformatives);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetWaitingAprovationInformatives")]
        public IActionResult GetWaitingAprovationInformatives()
        {
            try
            {
                var approvedInformatives = _context.Informatives
                    .Where(s => s.Status == "AGUARDANDO APROVAÇÃO")
                    .ToList();

                if (approvedInformatives == null || !approvedInformatives.Any())
                    return NotFound("Nenhum informativo aguardando aprovação.");

                return Ok(approvedInformatives);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetAllInformatives")]
        public IActionResult GetAllInformatives()
        {
            try
            {
                var approvedInformatives = _context.Informatives.ToList();

                if (approvedInformatives == null || !approvedInformatives.Any())
                    return NotFound("Nenhum informativo encontrado.");

                return Ok(approvedInformatives);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetAllInformativesByUser/{Email}")]
        public IActionResult GetAllInformativesByUser(string Email)
        {
            try
            {
                var approvedInformatives = _context.Informatives.Where(s => s.UserCreation == Email)
                    .ToList();

                if (approvedInformatives == null || !approvedInformatives.Any())
                    return NotFound("Nenhum informativo encontrado para este usuário.");

                return Ok(approvedInformatives);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpPost("SendStatusChangeNotificationInformative")]
        public async Task<IActionResult> SendStatusChangeNotificationInformative([FromBody] StatusChangeNotificationRequest request)
        {
            if (string.IsNullOrEmpty(request.Email))
                return BadRequest("E-mail é obrigatório.");

            if (string.IsNullOrEmpty(request.SearchTitle) || string.IsNullOrEmpty(request.NewStatus))
                return BadRequest("Título do informativo e novo status são obrigatórios.");

            // Verifica se usuário existe (opcional)
            var user = _context.Users.FirstOrDefault(u => u.Email == request.Email);
            if (user == null)
                return NotFound("Usuário não encontrado.");

            // Monta o corpo do e-mail
            var body = $"Olá!\n\nO status do seu informativo \"{request.SearchTitle}\" foi alterado para: {request.NewStatus}.\n\nAtenciosamente,\nEquipe Espectro";

            // Usando seu método existente para enviar e-mail
            await _email.SendAsync(request.Email, "Alteração no status do seu informativo", body);

            return Ok(new { success = true, message = "Notificação enviada com sucesso." });
        }

        // NOTICIAS
        [HttpPost("CreateNotice")]
        public IActionResult CreateNotice([FromBody] Noticia noticia)
        {
            try
            {
                erros.Clear();

                if (noticia == null)
                    return BadRequest("Notícia inválida.");

                if (_context.Noticias.Any(n => n.Id == noticia.Id))
                    return Conflict("Id já cadastrado.");

                noticia.Status = "Pendente";

                _context.Noticias.Add(noticia);
                _context.SaveChanges();

                return Ok(noticia);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpPut("UpdateNotice/{Id}")]
        public IActionResult UpdateNotice(int Id, [FromBody] Noticia noticia)
        {
            try
            {
                erros.Clear();

                if (noticia == null)
                    return BadRequest("Notícia inválida.");

                var existingNotice = _context.Noticias.FirstOrDefault(n => n.Id == Id);
                if (existingNotice == null)
                    return NotFound("Notícia não encontrada.");

                // Atualiza os campos da notícia existente
                existingNotice.Titulo = noticia.Titulo;
                existingNotice.Descricao = noticia.Descricao;
                existingNotice.Link = noticia.Link;
                existingNotice.ImagemUrl = noticia.ImagemUrl;
                existingNotice.Status = noticia.Status;
                existingNotice.Moderador = noticia.Moderador;
                existingNotice.DataModeracao = noticia.DataModeracao;
                existingNotice.MotivoRejeicao = noticia.MotivoRejeicao;

                _context.SaveChanges();

                return Ok(existingNotice);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetNotice/{Id}")]
        public IActionResult GetNotice(int Id)
        {
            try
            {
                erros.Clear();

                var noticia = _context.Noticias.FirstOrDefault(i => i.Id == Id);

                if (noticia == null)
                    return NotFound($"Notícia com o Id {noticia} não encontrada.");

                return Ok(noticia);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetAllNoticies")]
        public IActionResult GetAllNoticies()
        {
            try
            {
                var noticias = _context.Noticias.ToList();

                if (noticias == null || !noticias.Any())
                    return NotFound("Nenhuma notícia encontrada.");

                return Ok(noticias);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetApprovedNoticies")]
        public IActionResult GetApprovedNoticies()
        {
            try
            {
                var approvedNoticies = _context.Noticias
                    .Where(s => s.Status == "Aprovada")
                    .ToList();

                if (approvedNoticies == null || !approvedNoticies.Any())
                    return NotFound("Nenhuma noticia aprovada encontrada.");

                return Ok(approvedNoticies);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }
        [HttpGet("GetPendentNotices")]
        public IActionResult GetPendentNotices()
        {
            try
            {
                var approvedNotices = _context.Noticias
                    .Where(s => s.Status == "Pendente")
                    .ToList();

                if (approvedNotices == null || !approvedNotices.Any())
                    return NotFound("Nenhuma noticia aguardando aprovação.");

                return Ok(approvedNotices);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpPut("ApproveNotice/{Id}")]
        public IActionResult ApproveNotice(int Id, [FromBody] string moderador)
        {
            try
            {
                erros.Clear();

                if (string.IsNullOrWhiteSpace(moderador))
                    return BadRequest("O nome do moderador é obrigatório.");

                var existingNotice = _context.Noticias.FirstOrDefault(n => n.Id == Id);
                if (existingNotice == null)
                    return NotFound("Notícia não encontrada.");

                // Atualiza os campos específicos para aprovação
                existingNotice.Status = "Aprovada";
                existingNotice.Moderador = moderador;
                existingNotice.DataModeracao = DateTime.Now;

                _context.SaveChanges();

                return Ok(existingNotice);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }
        [HttpPut("RejectNotice/{Id}")]
        public IActionResult RejectNotice(int Id, [FromBody] string motivo)
        {
            try
            {
                erros.Clear();

                if (string.IsNullOrWhiteSpace(motivo))
                    return BadRequest("O motivo da rejeição é obrigatório.");

                var existingNotice = _context.Noticias.FirstOrDefault(n => n.Id == Id);
                if (existingNotice == null)
                    return NotFound("Notícia não encontrada.");

                // Atualiza os campos específicos para rejeição
                existingNotice.Status = "Rejeitada";
                existingNotice.MotivoRejeicao = motivo;
                existingNotice.DataModeracao = DateTime.Now;

                _context.SaveChanges();

                return Ok(existingNotice);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }
        [HttpDelete("DeleteNotice/{Id}")]
        public IActionResult DeleteNotice(int Id)
        {
            try
            {
                erros.Clear();

                var existingNotice = _context.Noticias.FirstOrDefault(n => n.Id == Id);
                if (existingNotice == null)
                    return NotFound("Notícia não encontrada.");

                _context.Noticias.Remove(existingNotice);
                _context.SaveChanges();

                return Ok($"Notícia com ID {Id} foi removida com sucesso.");
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetAllNoticesByUser/{Email}")]
        public IActionResult GetAllNoticesByUser(string Email)
        {
            try
            {
                var approvedNotices = _context.Noticias.Where(s => s.Autor == Email)
                    .ToList();

                if (approvedNotices == null || !approvedNotices.Any())
                    return NotFound("Nenhuma notícia encontrada para este usuário.");

                return Ok(approvedNotices);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }
        // TRATAMENTOS
        [HttpPost("CreateTreatment")]
        public IActionResult CreateTreatment([FromBody] Treatment treatment)
        {
            try
            {
                erros.Clear();

                if (treatment == null)
                    return BadRequest("Tratamento inválida.");

                if (_context.Treatment.Any(n => n.Id == treatment.Id))
                    return Conflict("Id já cadastrado.");

                _context.Treatment.Add(treatment);
                _context.SaveChanges();

                return Ok(treatment);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpPut("UpdateTreatment/{Id}")]
        public IActionResult UpdateTreatment(int Id, [FromBody] Treatment treatment)
        {
            try
            {
                erros.Clear();

                if (treatment == null)
                    return BadRequest("Tratamento inválida.");

                var existingTreatment = _context.Treatment.FirstOrDefault(n => n.Id == Id);
                if (existingTreatment == null)
                    return NotFound("Tratamento não encontrada.");

                // Atualiza os campos da notícia existente
                existingTreatment.Title = treatment.Title;
                existingTreatment.Description = treatment.Description;
                existingTreatment.StartDate = treatment.StartDate;
                existingTreatment.EndDate = treatment.EndDate;
                existingTreatment.File = treatment.File;
                existingTreatment.TypeOfFile = treatment.TypeOfFile;
                existingTreatment.ExtraInfos = treatment.ExtraInfos;

                _context.SaveChanges();

                return Ok(treatment);
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetTreatment/{Id}")]
        public IActionResult GetTreatment(int Id)
        {
            try
            {
                erros.Clear();

                var treatment = _context.Treatment.FirstOrDefault(i => i.Id == Id);

                if (treatment == null)
                    return NotFound($"Tratamento com o Id {treatment} não encontrado.");

                return Ok(treatment);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetAllTreatments")]
        public IActionResult GetAllTreatments()
        {
            try
            {
                var treatment = _context.Treatment.ToList();

                if (treatment == null || !treatment.Any())
                    return NotFound("Nenhum tratamento encontrado.");

                return Ok(treatment);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpDelete("DeleteSearch/{Id}")]
        public IActionResult DeleteSearch(int Id)
        {
            try
            {
                erros.Clear();

                var existingSearch= _context.Searchs.FirstOrDefault(n => n.Id == Id);
                if (existingSearch == null)
                    return NotFound("Pesquisa não encontrada.");

                _context.Searchs.Remove(existingSearch);
                _context.SaveChanges();

                return Ok($"Pesquisa com ID {Id} foi removida com sucesso.");
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpDelete("DeleteEvent/{Id}")]
        public IActionResult DeleteEvent(int Id)
        {
            try
            {
                erros.Clear();

                var existingEvent = _context.Events.FirstOrDefault(n => n.Id == Id);
                if (existingEvent == null)
                    return NotFound("Evento não encontrada.");

                _context.Events.Remove(existingEvent);
                _context.SaveChanges();

                return Ok($"Evento com ID {Id} foi removida com sucesso.");
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpDelete("DeleteInformative/{Id}")]
        public IActionResult DeleteInformative(int Id)
        {
            try
            {
                erros.Clear();

                var existingInfo = _context.Informatives.FirstOrDefault(n => n.Id == Id);
                if (existingInfo == null)
                    return NotFound("Informativo não encontrada.");

                _context.Informatives.Remove(existingInfo);
                _context.SaveChanges();

                return Ok($"Informativo com ID {Id} foi removida com sucesso.");
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpDelete("DeleteTreatment/{Id}")]
        public IActionResult DeleteTreatment(int Id)
        {
            try
            {
                erros.Clear();

                var existingTreatment = _context.Treatment.FirstOrDefault(n => n.Id == Id);
                if (existingTreatment == null)
                    return NotFound("Tratamento não encontrada.");

                _context.Treatment.Remove(existingTreatment);
                _context.SaveChanges();

                return Ok($"Tratamento com ID {Id} foi removida com sucesso.");
            }
            catch (Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // ROTINAS 
        // Criar rotina 
        [HttpPost("CreateRoutine")]
        public async Task<IActionResult> CreateRoutine([FromBody] Routine routine)
        {
            if (routine == null) return BadRequest("Rotina inválida."); 


            _context.Routines.Add(routine);
            await _context.SaveChangesAsync();
            return Ok(routine);
        }

        // Atualizar rotina 
        [HttpPut("UpdateRoutine/{id}")]
        public async Task<IActionResult> UpdateRoutine(int id, [FromBody] Routine routine)
        {
            var existing = await _context.Routines.FindAsync(id);
            if (existing == null) return NotFound();

            existing.Title = routine.Title;
            existing.Description = routine.Description;
            existing.StartDate = routine.StartDate;
            existing.EndDate = routine.EndDate;
            existing.Category = routine.Category;
            existing.Location = routine.Location;
            existing.Activities = routine.Activities;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

        [HttpGet("GetRoutine/{Id}")]
        public IActionResult GetRoutine(int Id)
        {
            try
            {
                erros.Clear();

                var routine = _context.Routines.FirstOrDefault(r => r.Id == Id);
                if (routine == null)
                    return NotFound($"Rotina com Id {Id} não encontrada.");
       
                return Ok(routine);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetAllRoutines")]
        public IActionResult GetAllRoutines()
        {
            try
            {
                var routines = _context.Routines.ToList();

                if (routines == null || !routines.Any())
                    return NotFound("Nenhuma rotina encontrada.");

                return Ok(routines);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        [HttpGet("GetAllRoutinesByUser/{Email}")]
        public IActionResult GetAllRoutinesByUser(string Email)
        {
            try
            {
                var routines = _context.Routines.Where(r => r.UserEmail == Email).ToList();

                if (routines == null || !routines.Any())
                    return NotFound("Nenhuma rotina encontrada para este usuário."); 

                return Ok(routines);
            }
            catch (System.Exception ex)
            {
                var mensagemCompleta = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                erros.Add(new Erro(500, mensagemCompleta, ex.ToString(), ""));
                return StatusCode(500, erros);
            }
        }

        // Excluir rotina 
        [HttpDelete("DeleteRoutine/{id}")]
        public async Task<IActionResult> DeleteRoutine(int id)
        {
            var routine = await _context.Routines.FindAsync(id);
            if (routine == null) return NotFound();

            _context.Routines.Remove(routine);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
