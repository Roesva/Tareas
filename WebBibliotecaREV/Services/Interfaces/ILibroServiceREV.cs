using WebBibliotecaREV.DTOs;

namespace WebBibliotecaREV.Services.Interfaces
{
    public interface ILibroServiceREV
    {
        Task<IEnumerable<LibroDtoREV>> GetAllAsync();
        Task<LibroDtoREV> GetByIdAsync(int id);
        Task AddAsync(LibroDtoREV libroDto);
        Task UpdateAsync(LibroDtoREV libroDto);
        Task DeleteAsync(int id);
    }
}
