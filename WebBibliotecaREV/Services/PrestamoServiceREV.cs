using AutoMapper;
using WebBibliotecaREV.DTOs;
using WebBibliotecaREV.Models;
using WebBibliotecaREV.Repositories.Interfaces;
using WebBibliotecaREV.Services.Interfaces;

namespace WebBibliotecaREV.Services
{
    public class PrestamoServiceREV : IPrestamoServiceREV
    {
        private readonly IPrestamoRepositoryREV _prestamoRepository;
        private readonly IMapper _mapper;

        public PrestamoServiceREV(IPrestamoRepositoryREV prestamoRepository, IMapper mapper)
        {
            _prestamoRepository = prestamoRepository;
            _mapper = mapper;
        }

        // ✅ Firma exacta: Task<IEnumerable<PrestamoDtoREV>>
        public async Task<IEnumerable<PrestamoDtoREV>> GetAllAsync()
        {
            var prestamos = await _prestamoRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<PrestamoDtoREV>>(prestamos);
        }

        // ✅ Firma exacta: Task<PrestamoDtoREV>
        public async Task<PrestamoDtoREV> GetByIdAsync(int id)
        {
            var prestamo = await _prestamoRepository.GetByIdAsync(id);
            return _mapper.Map<PrestamoDtoREV>(prestamo);
        }

        public async Task AddAsync(PrestamoDtoREV prestamoDto)
        {
            var prestamo = _mapper.Map<PrestamoREV>(prestamoDto);
            await _prestamoRepository.AddAsync(prestamo);
        }

        public async Task UpdateAsync(PrestamoDtoREV prestamoDto)
        {
            var prestamo = _mapper.Map<PrestamoREV>(prestamoDto);
            await _prestamoRepository.UpdateAsync(prestamo);
        }

        public async Task DeleteAsync(int id)
        {
            await _prestamoRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<PrestamoDtoREV>> GetPrestamosConDetalleAsync()
        {
            var prestamos = await _prestamoRepository.GetPrestamosConDetalleAsync();
            return _mapper.Map<IEnumerable<PrestamoDtoREV>>(prestamos);
        }
    }
}
