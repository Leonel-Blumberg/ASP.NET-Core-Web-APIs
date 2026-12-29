using EventosAPI.Entidades;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EventosAPI.Datos
{
    public class ApplicationDbContext(DbContextOptions opciones) : IdentityDbContext<Usuario>(opciones)
    {
        public DbSet<Lugar> Lugares { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Lugar>().Property(x => x.Nombre).HasMaxLength(50);
            modelBuilder.Entity<Lugar>().Property(x => x.Direccion).HasMaxLength(100);

            modelBuilder.Entity<Evento>().Property(x => x.Titulo).HasMaxLength(100);
            modelBuilder.Entity<Evento>().Property(x => x.CodigoAccesoHash).HasMaxLength(44);
            modelBuilder.Entity<Evento>().Property(x => x.CodigoAccesoSal).HasMaxLength(16);
            modelBuilder.Entity<Evento>().HasOne(x => x.Lugar).WithMany(x => x.Eventos).HasForeignKey(x => x.LugarId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Usuario>().Property(x => x.Nombres).HasMaxLength(50);
            modelBuilder.Entity<Usuario>().Property(x => x.Apellidos).HasMaxLength(50);

            modelBuilder.Entity<Inscripcion>().HasKey(x => new { x.EventoId, x.UsuarioId });

            // SQL Server no guarda que la fecha es UTC, sin esto vuelve sin la Z y parece hora local
            modelBuilder.Entity<Inscripcion>().Property(x => x.FechaInscripcion).HasConversion(x => x, x => DateTime.SpecifyKind(x, DateTimeKind.Utc));
        }
    }
}
