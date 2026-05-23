using AutoMapper;
using WebBibliotecaREV.DTOs;
using WebBibliotecaREV.Models;
using WebBibliotecaREV.Repositories.Interfaces;
using WebBibliotecaREV.Services.Interfaces;

namespace WebBibliotecaREV.Services
{
    public class LibroServiceREV : ILibroServiceREV
    {
        private readonly ILibroRepositoryREV _libroRepository;
        private readonly IMapper _mapper;

        public LibroServiceREV(ILibroRepositoryREV libroRepository, IMapper mapper)
        {
            _libroRepository = libroRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LibroDtoREV>> GetAllAsync()
        {
            var libros = await _libroRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<LibroDtoREV>>(libros);
        }

        public async Task<LibroDtoREV> GetByIdAsync(int id)
        {
            var libro = await _libroRepository.GetByIdAsync(id);
            return _mapper.Map<LibroDtoREV>(libro);
        }

        public async Task AddAsync(LibroDtoREV libroDto)
        {
            var libro = _mapper.Map<LibroREV>(libroDto);
            await _libroRepository.AddAsync(libro);
        }

        public async Task UpdateAsync(LibroDtoREV libroDto)
        {
            var libro = _mapper.Map<LibroREV>(libroDto);
            await _libroRepository.UpdateAsync(libro);
        }

        public async Task DeleteAsync(int id)
        {
            await _libroRepository.DeleteAsync(id);
        }
    }
}
