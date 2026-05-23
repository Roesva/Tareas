using Microsoft.AspNetCore.Mvc;
using WebBibliotecaREV.DTOs;
using WebBibliotecaREV.Services.Interfaces;

namespace WebBibliotecaREV.Controllers
{
    [ApiController]
    [Route("api/Prestamo")]
    public class PrestamoControllerREV : ControllerBase
    {
        private readonly IPrestamoServiceREV _prestamoService;

        public PrestamoControllerREV(IPrestamoServiceREV prestamoService)
        {
            _prestamoService = prestamoService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrestamoDtoREV>>> GetAll()
        {
            var prestamos = await _prestamoService.GetAllAsync();
            return Ok(prestamos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PrestamoDtoREV>> GetById(int id)
        {
            var prestamo = await _prestamoService.GetByIdAsync(id);
            if (prestamo == null) return NotFound();
            return Ok(prestamo);
        }

        [HttpPost]
        public async Task<ActionResult> Create(PrestamoDtoREV prestamoDto)
        {
            await _prestamoService.AddAsync(prestamoDto);
            return CreatedAtAction(nameof(GetById), new { id = prestamoDto.IdPrestamo }, prestamoDto);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, PrestamoDtoREV prestamoDto)
        {
            if (id != prestamoDto.IdPrestamo) return BadRequest();
            await _prestamoService.UpdateAsync(prestamoDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _prestamoService.DeleteAsync(id);
            return NoContent();
        }

        // Endpoint extra para préstamos con detalle
        [HttpGet("detalle")]
        public async Task<ActionResult<IEnumerable<PrestamoDtoREV>>> GetPrestamosConDetalle()
        {
            var prestamos = await _prestamoService.GetPrestamosConDetalleAsync();
            return Ok(prestamos);
        }
    }
}
