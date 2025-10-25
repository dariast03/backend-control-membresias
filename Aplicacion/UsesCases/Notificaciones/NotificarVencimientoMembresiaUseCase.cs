using Dominio.Entities;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Notificaciones
{
    public class NotificarVencimientoMembresiaUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public NotificarVencimientoMembresiaUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Ejecutar()
        {
            var proximas = await _unitOfWork.Membresia.GetAllAsync();
            var hoy = DateTime.UtcNow;

            foreach (var m in proximas.Where(x => x.FechaFin <= hoy.AddDays(7) && x.Estado == "Activa"))
            {
                var notificacion = new Dominio.Entities.Notificaciones
                {
                    UsuarioId = m.UsuarioId,
                    Titulo = "Tu membresía está por vencer",
                    Mensaje = $"Tu membresía vencerá el {m.FechaFin:dd/MM/yyyy}. ¡Renuévala a tiempo!",
                    FechaCreacion = hoy,
                    Leida = false
                };
                await _unitOfWork.Notificaciones.AddAsync(notificacion);
            }
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
