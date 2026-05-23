using Microsoft.EntityFrameworkCore;
using WebBibliotecaREV.Models;

namespace WebBibliotecaREV.Data
{
    public class AppDbContextREV : DbContext
    {
        public AppDbContextREV(DbContextOptions<AppDbContextREV> options) : base(options) { }


        // DbSets para tus entidades
        public DbSet<UsuarioREV> Usuarios { get; set; }
        public DbSet<LibroREV> Libros { get; set; }
        public DbSet<AutorREV> Autores { get; set; }
        public DbSet<CategoriaREV> Categorias { get; set; }
        public DbSet<PrestamoREV> Prestamos { get; set; }


        // Configuración adicional si necesitas
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ejemplo: relaciones
            modelBuilder.Entity<PrestamoREV>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Prestamos)
                .HasForeignKey(p => p.UsuarioId);

            modelBuilder.Entity<PrestamoREV>()
                .HasOne(p => p.Libro)
                .WithMany(l => l.Prestamos)
                .HasForeignKey(p => p.LibroId);
        }
    }
}
