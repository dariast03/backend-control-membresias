using Dominio.Interfaces;

namespace Aplicacion.UseCases.Dashboard
{
    public class ObtenerEstadisticasAdminUseCase
    {
        private readonly IReportingService _reportingService;

        public ObtenerEstadisticasAdminUseCase(IReportingService reportingService)
        {
            _reportingService = reportingService;
        }

        public async Task<object> Ejecutar()
        {
            return new
            {
                TotalSocios = await _reportingService.GetTotalSociosAsync(),
                SociosActivos = await _reportingService.GetSociosActivosAsync(),
                RenovacionesPendientes = await _reportingService.GetRenovacionesPendientesAsync(),
                IngresosTotales = await _reportingService.GetTotalIngresosAsync(),
                PagosTotales = await _reportingService.GetPagosTotalesAsync()
            };
        }
    }
}
