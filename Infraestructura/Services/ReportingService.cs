using Dominio.Interfaces;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace Infraestructura.Servicios
{
    public class ReportingService : IReportingService
    {
        private readonly AppDbContext _context;

        public ReportingService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalSociosAsync()
            => await _context.Socios.CountAsync();

        public async Task<int> GetSociosActivosAsync()
            => await _context.Socios.CountAsync(s => s.EstadoSocio == "Activo");

        public async Task<int> GetRenovacionesPendientesAsync()
            => await _context.Membresias.CountAsync(m => m.Estado == "Pendiente");

        public async Task<decimal> GetTotalIngresosAsync()
            => await _context.Pagos.Where(p => p.Estado == "Confirmado").SumAsync(p => p.Monto);

        public async Task<int> GetPagosTotalesAsync()
            => await _context.Pagos.CountAsync();
    }
}
