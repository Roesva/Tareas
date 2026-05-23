using Microsoft.EntityFrameworkCore;
using WebBibliotecaREV.Data;
using WebBibliotecaREV.Models;
using WebBibliotecaREV.Repositories.Interfaces;


namespace WebBibliotecaREV.Repositories
{
    public class UsuarioRepositoryREV : IUsuarioRepositoryREV
    {
        private readonly AppDbContextREV _context;

        public UsuarioRepositoryREV(AppDbContextREV context)
        {
            _context = context;
        }

        public async Task<IEnumerable<UsuarioREV>> GetAllAsync()
        {
            return await _context.Usuarios.ToListAsync();
        }

        public async Task<UsuarioREV> GetByIdAsync(int id)
        {
            return await _context.Usuarios.FindAsync(id);
        }

        public async Task AddAsync(UsuarioREV usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(UsuarioREV usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }
        }
    }
}
