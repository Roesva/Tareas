using WebBibliotecaREV.DTOs;

namespace WebBibliotecaREV.Services.Interfaces
{
    public interface IPrestamoServiceREV
    {
        Task<IEnumerable<PrestamoDtoREV>> GetAllAsync();
        Task<PrestamoDtoREV> GetByIdAsync(int id);
        Task AddAsync(PrestamoDtoREV prestamoDto);
        Task UpdateAsync(PrestamoDtoREV prestamoDto);
        Task DeleteAsync(int id);

        // Método relacional extra
        Task<IEnumerable<PrestamoDtoREV>> GetPrestamosConDetalleAsync();
    }
}

