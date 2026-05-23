using Microsoft.EntityFrameworkCore;
using WebBibliotecaREV.Data;
using WebBibliotecaREV.Models;
using WebBibliotecaREV.Repositories.Interfaces;

namespace WebBibliotecaREV.Repositories
{
    public class LibroRepositoryREV : ILibroRepositoryREV
    {
        private readonly AppDbContextREV _context;

        public LibroRepositoryREV(AppDbContextREV context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LibroREV>> GetAllAsync()
        {
            return await _context.Libros
                .Include(l => l.Autor)
                .Include(l => l.Categoria)
                .ToListAsync();
        }

        public async Task<LibroREV> GetByIdAsync(int id)
        {
            return await _context.Libros
                .Include(l => l.Autor)
                .Include(l => l.Categoria)
                .FirstOrDefaultAsync(l => l.LibroId == id);
        }

        public async Task AddAsync(LibroREV libro)
        {
            _context.Libros.Add(libro);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(LibroREV libro)
        {
            _context.Libros.Update(libro);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();
            }
        }
    }
}
