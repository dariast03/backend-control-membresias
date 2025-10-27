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
    public class SocioRepository : GenericRepository<Socio>, ISocioRepository
    {
        public SocioRepository(AppDbContext context) : base(context) { }

        public async Task<Socio?> GetByUsuarioIdAsync(Guid usuarioId)
            => await _context.Socios.Include(s => s.Usuario)
                                    .FirstOrDefaultAsync(s => s.UsuarioId == usuarioId);

        public async Task<IEnumerable<Socio>> GetActivosAsync()
            => await _context.Socios
            .Include(s => s.Usuario)
            .Where(s => s.EstadoSocio == "Activo").ToListAsync();

        public async Task<IEnumerable<Socio>> GetByEstadoAsync(string estado)
            => await _context.Socios
                .Include(s => s.Usuario)
                .Where(s => s.EstadoSocio == estado)
                .ToListAsync();

        public Task<IEnumerable<Socio>> GetByPlanIdAsync(Guid planId)
        {
            throw new NotImplementedException();
        }

        public async Task<Socio?> GetByUserIdAsync(Guid userId)
        {
            var socio = await _context.Socios
                .Include(s => s.Usuario)
                .Where(s => s.UsuarioId == userId)
                .FirstOrDefaultAsync();

            return socio;
        }

        public async Task<IEnumerable<Socio>> GetAllAsync()
        {
            return await _context.Socios
                .Include(s => s.Usuario)
                .ThenInclude(u => u.Membresias)
                .ToListAsync();
        }
    }

}
