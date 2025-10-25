using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface INotificacionesRepository : IGenericRepositorio<Notificaciones>
    {
        Task<IEnumerable<Notificaciones>> GetByUsuarioAsync(Guid usuarioId);
        Task<IEnumerable<Notificaciones>> GetNoLeidasAsync(Guid usuarioId);
        Task MarkAsReadAsync(Guid notificationId);
    }
}
