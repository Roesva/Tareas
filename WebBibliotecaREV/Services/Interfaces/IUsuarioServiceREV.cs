using WebBibliotecaREV.DTOs;

namespace WebBibliotecaREV.Services.Interfaces
{

        public interface IUsuarioServiceREV
        {
            Task<IEnumerable<UsuarioDtoREV>> GetAllAsync();
            Task<UsuarioDtoREV> GetByIdAsync(int id);
            Task AddAsync(UsuarioDtoREV usuarioDto);
            Task UpdateAsync(UsuarioDtoREV usuarioDto);
            Task DeleteAsync(int id);
        }
    
}
