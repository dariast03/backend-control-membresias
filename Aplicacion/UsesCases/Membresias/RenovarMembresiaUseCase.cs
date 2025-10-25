using Dominio.Interfaces;
using System.Threading.Tasks;

namespace Aplicacion.UseCases.Membresias
{
    public class RenovarMembresiaUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public RenovarMembresiaUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Ejecutar(Guid membresiaId)
        {
            var membresia = await _unitOfWork.Membresia.GetByIdAsync(membresiaId)
                             ?? throw new Exception("Membresía no encontrada.");

            membresia.Estado = "PendienteRenovacion";
            _unitOfWork.Membresia.Update(membresia);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}
