using Aplicacion.UseCases.Dashboard;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly ObtenerEstadisticasAdminUseCase _obtener;

        public DashboardController(ObtenerEstadisticasAdminUseCase obtener)
        {
            _obtener = obtener;
        }

        [HttpGet("estadisticas")]
        public async Task<IActionResult> Obtener()
        {
            var result = await _obtener.Ejecutar();
            return Ok(result);
        }
    }
}
