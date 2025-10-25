using Dominio.Interfaces;

namespace Aplicacion.UseCases.Socios
{
    public class CambiarEstadoSocioUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CambiarEstadoSocioUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Ejecutar(Guid socioId, string nuevoEstado)
        {
            var socio = await _unitOfWork.Socios.GetByIdAsync(socioId)
                        ?? throw new Exception("Socio no encontrado.");

            socio.EstadoSocio = nuevoEstado;
            _unitOfWork.Socios.Update(socio);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
