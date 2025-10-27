using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entities;

namespace Dominio.Interfaces
{
    public interface ISocioRepository : IGenericRepositorio<Socio>
    {
        Task<Socio?> GetByUsuarioIdAsync(Guid usuarioId);
        Task<IEnumerable<Socio>> GetActivosAsync();
        Task<IEnumerable<Socio>> GetByEstadoAsync(string estado);

        Task<IEnumerable<Socio>> GetByPlanIdAsync(Guid planId);

        Task<Socio?> GetByUserIdAsync(Guid userId);
    }
}
