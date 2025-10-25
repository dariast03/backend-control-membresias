using Aplicacion.DTOs.Plan;
using AutoMapper;
using Dominio.Entities;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Planes
{
    public class ActualizarPlanUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ActualizarPlanUseCase(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task Ejecutar(PlanUpdateDTO dto)
        {
            var plan = await _unitOfWork.MembresiaPlan.GetByIdAsync(dto.Id);
            if (plan == null) throw new Exception("Plan no encontrado.");

            _mapper.Map(dto, plan);
            _unitOfWork.MembresiaPlan.Update(plan);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
