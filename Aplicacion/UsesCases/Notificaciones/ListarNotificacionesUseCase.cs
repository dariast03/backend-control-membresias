using Aplicacion.DTOs.Notificacion;
using AutoMapper;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Notificaciones
{
    public class ListarNotificacionesUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ListarNotificacionesUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<NotificacionResponseDTO>> Ejecutar(Guid usuarioId)
        {
            var notificaciones = await _unitOfWork.Notificaciones.GetByUsuarioAsync(usuarioId);
            return _mapper.Map<IEnumerable<NotificacionResponseDTO>>(notificaciones);
        }
    }
}
