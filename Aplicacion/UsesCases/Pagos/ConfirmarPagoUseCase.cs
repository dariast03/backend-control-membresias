using Dominio.Interfaces;

namespace Aplicacion.UseCases.Pagos
{
    public class ConfirmarPagoUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ConfirmarPagoUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Ejecutar(Guid pagoId)
        {
            var pago = await _unitOfWork.Pagos.GetByIdAsync(pagoId)
                        ?? throw new Exception("Pago no encontrado.");

            pago.Estado = "Confirmado";
            _unitOfWork.Pagos.Update(pago);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
