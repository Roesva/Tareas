using Microsoft.AspNetCore.Mvc;
using WebBibliotecaREV.DTOs;
using WebBibliotecaREV.Services.Interfaces;

namespace WebBibliotecaREV.Controllers
{
    [ApiController]
    [Route("api/Usuario")]
    public class UsuarioControllerREV : ControllerBase
    {
        private readonly IUsuarioServiceREV _usuarioService;

        public UsuarioControllerREV(IUsuarioServiceREV usuarioService)
        {
            _usuarioService = usuarioService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioDtoREV>>> GetAll()
        {
            var usuarios = await _usuarioService.GetAllAsync();
            return Ok(usuarios);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioDtoREV>> GetById(int id)
        {
            var usuario = await _usuarioService.GetByIdAsync(id);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<ActionResult> Create(UsuarioDtoREV usuarioDto)
        {
            await _usuarioService.AddAsync(usuarioDto);
            return CreatedAtAction(nameof(GetById), new { id = usuarioDto.IdUsuario }, usuarioDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, UsuarioDtoREV usuarioDto)
        {
            if (id != usuarioDto.IdUsuario) return BadRequest();
            await _usuarioService.UpdateAsync(usuarioDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _usuarioService.DeleteAsync(id);
            return NoContent();
        }
    }
}
