using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entities;
using Dominio.Interfaces;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Repository
{
    public class PagosRepository : GenericRepository<Pagos>, IPagosRepository
    {
        public PagosRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Pagos>> GetByUsuarioAsync(Guid usuarioId)
            => await _context.Pagos.Include(p => p.Membresia)
                                   .ThenInclude(m => m.Plan)
                                   .Where(p => p.UsuarioId == usuarioId)
                                   .OrderByDescending(p => p.FechaPago)
                                   .ToListAsync();

        public async Task<IEnumerable<Pagos>> GetByMembershipAsync(Guid membershipId)
            => await _context.Pagos.Where(p => p.MembresiaId == membershipId)
                                   .OrderByDescending(p => p.FechaPago)
                                   .ToListAsync();

        public async Task<IEnumerable<Pagos>> GetPendientesAsync()
            => await _context.Pagos.Where(p => p.Estado == "Pendiente")
                                   .Include(p => p.Usuario)
                                   .ToListAsync();

        public async Task<decimal> GetTotalIncomeAsync(DateTime? from = null, DateTime? to = null)
        {
            var query = _context.Pagos.AsQueryable().Where(p => p.Estado == "Confirmado");

            if (from.HasValue) query = query.Where(p => p.FechaPago >= from.Value);
            if (to.HasValue) query = query.Where(p => p.FechaPago <= to.Value);

            return await query.SumAsync(p => p.Monto);
        }

        public async Task<int> GetTotalTransactionsCountAsync(DateTime? from = null, DateTime? to = null)
        {
            var query = _context.Pagos.AsQueryable();

            if (from.HasValue) query = query.Where(p => p.FechaPago >= from.Value);
            if (to.HasValue) query = query.Where(p => p.FechaPago <= to.Value);

            return await query.CountAsync();
        }

        public async Task<IEnumerable<Pagos>> GetAllPaginatedAsync(int page, int pageSize)
            => await _context.Pagos.Include(p => p.Usuario)
                                   .OrderByDescending(p => p.FechaPago)
                                   .Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync();

        public async Task<IEnumerable<Pagos>> GetAllAsync()
        {
            return await _context.Pagos.Include(p => p.Usuario)
                                       .ToListAsync();
        }
    }
}
