using Aplicacion.DTOs.Membresia;
using AutoMapper;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Membresias
{
    public class ListarMembresiasUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ListarMembresiasUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MembresiaResponseDTO>> Ejecutar()
        {
            var membresias = await _unitOfWork.Membresia.GetAllAsync();
            return _mapper.Map<IEnumerable<MembresiaResponseDTO>>(membresias);
        }
    }
}
