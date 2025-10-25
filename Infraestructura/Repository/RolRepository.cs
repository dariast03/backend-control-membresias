using Dominio.Interfaces;
using Infraestructura.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entities;

namespace Infraestructura.Repository
{
    public class RolRepository : GenericRepository<Rol>, IRoleRepository
    {
        public RolRepository(AppDbContext context) : base(context) { }

        public async Task<Rol?> GetByNombreAsync(string nombre)
            => await _context.Roles.FirstOrDefaultAsync(r => r.Nombre == nombre);
    }
}
