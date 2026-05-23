using Microsoft.EntityFrameworkCore;
using WebBibliotecaREV.Data;
using WebBibliotecaREV.Models;
using WebBibliotecaREV.Repositories.Interfaces;

namespace WebBibliotecaREV.Repositories
{
    public class PrestamoRepositoryREV : IPrestamoRepositoryREV
    {
        private readonly AppDbContextREV _context;

        public PrestamoRepositoryREV(AppDbContextREV context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PrestamoREV>> GetAllAsync()
        {
            return await _context.Prestamos
                .Include(p => p.Usuario)
                .Include(p => p.Libro)
                    .ThenInclude(l => l.Autor)
                .Include(p => p.Libro.Categoria)
                .ToListAsync();
        }

        public async Task<PrestamoREV> GetByIdAsync(int id)
        {
            return await _context.Prestamos
                .Include(p => p.Usuario)
                .Include(p => p.Libro)
                    .ThenInclude(l => l.Autor)
                .Include(p => p.Libro.Categoria)
                .FirstOrDefaultAsync(p => p.PrestamoId == id);
        }

        public async Task AddAsync(PrestamoREV prestamo)
        {
            _context.Prestamos.Add(prestamo);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(PrestamoREV prestamo)
        {
            _context.Prestamos.Update(prestamo);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo != null)
            {
                _context.Prestamos.Remove(prestamo);
                await _context.SaveChangesAsync();
            }
        }

        // Método relacional extra
        public async Task<IEnumerable<PrestamoREV>> GetPrestamosConDetalleAsync()
        {
            return await _context.Prestamos
                .Include(p => p.Usuario)
                .Include(p => p.Libro)
                    .ThenInclude(l => l.Autor)
                .Include(p => p.Libro.Categoria)
                .ToListAsync();
        }
    }
}
