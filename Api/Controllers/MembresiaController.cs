using Aplicacion.DTOs.Membresia;
using Aplicacion.UseCases.Membresias;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MembresiaController : ControllerBase
    {
        private readonly SolicitarMembresiaUseCase _solicitar;
        private readonly RenovarMembresiaUseCase _renovar;
        private readonly ListarMembresiasUseCase _listar;
        private readonly ObtenerMembresiaActualUseCase _obtener;

        public MembresiaController(
            SolicitarMembresiaUseCase solicitar,
            RenovarMembresiaUseCase renovar,
            ListarMembresiasUseCase listar,
            ObtenerMembresiaActualUseCase obtener)
        {
            _solicitar = solicitar;
            _renovar = renovar;
            _listar = listar;
            _obtener = obtener;
        }

        [HttpPost("solicitar")]
        public async Task<IActionResult> Solicitar([FromBody] MembresiaCreateDTO dto)
        {
            try
            {
                var result = await _solicitar.Ejecutar(dto);
                return Ok(result);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }

        }

        [HttpPut("renovar/{id}")]
        public async Task<IActionResult> Renovar(Guid id)
        {
            await _renovar.Ejecutar(id);
            return Ok(new { mensaje = "Solicitud de renovación enviada" });
        }

        [HttpGet("listar")]
        public async Task<IActionResult> Listar()
        {
            var result = await _listar.Ejecutar();
            return Ok(result);
        }

        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> Obtener(Guid usuarioId)
        {
            var result = await _obtener.Ejecutar(usuarioId);
            return Ok(result);
        }
    }
}
