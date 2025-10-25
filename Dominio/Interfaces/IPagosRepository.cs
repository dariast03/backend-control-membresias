using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IPagosRepository : IGenericRepositorio<Pagos>
    {
        Task<IEnumerable<Pagos>> GetByUsuarioAsync(Guid usuarioId);
        Task<IEnumerable<Pagos>> GetByMembershipAsync(Guid membershipId);
        Task<IEnumerable<Pagos>> GetPendientesAsync();
        Task<decimal> GetTotalIncomeAsync(DateTime? from = null, DateTime? to = null);
        Task<int> GetTotalTransactionsCountAsync(DateTime? from = null, DateTime? to = null);
        Task<IEnumerable<Pagos>> GetAllPaginatedAsync(int page, int pageSize);
    }
}
