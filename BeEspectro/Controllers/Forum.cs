using BeEspectro.Data;
using BeEspectro.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace BeEspectro.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ForumController : ControllerBase
    {
        private readonly AppDbContext _db;
        private const int REPORT_THRESHOLD = 3;

        public ForumController(AppDbContext db) => _db = db;

        // ================= Helpers =================
        private string? GetCurrentEmail()
        {
            var email = User?.FindFirstValue(ClaimTypes.Email);
            if (!string.IsNullOrWhiteSpace(email)) return email;

            var emailHeader = Request.Headers["X-User-Email"].FirstOrDefault();
            return string.IsNullOrWhiteSpace(emailHeader) ? null : emailHeader;
        }

        private static bool IsAdmin(ClaimsPrincipal user)
            => user?.HasClaim("TypeOfUser", "1") == true;

        private static string Slugify(string text)
        {
            var s = text.Trim().ToLowerInvariant();
            foreach (var c in Path.GetInvalidFileNameChars()) s = s.Replace(c.ToString(), "");
            s = Regex.Replace(s, @"\s+", "-");
            s = Regex.Replace(s, @"[^a-z0-9\-]", "");
            return s;
        }

        private bool IsAdminRequest()
        {
            if (IsAdmin(User)) return true;
            var email = GetCurrentEmail()?.ToLowerInvariant();
            var devAdmins = new[] { "adm@teste.com", "joaquina@teste.com", "dev@teste.com" };
            return !string.IsNullOrWhiteSpace(email) && devAdmins.Contains(email);
        }

        // ================= Categories =================

        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var list = await _db.ForumCategories
                .AsNoTracking()
                .Where(c => !c.IsDeleted)
                .OrderBy(c => c.Name)
                .Select(c => new CategoryVm
                {
                    Id = c.Id,
                    Slug = c.Slug,
                    Name = c.Name,
                    Description = c.Description,
                    ThreadsCount = c.Threads.Count(t => !t.IsDeleted),
                    IsPrivate = c.IsPrivate
                })
                .ToListAsync();

            return Ok(list);
        }

        [HttpGet("categories/{id:int}")]
        public async Task<IActionResult> GetCategoryById([FromRoute] int id)
        {
            var c = await _db.ForumCategories
                .AsNoTracking()
                .Where(x => x.Id == id && !x.IsDeleted)
                .Select(x => new CategoryVm
                {
                    Id = x.Id,
                    Slug = x.Slug,
                    Name = x.Name,
                    Description = x.Description,
                    ThreadsCount = x.Threads.Count(t => !t.IsDeleted),
                    IsPrivate = x.IsPrivate
                })
                .FirstOrDefaultAsync();

            return c is null ? NotFound("Categoria não encontrada.") : Ok(c);
        }

        [HttpPost("categories")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryCreateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Nome é obrigatório.");

            var slug = Slugify(dto.Name);

            var exists = await _db.ForumCategories
                .AnyAsync(c => !c.IsDeleted &&
                               (c.Slug == slug || c.Name.ToLower() == dto.Name.Trim().ToLower()));
            if (exists) return Conflict("Já existe uma categoria com este nome.");

            var cat = new ForumCategory
            {
                Name = dto.Name.Trim(),
                Description = dto.Description,
                Slug = slug,
                IsPrivate = dto.IsPrivate,
                CreatedBy = GetCurrentEmail() ?? "system"
            };

            _db.ForumCategories.Add(cat);
            await _db.SaveChangesAsync();
            return Ok(new { cat.Id, cat.Slug });
        }

        [HttpDelete("categories/{id:int}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteCategory([FromRoute] int id, [FromQuery] int? moveToCategoryId = null)
        {
            var cat = await _db.ForumCategories
                .Include(c => c.Threads.Where(t => !t.IsDeleted))
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);

            if (cat is null) return NotFound("Categoria não encontrada.");

            if (cat.Threads.Any())
            {
                if (moveToCategoryId is null)
                    return BadRequest("A categoria possui tópicos. Informe ?moveToCategoryId=<id> para movê-los.");

                if (moveToCategoryId == id)
                    return BadRequest("Categoria de destino não pode ser a mesma.");

                var target = await _db.ForumCategories
                    .FirstOrDefaultAsync(c => c.Id == moveToCategoryId && !c.IsDeleted);
                if (target is null) return BadRequest("Categoria de destino inválida.");

                await _db.ForumThreads
                    .Where(t => t.CategoryId == id && !t.IsDeleted)
                    .ExecuteUpdateAsync(u => u.SetProperty(t => t.CategoryId, target.Id));
            }

            cat.IsDeleted = true;
            await _db.SaveChangesAsync();
            return Ok(new { deleted = id });
        }

        // ================= Threads =================

        [HttpGet("threads")]
        public async Task<IActionResult> GetThreads(
            [FromQuery] int categoryId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? search = null)
        {
            var q = _db.ForumThreads
                .AsNoTracking()
                .Where(t => !t.IsDeleted && t.CategoryId == categoryId);

            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(t => EF.Functions.Like(t.Title, $"%{search}%"));

            q = q.OrderByDescending(t => t.IsPinned).ThenByDescending(t => t.CreatedAt);

            var total = await q.CountAsync();
            var size = Math.Clamp(pageSize, 5, 100);

            var items = await q
                .Skip((page - 1) * size)
                .Take(size)
                .Select(t => new ThreadVm
                {
                    Id = t.Id,
                    CategoryId = t.CategoryId,
                    Title = t.Title,
                    AuthorEmail = t.AuthorEmail,
                    IsLocked = t.IsLocked,
                    IsPinned = t.IsPinned,
                    Views = t.Views,
                    CreatedAt = t.CreatedAt,
                    Tags = t.ThreadTags.Select(tt => tt.Tag.Name)
                })
                .ToListAsync();

            return Ok(new PagedResult<ThreadVm>(items, total, page, size));
        }

        [HttpPost("threads")]
        [Authorize]
        public async Task<IActionResult> CreateThread([FromBody] ThreadCreateDto dto)
        {
            var email = GetCurrentEmail();
            if (email is null) return Unauthorized();

            var recent = await _db.ForumThreads
                .AnyAsync(t => t.AuthorEmail == email && t.CreatedAt > DateTime.UtcNow.AddSeconds(-30));
            if (recent) return BadRequest("Aguarde alguns segundos antes de criar outro tópico.");

            var cat = await _db.ForumCategories.FindAsync(dto.CategoryId);
            if (cat is null || cat.IsDeleted) return NotFound("Categoria não encontrada.");

            var thread = new ForumThread
            {
                CategoryId = dto.CategoryId,
                Title = dto.Title.Trim(),
                AuthorEmail = email,
                IsPinned = false,
                IsLocked = false
            };

            if (dto.Tags?.Count > 0)
            {
                foreach (var tagName in dto.Tags.Distinct())
                {
                    var slug = Slugify(tagName);
                    var tag = await _db.ForumTags.FirstOrDefaultAsync(t => t.Slug == slug)
                              ?? new ForumTag { Name = tagName, Slug = slug };
                    thread.ThreadTags.Add(new ThreadTag { Thread = thread, Tag = tag });
                }
            }

            if (!string.IsNullOrWhiteSpace(dto.FirstPostContent))
            {
                thread.Posts.Add(new ForumPost
                {
                    Content = dto.FirstPostContent.Trim(),
                    AuthorEmail = email
                });
            }

            _db.ForumThreads.Add(thread);
            await _db.SaveChangesAsync();

            var vm = new ThreadVm
            {
                Id = thread.Id,
                CategoryId = thread.CategoryId,
                Title = thread.Title,
                AuthorEmail = thread.AuthorEmail,
                IsLocked = thread.IsLocked,
                IsPinned = thread.IsPinned,
                Views = thread.Views,
                CreatedAt = thread.CreatedAt,
                Tags = thread.ThreadTags.Select(tt => tt.Tag.Name)
            };

            return Ok(vm);
        }

        [HttpPost("threads/{id}/view")]
        public async Task<IActionResult> IncreaseView([FromRoute] int id)
        {
            var t = await _db.ForumThreads.FindAsync(id);
            if (t is null) return NotFound();
            t.Views++;
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("threads/{threadId}/subscribe")]
        [Authorize]
        public async Task<IActionResult> ToggleSubscribe([FromRoute] int threadId)
        {
            var email = GetCurrentEmail();
            if (email is null) return Unauthorized();

            var threadExists = await _db.ForumThreads.AnyAsync(t => t.Id == threadId && !t.IsDeleted);
            if (!threadExists) return NotFound();

            var s = await _db.ThreadSubscriptions
                .FirstOrDefaultAsync(x => x.ThreadId == threadId && x.UserEmail == email);

            if (s is null)
            {
                _db.ThreadSubscriptions.Add(new ThreadSubscription { ThreadId = threadId, UserEmail = email });
                await _db.SaveChangesAsync();
                return Ok(new { subscribed = true });
            }

            _db.ThreadSubscriptions.Remove(s);
            await _db.SaveChangesAsync();
            return Ok(new { subscribed = false });
        }

        [HttpPost("threads/{threadId:int}/visit")]
        [Authorize]
        public async Task<IActionResult> MarkVisited([FromRoute] int threadId)
        {
            var email = GetCurrentEmail();
            if (email is null) return Unauthorized();

            var exists = await _db.ForumThreads.AnyAsync(t => t.Id == threadId && !t.IsDeleted);
            if (!exists) return NotFound();

            var now = DateTime.UtcNow;

            var visit = await _db.ThreadVisits
                .FirstOrDefaultAsync(v => v.ThreadId == threadId && v.UserEmail == email);

            if (visit is null)
                _db.ThreadVisits.Add(new ThreadVisit { ThreadId = threadId, UserEmail = email, LastSeenAt = now });
            else
                visit.LastSeenAt = now;

            await _db.SaveChangesAsync();
            return Ok(new { visited = true, at = now });
        }

        // Marca como lido tudo que está nas notificações do usuário
        [HttpPost("notifications/mark-all")]
        [Authorize]
        public async Task<IActionResult> MarkAllNotifications()
        {
            var email = GetCurrentEmail();
            if (string.IsNullOrWhiteSpace(email)) return Unauthorized();

            var since = DateTime.UtcNow.AddDays(-7);

            // threads que aparecem nas notificações
            var notifThreadIds = await (
                from t in _db.ForumThreads
                join p in _db.ForumPosts on t.Id equals p.ThreadId
                where !t.IsDeleted &&
                      (_db.ThreadSubscriptions.Any(s => s.ThreadId == t.Id && s.UserEmail == email && p.CreatedAt >= since)
                       || t.AuthorEmail == email
                       || p.AuthorEmail == email)
                select t.Id
            ).Distinct().ToListAsync();

            if (notifThreadIds.Count == 0) return Ok(new { updated = 0 });

            var now = DateTime.UtcNow;

            var visits = await _db.ThreadVisits
                .Where(v => v.UserEmail == email && notifThreadIds.Contains(v.ThreadId))
                .ToListAsync();

            var setIds = notifThreadIds.ToHashSet();
            foreach (var v in visits)
            {
                v.LastSeenAt = now;
                setIds.Remove(v.ThreadId);
            }
            // cria para os que não tinham
            foreach (var id in setIds)
                _db.ThreadVisits.Add(new ThreadVisit { ThreadId = id, UserEmail = email, LastSeenAt = now });

            var changed = await _db.SaveChangesAsync();
            return Ok(new { updated = changed, at = now });
        }

        // ================= Posts =================

        [HttpGet("threads/{threadId}/posts")]
        public async Task<IActionResult> GetPosts(
            [FromRoute] int threadId,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] bool includeHidden = false)
        {
            var baseQuery = _db.ForumPosts
                .AsNoTracking()
                .Where(p => p.ThreadId == threadId && !p.IsDeleted);

            if (!(includeHidden && IsAdmin(User)))
                baseQuery = baseQuery.Where(p => !p.IsHidden);

            var total = await baseQuery.CountAsync();
            var size = Math.Clamp(pageSize, 5, 100);

            var items = await (
                from p in baseQuery
                join u in _db.Users.AsNoTracking() on p.AuthorEmail equals u.Email into gj
                from u in gj.DefaultIfEmpty()
                orderby p.CreatedAt
                select new PostVm
                {
                    Id = p.Id,
                    ThreadId = p.ThreadId,
                    AuthorEmail = p.AuthorEmail,
                    AuthorName = u != null ? (u.Name ?? u.LoginUser ?? u.Email) : p.AuthorEmail,
                    AuthorPhotoUrl = u != null ? u.Photo : null,
                    Content = p.Content,
                    CreatedAt = p.CreatedAt,
                    EditedAt = p.EditedAt,
                    Likes = p.Reactions.Count(r => r.Type == "like"),
                    Reactions = new Dictionary<string, int>(), // será preenchido após o SELECT
                    Attachments = p.Attachments.Select(a => new AttachmentVm
                    {
                        Id = a.Id,
                        FileName = a.FileName,
                        FilePath = a.FilePath,
                        MimeType = a.MimeType,
                        SizeBytes = a.SizeBytes
                    }).ToList()
                })
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();

            // Agrega reações por post (todas as chaves)
            var postIds = items.Select(i => i.Id).ToList();

            var totals = await _db.PostReactions
                .Where(r => postIds.Contains(r.PostId))
                .GroupBy(r => new { r.PostId, r.Type })
                .Select(g => new { g.Key.PostId, g.Key.Type, Count = g.Count() })
                .ToListAsync();

            var totalsByPost = totals
                .GroupBy(x => x.PostId)
                .ToDictionary(
                    g => g.Key,
                    g => g.ToDictionary(x => x.Type, x => x.Count)
                );

            foreach (var it in items)
                it.Reactions = totalsByPost.TryGetValue(it.Id, out var dict) ? dict : new Dictionary<string, int>();

            return Ok(new PagedResult<PostVm>(items, total, page, size));
        }

        [HttpPost("posts")]
        [Authorize]
        public async Task<IActionResult> CreatePost([FromBody] PostCreateDto dto)
        {
            var email = GetCurrentEmail();
            if (email is null) return Unauthorized();

            var thread = await _db.ForumThreads.FindAsync(dto.ThreadId);
            if (thread is null || thread.IsDeleted) return NotFound("Tópico não encontrado.");
            if (thread.IsLocked) return BadRequest("Este tópico está bloqueado.");

            var recent = await _db.ForumPosts
                .AnyAsync(p => p.AuthorEmail == email && p.CreatedAt > DateTime.UtcNow.AddSeconds(-10));
            if (recent) return BadRequest("Aguarde alguns segundos antes de postar novamente.");

            var blocked = new[] { "palavr1", "palavr2" };
            if (blocked.Any(b => dto.Content.Contains(b, StringComparison.OrdinalIgnoreCase)))
                return BadRequest("Conteúdo contém termos não permitidos.");

            var post = new ForumPost
            {
                ThreadId = dto.ThreadId,
                AuthorEmail = email,
                Content = dto.Content.Trim()
            };

            _db.ForumPosts.Add(post);
            await _db.SaveChangesAsync();

            var u = await _db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Email == email);

            var vm = new PostVm
            {
                Id = post.Id,
                ThreadId = post.ThreadId,
                AuthorEmail = post.AuthorEmail,
                AuthorName = u != null ? (u.Name ?? u.LoginUser ?? u.Email) : post.AuthorEmail,
                AuthorPhotoUrl = u?.Photo,
                Content = post.Content,
                CreatedAt = post.CreatedAt,
                EditedAt = null,
                Likes = 0,
                Reactions = new Dictionary<string, int>(),
                Attachments = Array.Empty<AttachmentVm>()
            };

            return Ok(vm);
        }

        [HttpGet("threads/{threadId}/subscription")]
        [Authorize]
        public async Task<IActionResult> IsSubscribed([FromRoute] int threadId)
        {
            var email = GetCurrentEmail();
            if (email is null) return Unauthorized();

            var threadExists = await _db.ForumThreads
                .AnyAsync(t => t.Id == threadId && !t.IsDeleted);
            if (!threadExists) return NotFound("Tópico não encontrado.");

            var subscribed = await _db.ThreadSubscriptions
                .AnyAsync(s => s.ThreadId == threadId && s.UserEmail == email);

            return Ok(new { subscribed });
        }

        // ===== Reações =====

        [HttpPost("posts/{postId}/react/{type}")]
        [Authorize]
        public async Task<IActionResult> React([FromRoute] int postId, [FromRoute] string type)
        {
            var email = GetCurrentEmail();
            if (email is null) return Unauthorized();

            var post = await _db.ForumPosts.FindAsync(postId);
            if (post is null || post.IsDeleted) return NotFound("Post não encontrado.");

            type = (type ?? "").Trim().ToLowerInvariant();
            var allowed = new[] { "like", "smile", "heart", "joy", "wow", "love" };
            if (!allowed.Contains(type))
                return BadRequest("Tipo de reação inválido.");

            var existing = await _db.PostReactions
                .FirstOrDefaultAsync(r => r.PostId == postId && r.UserEmail == email && r.Type == type);

            if (existing is null)
            {
                _db.PostReactions.Add(new PostReaction
                {
                    PostId = postId,
                    UserEmail = email,
                    Type = type,
                    CreatedAt = DateTime.UtcNow
                });
            }
            else
            {
                _db.PostReactions.Remove(existing);
            }

            await _db.SaveChangesAsync();

            var totals = await _db.PostReactions
                .Where(r => r.PostId == postId)
                .GroupBy(r => r.Type)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToListAsync();

            var dict = totals.ToDictionary(x => x.Key, x => x.Count);
            return Ok(dict);
        }

        [HttpPost("posts/{postId}/like")] // retrocompatível
        [Authorize]
        public Task<IActionResult> ToggleLike([FromRoute] int postId) => React(postId, "like");

        // ================= Denúncia & Ocultação =================

        [HttpPost("posts/{postId}/report")]
        [Authorize]
        [Consumes("application/json", "text/plain")]
        public async Task<IActionResult> Report(
            [FromRoute] int postId,
            [FromBody] PostReportDto? body,
            [FromQuery] string? reason)
        {
            var email = GetCurrentEmail();
            if (email is null) return Unauthorized();

            var post = await _db.ForumPosts.FindAsync(postId);
            if (post is null || post.IsDeleted) return NotFound();
            if (string.Equals(post.AuthorEmail, email, StringComparison.OrdinalIgnoreCase))
                return BadRequest("Você não pode denunciar o próprio post.");

            var exists = await _db.PostReports
                .AnyAsync(r => r.PostId == postId && r.ReporterEmail == email);
            if (exists)
                return Ok(new { reported = false, message = "Você já denunciou este post." });

            var finalReason = body?.Reason ?? reason ?? "inadequado";
            if (!string.IsNullOrWhiteSpace(body?.Details))
                finalReason = $"{finalReason} | {body!.Details}".Trim();

            _db.PostReports.Add(new PostReport
            {
                PostId = postId,
                ReporterEmail = email,
                Reason = finalReason
            });

            post.ReportsCount++;

            if (post.ReportsCount >= REPORT_THRESHOLD)
            {
                post.IsHidden = true;
                post.HiddenAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync();
            return Ok(new { reported = true, hidden = post.IsHidden, reports = post.ReportsCount });
        }

        [HttpPost("posts/{postId}/unhide")]
        [Authorize]
        public async Task<IActionResult> Unhide([FromRoute] int postId)
        {
            if (!IsAdminRequest()) return Forbid();

            var post = await _db.ForumPosts.FindAsync(postId);
            if (post is null) return NotFound();

            post.IsHidden = false;
            post.ReportsCount = 0;
            post.HiddenAt = null;

            await _db.SaveChangesAsync();
            return Ok();
        }

        // ================= Relatórios de Denúncia (Admin) =================

        [HttpGet("reports")]
        [Authorize]
        public async Task<IActionResult> GetReportedPosts()
        {
            if (!IsAdminRequest()) return Forbid();

            var list = await (
                from p in _db.ForumPosts
                join t in _db.ForumThreads on p.ThreadId equals t.Id
                where !p.IsDeleted && p.ReportsCount > 0
                select new
                {
                    p.Id,
                    p.ThreadId,
                    ThreadTitle = t.Title,
                    AuthorEmail = p.AuthorEmail,
                    Content = p.Content,
                    ReportsCount = p.ReportsCount,
                    IsHidden = p.IsHidden,
                    ReportedAt = p.HiddenAt,
                    Reports = _db.PostReports
                        .Where(r => r.PostId == p.Id)
                        .OrderByDescending(r => r.CreatedAt)
                        .Select(r => new
                        {
                            r.Id,
                            r.ReporterEmail,
                            r.Reason,
                            r.CreatedAt
                        })
                        .ToList()
                }
            )
            .OrderByDescending(x => x.ReportsCount)
            .ToListAsync();

            return Ok(list);
        }

        // ================= Moderação (POST/PUT/GET/DELETE) =================

        [HttpPost("posts/{postId}/report/resolve")]
        [Authorize]
        [Consumes("application/json")]
        public async Task<IActionResult> ResolveReport([FromRoute] int postId, [FromBody] ResolveReportDto dto)
        {
            if (!IsAdminRequest()) return Forbid();

            var post = await _db.ForumPosts.FindAsync(postId);
            if (post is null) return NotFound("Post não encontrado.");

            var moderator = string.IsNullOrWhiteSpace(dto.Moderator)
                ? (GetCurrentEmail() ?? "moderacao@sistema")
                : dto.Moderator!.Trim();

            var decision = (dto.Decision ?? "keep").Trim().ToLowerInvariant();
            if (decision != "remove" && decision != "keep")
                return BadRequest("Decision inválida. Use 'remove' ou 'keep'.");

            if (decision == "remove")
            {
                post.IsDeleted = true;
                post.EditedAt = DateTime.UtcNow;
                post.DeletedAt = DateTime.UtcNow;
                post.DeletedBy = moderator;
            }
            else
            {
                post.IsHidden = false;
                post.ReportsCount = 0;
                post.HiddenAt = null;
                post.EditedAt = DateTime.UtcNow;
                post.IsDeleted = false;
                post.DeletedAt = null;
                post.DeletedBy = null;
            }

            _db.PostModerationActions.Add(new PostModerationAction
            {
                PostId = post.Id,
                Decision = decision,
                ModeratorEmail = moderator,
                Note = dto.Note,
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync();
            return Ok(new { resolved = true, decision });
        }

        [HttpPut("moderation/actions/{postId:int}")]
        [Authorize]
        public async Task<IActionResult> UpdateLastModerationAction([FromRoute] int postId, [FromBody] UpdateModerationActionDto body)
        {
            if (!IsAdminRequest()) return Forbid();

            var lastAction = await _db.PostModerationActions
                .Where(a => a.PostId == postId)
                .OrderByDescending(a => a.CreatedAt)
                .FirstOrDefaultAsync();

            if (lastAction is null) return NotFound("Nenhuma ação de moderação encontrada para o post.");

            var post = await _db.ForumPosts.FindAsync(postId);
            if (post is null) return NotFound("Post não encontrado.");

            var decision = (body.Decision ?? "keep").Trim().ToLowerInvariant();
            if (decision != "remove" && decision != "keep")
                return BadRequest("Decision inválida. Use 'remove' ou 'keep'.");

            if (decision == "remove")
            {
                post.IsDeleted = true;
                post.EditedAt = DateTime.UtcNow;
                post.DeletedAt = DateTime.UtcNow;
                post.DeletedBy = GetCurrentEmail() ?? lastAction.ModeratorEmail;
            }
            else
            {
                post.IsHidden = false;
                post.ReportsCount = 0;
                post.HiddenAt = null;
                post.IsDeleted = false;
                post.DeletedAt = null;
                post.DeletedBy = null;
                post.EditedAt = DateTime.UtcNow;
            }

            lastAction.Decision = decision;
            lastAction.Note = body.Note;
            await _db.SaveChangesAsync();

            return Ok(new { updated = true, decision });
        }

        [HttpGet("moderation/removed")]
        [Authorize]
        public async Task<IActionResult> GetRemovedByModeration()
        {
            if (!IsAdminRequest()) return Forbid();

            var lastRemovePerPost = _db.PostModerationActions
                .AsNoTracking()
                .Where(a => a.Decision == "remove")
                .GroupBy(a => a.PostId)
                .Select(g => new { PostId = g.Key, LastAt = g.Max(x => x.CreatedAt) });

            var query =
                from lr in lastRemovePerPost
                join a in _db.PostModerationActions.AsNoTracking()
                    on new { lr.PostId, lr.LastAt } equals new { PostId = a.PostId, LastAt = a.CreatedAt }
                join p in _db.ForumPosts.AsNoTracking() on a.PostId equals p.Id
                join t in _db.ForumThreads.AsNoTracking() on p.ThreadId equals t.Id
                orderby a.CreatedAt descending
                select new
                {
                    Id = p.Id,
                    Type = "forum",
                    ThreadId = p.ThreadId,
                    ThreadTitle = t.Title,
                    Title = t.Title,
                    Description = p.Content,
                    Author = p.AuthorEmail,
                    ContentType = "Post do Fórum",
                    Status = "Removido",
                    ModeratedAt = a.CreatedAt,
                    Moderator = a.ModeratorEmail,
                    RejectionReason = a.Note,
                    ReportsCount = p.ReportsCount
                };

            var list = await query.ToListAsync();
            return Ok(list);
        }

        [HttpGet("moderation/kept")]
        [Authorize]
        public async Task<IActionResult> GetKeptByModeration()
        {
            if (!IsAdminRequest()) return Forbid();

            var lastKeepPerPost = _db.PostModerationActions
                .AsNoTracking()
                .Where(a => a.Decision == "keep")
                .GroupBy(a => a.PostId)
                .Select(g => new { PostId = g.Key, LastAt = g.Max(x => x.CreatedAt) });

            var query =
                from lk in lastKeepPerPost
                join a in _db.PostModerationActions.AsNoTracking()
                    on new { lk.PostId, lk.LastAt } equals new { PostId = a.PostId, LastAt = a.CreatedAt }
                join p in _db.ForumPosts.AsNoTracking() on a.PostId equals p.Id
                join t in _db.ForumThreads.AsNoTracking() on p.ThreadId equals t.Id
                orderby a.CreatedAt descending
                select new
                {
                    Id = p.Id,
                    Type = "forum",
                    ThreadId = p.ThreadId,
                    ThreadTitle = t.Title,
                    Title = t.Title,
                    Description = p.Content,
                    Author = p.AuthorEmail,
                    ContentType = "Post do Fórum",
                    Status = "Aprovado",
                    ApprovedAt = a.CreatedAt,
                    ApprovedBy = a.ModeratorEmail,
                    ReportsCount = p.ReportsCount
                };

            var list = await query.ToListAsync();
            return Ok(list);
        }

        // ================= Notificação =================
        public record NotificationDto(
            int ThreadId,
            string ThreadTitle,
            int CategoryId,
            DateTime LastActivityAt,
            string LastPostPreview,
            int RecentPostsCount
        );

        [HttpGet("notifications")]
        public async Task<ActionResult<IEnumerable<NotificationDto>>> GetNotifications([FromQuery] int limit = 20)
        {
            var email = GetCurrentEmail();
            if (string.IsNullOrWhiteSpace(email)) return Unauthorized("Email não identificado.");
            if (limit <= 0) limit = 20;

            var since = DateTime.UtcNow.AddDays(-7);

            // 1) Agrega por tópico (traduzível pelo EF)
            var aggregated = await (
                from t in _db.ForumThreads.AsNoTracking()
                join p in _db.ForumPosts.AsNoTracking() on t.Id equals p.ThreadId
                where !t.IsDeleted &&
                      (
                        _db.ThreadSubscriptions.Any(s => s.ThreadId == t.Id && s.UserEmail == email && p.CreatedAt >= since)
                        || t.AuthorEmail == email
                        || p.AuthorEmail == email
                      )
                group p by new { t.Id, t.Title, t.CategoryId } into g
                select new
                {
                    ThreadId = g.Key.Id,
                    ThreadTitle = g.Key.Title,
                    CategoryId = g.Key.CategoryId,
                    LastActivityAt = g.Max(x => x.CreatedAt),
                    RecentPosts = g.Count(x => x.CreatedAt >= since)
                }
            )
            .OrderByDescending(x => x.LastActivityAt)
            .Take(limit)
            .ToListAsync();

            if (aggregated.Count == 0)
                return Ok(Array.Empty<NotificationDto>());

            var threadIds = aggregated.Select(a => a.ThreadId).ToList();

            // 2) Visitas do usuário (LastSeenAt) – em memória
            var visits = await _db.ThreadVisits.AsNoTracking()
                .Where(v => v.UserEmail == email && threadIds.Contains(v.ThreadId))
                .ToListAsync();
            var lastSeenByThread = visits.ToDictionary(v => v.ThreadId, v => v.LastSeenAt);

            // 3) Último post por thread para preview
            var lastPosts = await _db.ForumPosts.AsNoTracking()
                .Where(p => threadIds.Contains(p.ThreadId))
                .GroupBy(p => p.ThreadId)
                .Select(g => g.OrderByDescending(p => p.CreatedAt)
                              .Select(p => new { p.ThreadId, p.Content })
                              .FirstOrDefault()!)
                .ToListAsync();
            var previewByThread = lastPosts.Where(x => x != null)
                                           .ToDictionary(x => x.ThreadId, x => x.Content);

            static string Preview(string? raw, int max = 120)
            {
                if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
                var noHtml = Regex.Replace(raw, "<.*?>", string.Empty).Replace("&nbsp;", " ").Trim();
                return noHtml.Length <= max ? noHtml : noHtml[..max] + "...";
            }

            // 4) Monta DTO, zerando a contagem se já visto
            var result = aggregated.Select(x =>
            {
                var recent = x.RecentPosts;
                if (lastSeenByThread.TryGetValue(x.ThreadId, out var seenAt))
                {
                    if (x.LastActivityAt <= seenAt) recent = 0;
                }

                return new NotificationDto(
                    x.ThreadId,
                    x.ThreadTitle ?? "Tópico",
                    x.CategoryId,
                    DateTime.SpecifyKind(x.LastActivityAt, DateTimeKind.Utc),
                    Preview(previewByThread.GetValueOrDefault(x.ThreadId)),
                    recent
                );
            })
            .ToList();

            return Ok(result);
        }

        [HttpPost("notifications/mark-all-seen")]
        [Authorize]
        public async Task<IActionResult> MarkAllSeen()
        {
            var email = GetCurrentEmail();
            if (string.IsNullOrWhiteSpace(email)) return Unauthorized();

            var now = DateTime.UtcNow;

            // Pega todos os tópicos relevantes (assinados ou onde o usuário interagiu)
            var threadIds = await (
                from t in _db.ForumThreads.AsNoTracking()
                join p in _db.ForumPosts.AsNoTracking() on t.Id equals p.ThreadId
                join sub in _db.ThreadSubscriptions.AsNoTracking().Where(x => x.UserEmail == email)
                    on t.Id equals sub.ThreadId into subs
                from subOpt in subs.DefaultIfEmpty()
                where !t.IsDeleted && (subOpt != null || t.AuthorEmail == email || p.AuthorEmail == email)
                select t.Id
            ).Distinct().ToListAsync();

            // Upsert em massa
            var visits = await _db.ThreadVisits
                .Where(v => v.UserEmail == email && threadIds.Contains(v.ThreadId))
                .ToListAsync();

            var set = threadIds.ToHashSet();
            foreach (var v in visits) { v.LastSeenAt = now; set.Remove(v.ThreadId); }

            foreach (var newId in set)
                _db.ThreadVisits.Add(new ThreadVisit { ThreadId = newId, UserEmail = email, LastSeenAt = now });

            await _db.SaveChangesAsync();
            return Ok(new { done = true, updated = visits.Count, created = set.Count });
        }

        // ================= Upload de Anexos =================

        [HttpPost("posts/{postId}/attachments")]
        [Authorize]
        [RequestSizeLimit(20_000_000)]
        public async Task<IActionResult> UploadAttachment([FromRoute] int postId, IFormFile file)
        {
            var email = GetCurrentEmail();
            if (email is null) return Unauthorized();

            var post = await _db.ForumPosts.FindAsync(postId);
            if (post is null || post.IsDeleted) return NotFound("Post não encontrado.");

            var isOwner = string.Equals(post.AuthorEmail, email, StringComparison.OrdinalIgnoreCase);
            var isAdmin = IsAdmin(User);
            if (!isOwner && !isAdmin) return Forbid();

            if (file is null || file.Length == 0) return BadRequest("Arquivo inválido.");

            var allowedPrefixes = new[] { "image/", "video/", "application/pdf" };
            if (!allowedPrefixes.Any(p => file.ContentType.StartsWith(p)))
                return BadRequest("Tipo de arquivo não permitido.");

            var folder = Path.Combine("wwwroot", "uploads", "forum",
                DateTime.UtcNow.ToString("yyyy"), DateTime.UtcNow.ToString("MM"));
            Directory.CreateDirectory(folder);

            var safeName = $"{Guid.NewGuid():N}_{Path.GetFileName(file.FileName)}";
            var fullPath = Path.Combine(folder, safeName);

            await using (var fs = System.IO.File.Create(fullPath))
                await file.CopyToAsync(fs);

            var relPath = fullPath.Replace("wwwroot", "").Replace("\\", "/");

            _db.ForumAttachments.Add(new ForumAttachment
            {
                PostId = postId,
                FileName = file.FileName,
                FilePath = relPath,
                MimeType = file.ContentType,
                SizeBytes = file.Length
            });

            await _db.SaveChangesAsync();
            return Ok(new { path = relPath });
        }
    }
}
