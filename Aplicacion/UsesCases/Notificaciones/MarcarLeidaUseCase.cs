using Dominio.Interfaces;

namespace Aplicacion.UseCases.Notificaciones
{
    public class MarcarLeidaUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public MarcarLeidaUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Ejecutar(Guid notificacionId)
        {
            await _unitOfWork.Notificaciones.MarkAsReadAsync(notificacionId);
        }
    }
}
