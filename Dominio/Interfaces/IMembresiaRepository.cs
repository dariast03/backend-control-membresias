using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IMembresiaRepository : IGenericRepositorio<Membresia>
    {
        Task<IEnumerable<Membresia>> GetByUsuarioAsync(Guid usuarioId);
        Task<Membresia?> GetActivaByUsuarioAsync(Guid usuarioId);
        Task<IEnumerable<Membresia>> GetPendientesAprobacionAsync();
        Task<IEnumerable<Membresia>> GetExpiringWithinDaysAsync(int days); // para notificaciones
        Task<int> CountActiveAsync();
        Task<int> CountInactiveAsync();
    }
}
