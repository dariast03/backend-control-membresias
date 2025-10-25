using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entities;
using Dominio.Interfaces;

namespace Infraestructura.Repository
{
    public class MembresiaPlanRepository : GenericRepository<MembresiaPlan>, IMembresiaPlanRepository
    {
        public MembresiaPlanRepository(AppDbContext context) : base(context) { }

        public async Task<MembresiaPlan?> GetByNombreAsync(string nombre)
            => await _context.Planes.FirstOrDefaultAsync(p => p.Nombre == nombre);

        public async Task<IEnumerable<MembresiaPlan>> GetAllActiveAsync()
            => await _context.Planes.ToListAsync(); // aquí podrías filtrar solo activos
    }
}
