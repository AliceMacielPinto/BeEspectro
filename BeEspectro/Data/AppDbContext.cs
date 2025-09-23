using Microsoft.EntityFrameworkCore;
using BeEspectro.Models.HealthHistory;
using static BeEspectro.Models.ClassBeEspectro;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;
using BeEspectro.Models;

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
        }
    }
}
