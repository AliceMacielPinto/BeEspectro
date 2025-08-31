using Microsoft.EntityFrameworkCore;
using BeEspectro.Models;
using static BeEspectro.Models.ClassBeEspectro;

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
        }
    }
}
