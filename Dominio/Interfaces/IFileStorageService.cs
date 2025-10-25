using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace Dominio.Interfaces
{
    public interface IFileStorageService
    {
        Task<string> UploadProfileImageAsync(IFormFile file, Guid userId);
        Task<bool> DeleteProfileImageAsync(string fileUrl);
    }
}

