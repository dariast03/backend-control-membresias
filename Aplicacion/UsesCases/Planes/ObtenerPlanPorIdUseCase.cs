using Aplicacion.DTOs.Plan;
using AutoMapper;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Planes
{
    public class ObtenerPlanPorIdUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ObtenerPlanPorIdUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PlanResponseDTO> Ejecutar(Guid planId)
        {
            var plan = await _unitOfWork.MembresiaPlan.GetByIdAsync(planId);
            if (plan == null) throw new Exception("Plan no encontrado.");

            return _mapper.Map<PlanResponseDTO>(plan);
        }
    }
}
