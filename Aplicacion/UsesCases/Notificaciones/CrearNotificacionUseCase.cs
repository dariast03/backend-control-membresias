using Dominio.Entities;
using Dominio.Interfaces;
using System;

namespace Aplicacion.UseCases.Notificaciones
{
    public class CrearNotificacionUseCase
    {
        private readonly IUnitOfWork _unitOfWork;

        public CrearNotificacionUseCase(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Ejecutar(Guid usuarioId, string titulo, string mensaje, string tipo)
        {
            var notificacion = new Dominio.Entities.Notificaciones
            {
                UsuarioId = usuarioId,
                Titulo = titulo,
                Mensaje = mensaje,
                Tipo = tipo,
                FechaCreacion = DateTime.UtcNow,
                Leida = false
            };

            await _unitOfWork.Notificaciones.AddAsync(notificacion);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
