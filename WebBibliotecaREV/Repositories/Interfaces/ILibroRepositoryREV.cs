using WebBibliotecaREV.Models;

namespace WebBibliotecaREV.Repositories.Interfaces
{
    public interface ILibroRepositoryREV
    {
        Task<IEnumerable<LibroREV>> GetAllAsync();
        Task<LibroREV> GetByIdAsync(int id);
        Task AddAsync(LibroREV libro);
        Task UpdateAsync(LibroREV libro);
        Task DeleteAsync(int id);
    }
}
