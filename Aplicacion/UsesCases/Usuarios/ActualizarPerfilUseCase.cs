using Dominio.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Aplicacion.UseCases.Usuarios
{
    public class ActualizarPerfilUseCase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorageService _fileStorageService;

        public ActualizarPerfilUseCase(IUnitOfWork unitOfWork, IFileStorageService fileStorageService)
        {
            _unitOfWork = unitOfWork;
            _fileStorageService = fileStorageService;
        }

        public async Task Ejecutar(Guid userId, string nombreCompleto, IFormFile? imagen)
        {
            var user = await _unitOfWork.Usuarios.GetByIdAsync(userId)
                       ?? throw new Exception("Usuario no encontrado.");

            user.Nombres = nombreCompleto;

            if (imagen != null)
                user.ImagenPerfil = await _fileStorageService.UploadProfileImageAsync(imagen, user.Id);

            _unitOfWork.Usuarios.Update(user);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
