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
    public class MembresiaRepository : GenericRepository<Membresia>, IMembresiaRepository
    {
        public MembresiaRepository(AppDbContext context) : base(context) { }

        public async Task<IEnumerable<Membresia>> GetByUsuarioAsync(Guid usuarioId)
            => await _context.Membresias.Include(m => m.Plan)
                                        .Where(m => m.UsuarioId == usuarioId)
                                        .ToListAsync();

        public async Task<Membresia?> GetActivaByUsuarioAsync(Guid usuarioId)
            => await _context.Membresias
            .Include(m => m.Plan)
            .FirstOrDefaultAsync(m => m.UsuarioId == usuarioId && m.Estado == "Activa");

        public async Task<IEnumerable<Membresia>> GetPendientesAprobacionAsync()
            => await _context.Membresias.Include(m => m.Usuario)
                                        .Where(m => m.Estado == "Pendiente")
                                        .ToListAsync();

        public async Task<IEnumerable<Membresia>> GetExpiringWithinDaysAsync(int days)
        {
            var limite = DateTime.Now.AddDays(days);
            return await _context.Membresias
                .Include(m => m.Usuario)
                .Where(m => m.FechaFin <= limite && m.Estado == "Activa")
                .ToListAsync();
        }

        public async Task<int> CountActiveAsync() => await _context.Membresias.CountAsync(m => m.Estado == "Activa");
        public async Task<int> CountInactiveAsync() => await _context.Membresias.CountAsync(m => m.Estado == "Vencida");

        public async Task<IEnumerable<Membresia>> GetAllAsync()
            => await _context.Membresias.Include(m => m.Usuario)
                                        .Include(m => m.Plan)
                                        .ToListAsync();
    }
}
