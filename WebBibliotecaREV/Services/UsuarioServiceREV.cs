using AutoMapper;
using WebBibliotecaREV.DTOs;
using WebBibliotecaREV.Models;
using WebBibliotecaREV.Repositories.Interfaces;
using WebBibliotecaREV.Services.Interfaces;

namespace WebBibliotecaREV.Services
{
    public class UsuarioServiceREV : IUsuarioServiceREV
    {
        private readonly IUsuarioRepositoryREV _usuarioRepository;
        private readonly IMapper _mapper;

        public UsuarioServiceREV(IUsuarioRepositoryREV usuarioRepository, IMapper mapper)
        {
            _usuarioRepository = usuarioRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UsuarioDtoREV>> GetAllAsync()
        {
            var usuarios = await _usuarioRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UsuarioDtoREV>>(usuarios);
        }

        public async Task<UsuarioDtoREV> GetByIdAsync(int id)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            return _mapper.Map<UsuarioDtoREV>(usuario);
        }

        public async Task AddAsync(UsuarioDtoREV usuarioDto)
        {
            var usuario = _mapper.Map<UsuarioREV>(usuarioDto);
            await _usuarioRepository.AddAsync(usuario);
        }

        public async Task UpdateAsync(UsuarioDtoREV usuarioDto)
        {
            var usuario = _mapper.Map<UsuarioREV>(usuarioDto);
            await _usuarioRepository.UpdateAsync(usuario);
        }

        public async Task DeleteAsync(int id)
        {
            await _usuarioRepository.DeleteAsync(id);
        }
    }
}
