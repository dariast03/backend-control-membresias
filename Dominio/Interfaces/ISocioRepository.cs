using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface ISocioRepository : IGenericRepositorio<Socio>
    {
        Task<Socio?> GetByUsuarioIdAsync(Guid usuarioId);
        Task<IEnumerable<Socio>> GetActivosAsync();
        Task<IEnumerable<Socio>> GetByEstadoAsync(string estado);
    }
}
    