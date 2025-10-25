using Dominio.Interfaces;

namespace Aplicacion.UseCases.Membresias
{
    public class AprobarRenovacionUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AprobarRenovacionUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Ejecutar(Guid membresiaId, bool aprobada)
        {
            var membresia = await _unitOfWork.Membresia.GetByIdAsync(membresiaId)
                             ?? throw new Exception("Membresía no encontrada.");

            membresia.Estado = aprobada ? "Activa" : "Rechazada";
            _unitOfWork.Membresia.Update(membresia);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
