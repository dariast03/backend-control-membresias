using Aplicacion.DTOs.Plan;
using AutoMapper;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Planes
{
    public class ListarPlanesUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ListarPlanesUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PlanResponseDTO>> Ejecutar()
        {
            var planes = await _unitOfWork.MembresiaPlan.GetAllAsync();
            return _mapper.Map<IEnumerable<PlanResponseDTO>>(planes);
        }
    }
}
