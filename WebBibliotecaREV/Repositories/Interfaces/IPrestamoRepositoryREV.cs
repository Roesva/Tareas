using WebBibliotecaREV.Models;

namespace WebBibliotecaREV.Repositories.Interfaces
{
    public interface IPrestamoRepositoryREV
    {
        Task<IEnumerable<PrestamoREV>> GetAllAsync();
        Task<PrestamoREV> GetByIdAsync(int id);
        Task AddAsync(PrestamoREV prestamo);
        Task UpdateAsync(PrestamoREV prestamo);
        Task DeleteAsync(int id);

        // Ejemplo de método relacional
        Task<IEnumerable<PrestamoREV>> GetPrestamosConDetalleAsync();
    }
}
