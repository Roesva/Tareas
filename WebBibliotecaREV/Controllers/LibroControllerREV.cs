using Microsoft.AspNetCore.Mvc;
using WebBibliotecaREV.DTOs;
using WebBibliotecaREV.Services.Interfaces;

namespace WebBibliotecaREV.Controllers
{
    [ApiController]
    [Route("api/Libro")]
    public class LibroControllerREV : ControllerBase
    {
        private readonly ILibroServiceREV _libroService;

        public LibroControllerREV(ILibroServiceREV libroService)
        {
            _libroService = libroService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LibroDtoREV>>> GetAll()
        {
            var libros = await _libroService.GetAllAsync();
            return Ok(libros);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LibroDtoREV>> GetById(int id)
        {
            var libro = await _libroService.GetByIdAsync(id);
            if (libro == null) return NotFound();
            return Ok(libro);
        }

        [HttpPost]
        public async Task<ActionResult> Create(LibroDtoREV libroDto)
        {
            await _libroService.AddAsync(libroDto);
            return CreatedAtAction(nameof(GetById), new { id = libroDto.IdLibro }, libroDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, LibroDtoREV libroDto)
        {
            if (id != libroDto.IdLibro) return BadRequest();
            await _libroService.UpdateAsync(libroDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _libroService.DeleteAsync(id);
            return NoContent();
        }
    }
}
