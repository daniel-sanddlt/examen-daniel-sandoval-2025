using Microsoft.EntityFrameworkCore;
using WsApiexamen.Models;

namespace WsApiexamen.Data
{
    public class BdiExamenContext : DbContext
    {
        public BdiExamenContext(DbContextOptions<BdiExamenContext> options)
            : base(options) { }

        public DbSet<Examen> Examenes => Set<Examen>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Examen>(entity =>
            {
                entity.ToTable("tblExamen");         // nombre real de la tabla

                entity.HasKey(e => e.IdExamen);      // PK

                entity.Property(e => e.IdExamen)
                      .HasColumnName("idExamen")
                      .ValueGeneratedOnAdd();        // IDENTITY(1,1)

                entity.Property(e => e.Nombre)
                      .HasColumnName("Nombre")
                      .HasMaxLength(255)
                      .IsUnicode(false);             // VARCHAR(255)

                entity.Property(e => e.Descripcion)
                      .HasColumnName("Descripcion")
                      .HasMaxLength(255)
                      .IsUnicode(false);             // VARCHAR(255)
            });
        }
    }
}
