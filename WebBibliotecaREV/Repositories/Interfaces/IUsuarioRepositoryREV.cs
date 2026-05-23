using WebBibliotecaREV.Models;

namespace WebBibliotecaREV.Repositories.Interfaces
{
    public interface IUsuarioRepositoryREV
    {
        Task<IEnumerable<UsuarioREV>> GetAllAsync();
        Task<UsuarioREV> GetByIdAsync(int id);
        Task AddAsync(UsuarioREV usuario);
        Task UpdateAsync(UsuarioREV usuario);
        Task DeleteAsync(int id);
    }
}
