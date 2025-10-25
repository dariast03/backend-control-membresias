using Dominio.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace Infraestructura.Servicios
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string _uploadPath;

        public FileStorageService(IHostEnvironment env) 
        {
            // 1. Usa ContentRootPath (la raíz del proyecto)
            var contentRootPath = env.ContentRootPath;

            // 2. Define la carpeta "uploads" DENTRO DEL PROYECTO
            // Crearías la ruta: C:\proyectos\App\uploads
            // (Asumiendo que App es el ContentRootPath)
            _uploadPath = Path.Combine(contentRootPath, "uploads");

            if (!Directory.Exists(_uploadPath))
                Directory.CreateDirectory(_uploadPath);
        }

        public async Task<string> UploadProfileImageAsync(IFormFile file, Guid userId)
        {
            var fileName = $"{userId}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(_uploadPath, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/uploads/{fileName}";
        }

        public async Task<bool> DeleteProfileImageAsync(string fileUrl)
        {
            var filePath = Path.Combine(_uploadPath, Path.GetFileName(fileUrl));
            if (File.Exists(filePath))
            {
                await Task.Run(() => File.Delete(filePath));
                return true;
            }
            return false;
        }
    }
}
