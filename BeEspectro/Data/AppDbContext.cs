using Microsoft.EntityFrameworkCore;
using BeEspectro.Models.HealthHistory;
using static BeEspectro.Models.ClassBeEspectro;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;
using BeEspectro.Models;
using System.Text.RegularExpressions;

namespace BeEspectro.Data
{
    public class AppDbContext : DbContext
    {
        // Aqui define a tabela Users
        public DbSet<User> Users { get; set; }
        public DbSet<MyCircle> MyCircle {  get; set; }
        public DbSet<Searchs> Searchs { get; set; }
        public DbSet<Events> Events { get; set; }
        public DbSet<Informative> Informatives { get; set; }
        public DbSet<Noticia> Noticias { get; set; }
        public DbSet<Treatment> Treatment { get; set; }
        public DbSet<EventCalendar> EventCalendar { get; set; }
        public DbSet<Routine> Routines { get; set; }
        public DbSet<Reminders> Reminders { get; set; }
        public DbSet<Doctors> Doctors {  get; set; }
        public DbSet<Consultas> Consultas { get; set; }
        public DbSet<ProfessionalReview> ProfessionalReviews { get; set; }
        public DbSet<Exams> Exams { get; set; }

        // Novos 
        public DbSet<HealthTherapy> HealthTherapies { get; set; }
        public DbSet<HealthTreatment> HealthTreatments { get; set; }
        public DbSet<Medicines> Medicines { get; set; }
        public DbSet<Notes> Notes {  get; set; }
        public DbSet<Emotions> Emotions { get; set; }
        public DbSet<EmotionSituation> EmotionSituation {  get; set; }
        public DbSet<EmotionToDo> EmotionToDo {  get; set; }
        public DbSet<Welcomes> Welcomes { get; set; }
        public DbSet<Activity> Activities { get; set; }
        public DbSet<EducationContent> EducationContents { get; set; }
        public DbSet<EducationProgress> EducationProgresses { get; set; }
        public DbSet<Places> Places { get; set; }
        public DbSet<PlacesCharacteristics> PlacesCharacteristics { get; set; }
        public DbSet<Evaluation> Evaluation { get; set; }

        // ===== Módulo Pré-Diagnóstico ===== 
        public DbSet<PreDiagnosisQuestion> PreDiagnosisQuestions { get; set; }
        public DbSet<PreDiagnosisSubmission> PreDiagnosisSubmissions { get; set; }
        public DbSet<PreDiagnosisAnswer> PreDiagnosisAnswers { get; set; }
        // ===== Catálogo de formulários / regras / recomendações / recursos / consentimento ===== 
        public DbSet<ScreeningForm> ScreeningForms { get; set; }
        public DbSet<ScreeningRule> ScreeningRules { get; set; }
        public DbSet<ScreeningRecommendation> ScreeningRecommendations { get; set; }
        public DbSet<HelpfulResource> HelpfulResources { get; set; }
        public DbSet<ScreeningConsent> ScreeningConsents { get; set; }

        // ========== hISTÓRIAS ===========
        public DbSet<EmotionStory> EmotionStory { get; set; }
        public DbSet<EmotionChoice> EmotionChoice { get; set; }
        public DbSet<EmotionScene> EmotionScene { get; set; }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Pictogram> Pictograms { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<FavoriteItem> FavoriteItems { get; set; }
        public DbSet<AiMessage> AiMessages { get; set; }

        // ===== FÓRUM ===== 
        public DbSet<ForumCategory> ForumCategories { get; set; }
        public DbSet<ForumThread> ForumThreads { get; set; }
        public DbSet<ForumPost> ForumPosts { get; set; }
        public DbSet<ForumAttachment> ForumAttachments { get; set; }
        public DbSet<ForumTag> ForumTags { get; set; }
        public DbSet<ThreadTag> ThreadTags { get; set; }
        public DbSet<PostReaction> PostReactions { get; set; }
        public DbSet<ThreadSubscription> ThreadSubscriptions { get; set; }
        public DbSet<PostReport> PostReports { get; set; }
        public DbSet<PostModerationAction> PostModerationActions { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            // Cria o banco/tabelas se ainda não existir
          //  Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // configurações adicionais da tabela Users
            modelBuilder.Entity<User>().HasKey(u => u.UserId); // chave

            // tornar CPF único
            modelBuilder.Entity<User>()
                .HasIndex(u => u.CPF)
                .IsUnique();

            modelBuilder.Entity<MyCircle>().HasKey(m => m.Id); // chave

            modelBuilder.Entity<Searchs>().HasKey(s => s.Id);

            modelBuilder.Entity<Events>().HasKey(e => e.Id);

            modelBuilder.Entity<Informative>().HasKey(i => i.Id);

            modelBuilder.Entity<Noticia>().HasKey(i => i.Id);

            modelBuilder.Entity<Treatment>().HasKey(i => i.Id);

            modelBuilder.Entity<EventCalendar>().HasKey(c => c.Id);

            modelBuilder.Entity<Routine>().HasKey(r => r.Id);

            modelBuilder.Entity<Reminders>().HasKey(r => r.Id);

            modelBuilder.Entity<Doctors>().HasKey(d => d.Id);

            modelBuilder.Entity<Consultas>().HasKey(c => c.Id);

            modelBuilder.Entity<Exams>().HasKey(e => e.Id);

            modelBuilder.Entity<Places>().HasKey(p => p.Id);
            modelBuilder.Entity<PlacesCharacteristics>().HasKey(pc => pc.Id);
            modelBuilder.Entity<Evaluation>().HasKey(e => e.Id);

            // � �  Configurar Activities como JSON + ValueComparer
            var comparer = new ValueComparer<List<RoutineActivity>>(
                (c1, c2) => JsonSerializer.Serialize(c1, (JsonSerializerOptions)null) == JsonSerializer.Serialize(c2, (JsonSerializerOptions)null),
                c => JsonSerializer.Serialize(c, (JsonSerializerOptions)null).GetHashCode(),
                c => JsonSerializer.Deserialize<List<RoutineActivity>>(JsonSerializer.Serialize(c, (JsonSerializerOptions)null),
               (JsonSerializerOptions)null)
            );

            modelBuilder.Entity<Routine>()
                .Property(r => r.Activities)
                .HasConversion(
                    v => JsonSerializer.Serialize(v,
                    (JsonSerializerOptions)null),
                    v =>
                    JsonSerializer.Deserialize<List<RoutineActivity>>(v,
                    (JsonSerializerOptions)null),
                    comparer
                    );

            modelBuilder.Entity<ProfessionalReview>().HasKey(r => r.ReviewId);

            modelBuilder.Entity<ProfessionalReview>()
                .HasOne(r => r.Professional)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.ProfessionalId);

            modelBuilder.Entity<ProfessionalReview>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId);

            // Configurar chaves explícitas para novas tabelas: 
            modelBuilder.Entity<HealthTherapy>().HasKey(t => t.HealthTherapyId);
            modelBuilder.Entity<HealthTreatment>().HasKey(t => t.HealthTreatmentId);
            modelBuilder.Entity<Medicines>().HasKey(m => m.Id);
            modelBuilder.Entity<Notes>().HasKey(n => n.Id);
            modelBuilder.Entity<Emotions>().HasKey(e => e.Id);
            modelBuilder.Entity<EmotionSituation>().HasKey(e => e.Id);
            modelBuilder.Entity<EmotionToDo>().HasKey(e => e.Id);

            // Relacionamento 1:N -> Emotions x EmotionSituation
            modelBuilder.Entity<Emotions>()
                .HasKey(e => e.Id);

            // Relacionamento 1:N -> Emotions x EmotionToDo
            modelBuilder.Entity<Emotions>()
                .HasKey(e => e.Id);

            modelBuilder.Entity<Welcomes>()
               .HasKey(w => w.Id);

            // ===== PRÉ-DIAGNÓSTICO ===== 
            modelBuilder.Entity<PreDiagnosisSubmission>()
                .HasMany(s => s.Answers)
                .WithOne(a => a.Submission)
                .HasForeignKey(a => a.SubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PreDiagnosisQuestion>()
                .HasIndex(q => new {
                    q.FormKey,
                    q.Locale,
                    q.IsActive,
                    q.Order
                });

            modelBuilder.Entity<PreDiagnosisSubmission>()
                .HasIndex(s => new { s.UserId, s.CreatedAt });

            // ===== Catálogo de formulários / regras / recomendações / recursos / consentimento =====
            modelBuilder.Entity<ScreeningForm>()
              .HasIndex(x => new {
                  x.Key,
                  x.Locale,
                  x.AgeRange,
                  x.IsActive
              });

            modelBuilder.Entity<ScreeningRule>()
                .HasIndex(x => new {
                    x.FormKey,
                    x.Locale,
                    x.MinScore,
                    x.MaxScore
                });

            modelBuilder.Entity<ScreeningRecommendation>()
                .HasIndex(x => new {
                    x.FormKey,
                    x.Locale,
                    x.Level,
                    x.DisplayOrder
                });

            modelBuilder.Entity<HelpfulResource>()
                .HasIndex(x => new {
                    x.FormKey,
                    x.Locale,
                    x.DisplayOrder
                });

            modelBuilder.Entity<ScreeningConsent>()
                .HasIndex(x => new {
                    x.UserId,
                    x.FormKey,
                    x.Locale
                });

            // Relação: 1 História → muitas Cenas
            modelBuilder.Entity<EmotionStory>()
                .HasMany(s => s.EmotionScenes)
                .WithOne(st => st.Story)
                .HasForeignKey(st => st.StoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relação: 1 Cena → muitas Escolhas
            modelBuilder.Entity<EmotionScene>()
                .HasMany(st => st.EmotionChoices)
                .WithOne(o => o.Scene)
                .HasForeignKey(o => o.SceneId)
                .OnDelete(DeleteBehavior.Cascade);

            // ===== FÓRUM: Categorias iniciais (seed) =====
             modelBuilder.Entity<ThreadTag>().HasKey(tt => new { tt.ThreadId, tt.TagId });

            modelBuilder.Entity<ForumCategory>().HasData(
                new ForumCategory
                {
                    Id = 1,
                    Name = "Acolhimento",
                    Slug = "acolhimento",
                    Description = "Espaço de acolhimento e troca de experiências.",
                    CreatedBy = "system"
                },
                new ForumCategory
                {
                    Id = 2,
                    Name = "Educação",
                    Slug = "educacao",
                    Description = "Discussões sobre inclusão escolar e práticas pedagógicas.",
                    CreatedBy = "system"
                },
                new ForumCategory
                {
                    Id = 3,
                    Name = "Grupo para Autistas",
                    Slug = "grupo - para - autistas",
                    Description = "Comunidade voltada a pessoas com TEA.",
                    CreatedBy = "system"
                },
                new ForumCategory
                {
                    Id = 4,
                    Name = "Grupo para Familiares",
                    Slug = "grupo - para - familiares",
                    Description = "Troca de vivências e apoio para familiares e cuidadores.",
                    CreatedBy = "system"
                },
                new ForumCategory
                {
                    Id = 5,
                    Name = "Encontros",
                    Slug = "encontros",
                    Description = "Organização e divulgação de encontros e eventos.",
                    CreatedBy = "system"
                });
        }
    }
}
