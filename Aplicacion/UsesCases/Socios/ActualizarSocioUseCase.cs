using Dominio.Interfaces;
using Dominio.Entities;

namespace Aplicacion.UseCases.Socios
{
    public class ActualizarSocioUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ActualizarSocioUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Ejecutar(Socio socioActualizado)
        {
            var socio = await _unitOfWork.Socios.GetByIdAsync(socioActualizado.Id)
                        ?? throw new Exception("Socio no encontrado.");

            socio.CedulaIdentidad = socioActualizado.CedulaIdentidad;
            socio.Profesion = socioActualizado.Profesion;
            socio.EstadoSocio = socioActualizado.EstadoSocio;

            _unitOfWork.Socios.Update(socio);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
