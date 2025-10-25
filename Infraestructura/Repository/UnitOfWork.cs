using Dominio.Interfaces;
using Infraestructura.Data;
using Infraestructura.Repository;


namespace Infraestructura.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public IUserRepositorio Usuarios { get; }
        public ISocioRepository Socios { get; }
        public IRoleRepository Roles { get; }
        public IMembresiaPlanRepository MembresiaPlan { get; }
        public IMembresiaRepository Membresia { get; }
        public IPagosRepository Pagos { get; }
        public INotificacionesRepository Notificaciones { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Usuarios = new UserRepository(context);
            Socios = new SocioRepository(context);
            Roles = new RolRepository(context);
            MembresiaPlan = new MembresiaPlanRepository(context);
            Membresia = new MembresiaRepository(context);
            Pagos = new PagosRepository(context);
            Notificaciones = new NotificacionesRepository(context);
        }

        public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
        public void Dispose() => _context.Dispose();
    }
}
