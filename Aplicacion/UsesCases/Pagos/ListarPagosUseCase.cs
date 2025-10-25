using Aplicacion.DTOs.Pago;
using AutoMapper;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Pagos
{
    public class ListarPagosUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ListarPagosUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PagoResponseDTO>> Ejecutar()
        {
            var pagos = await _unitOfWork.Pagos.GetAllAsync();
            return _mapper.Map<IEnumerable<PagoResponseDTO>>(pagos);
        }
    }
}
