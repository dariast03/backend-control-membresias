using Aplicacion.UseCases.Notificaciones;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificacionController : ControllerBase
    {
        private readonly ListarNotificacionesUseCase _listar;
        private readonly MarcarLeidaUseCase _marcar;

        public NotificacionController(ListarNotificacionesUseCase listar, MarcarLeidaUseCase marcar)
        {
            _listar = listar;
            _marcar = marcar;
        }

        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> Listar(Guid usuarioId)
        {
            var result = await _listar.Ejecutar(usuarioId);
            return Ok(result);
        }

        [HttpPut("leer/{id}")]
        public async Task<IActionResult> MarcarLeida(Guid id)
        {
            await _marcar.Ejecutar(id);
            return Ok(new { mensaje = "Notificación marcada como leída" });
        }
    }
}
