using Aplicacion.DTOs.Pago;
using AutoMapper;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Pagos
{
    public class VerHistorialPagosUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public VerHistorialPagosUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PagoResponseDTO>> Ejecutar(Guid usuarioId)
        {
            var pagos = await _unitOfWork.Pagos.GetByUsuarioAsync(usuarioId);
            return _mapper.Map<IEnumerable<PagoResponseDTO>>(pagos);
        }
    }
}
