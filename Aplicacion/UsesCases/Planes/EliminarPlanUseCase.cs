using Dominio.Entities;
using Dominio.Interfaces;

namespace Aplicacion.UseCases.Planes
{
    public class EliminarPlanUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public EliminarPlanUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Ejecutar(Guid planId)
        {
            var plan = await _unitOfWork.MembresiaPlan.GetByIdAsync(planId);
            if (plan == null) throw new Exception("Plan no encontrado.");

            _unitOfWork.MembresiaPlan.Remove(plan);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
