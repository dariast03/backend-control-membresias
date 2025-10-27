using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTOs.Socio
{
    public class SocioResponseDTO
    {
        public Guid Id { get; set; }
        public string Nombres { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string CedulaIdentidad { get; set; } = string.Empty;
        public string Profesion { get; set; } = string.Empty;
        public string EstadoSocio { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; }
        public DateTime? FechaVencimiento { get; set; }
    }
}
