using Aplicacion.DTOs.Plan;
using AutoMapper;
using Dominio.Entities;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Planes
{
    public class CrearPlanUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CrearPlanUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<PlanResponseDTO> Ejecutar(PlanCreateDTO dto)
        {
            var plan = _mapper.Map<MembresiaPlan>(dto);
            await _unitOfWork.MembresiaPlan.AddAsync(plan);
            await _unitOfWork.SaveChangesAsync();
            return _mapper.Map<PlanResponseDTO>(plan);
        }
    }
}
