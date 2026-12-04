using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using T2CAMPOSCRUZJHOSEPANTONY.Models.Dtos;
using T2CAMPOSCRUZJHOSEPANTONY.Services;

namespace T2CAMPOSCRUZJHOSEPANTONY.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PasajesApiController : ControllerBase
    {
        private readonly IPasajeService _pasajeService;

        public PasajesApiController(IPasajeService pasajeService)
        {
            _pasajeService = pasajeService;
        }
        
        [HttpGet("GetPasajes")]
        public async Task<IActionResult> GetPasajes()
        {
            var lista = await _pasajeService.GetPasajes();
            return Ok(lista);
        }
        
        [HttpGet("GetPasajeros")]
        public async Task<IActionResult> GetPasajeros()
        {
            var lista = await _pasajeService.GetPasajeros();
            return Ok(lista);
        }
        
        [HttpGet("GetPasajePorId/{id}")]
        public async Task<IActionResult> GetPasajePorId(int id)
        {
            var pasaje = await _pasajeService.GetPasajePorId(id);
            if (pasaje == null)
                return NotFound($"No se encontró el pasaje con ID {id}.");

            return Ok(pasaje);
        }
        
        [HttpPut("ActualizarPasaje")]
        public async Task<IActionResult> ActualizarPasaje([FromBody] PasajeUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                string mensaje = await _pasajeService.ActualizarPasaje(dto);
                return Ok(mensaje);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
