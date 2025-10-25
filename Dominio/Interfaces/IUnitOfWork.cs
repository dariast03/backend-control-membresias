using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepositorio Usuarios { get; }
        ISocioRepository Socios { get; }
        IRoleRepository Roles { get; }
        IMembresiaPlanRepository MembresiaPlan { get; }
        IMembresiaRepository Membresia { get; }
        IPagosRepository Pagos { get; }
        INotificacionesRepository Notificaciones { get; }

        Task<int> SaveChangesAsync();
    }
}
