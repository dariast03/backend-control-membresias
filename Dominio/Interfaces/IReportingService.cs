using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IReportingService
    {
        Task<int> GetTotalSociosAsync();
        Task<int> GetSociosActivosAsync();
        Task<int> GetRenovacionesPendientesAsync();
        Task<decimal> GetTotalIngresosAsync();
        Task<int> GetPagosTotalesAsync();
    }
}
