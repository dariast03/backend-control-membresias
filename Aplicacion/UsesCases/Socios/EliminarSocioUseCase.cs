using Dominio.Interfaces;

namespace Aplicacion.UseCases.Socios
{
    public class EliminarSocioUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public EliminarSocioUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Ejecutar(Guid socioId)
        {
            var socio = await _unitOfWork.Socios.GetByIdAsync(socioId)
                        ?? throw new Exception("Socio no encontrado.");

            _unitOfWork.Socios.Remove(socio);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
