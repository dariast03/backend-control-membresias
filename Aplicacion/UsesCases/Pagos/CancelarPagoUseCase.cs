using Dominio.Interfaces;

namespace Aplicacion.UseCases.Pagos
{
    public class CancelarPagoUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CancelarPagoUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Ejecutar(Guid pagoId)
        {
            var pago = await _unitOfWork.Pagos.GetByIdAsync(pagoId)
                        ?? throw new Exception("Pago no encontrado.");

            pago.Estado = "Cancelado";
            _unitOfWork.Pagos.Update(pago);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
