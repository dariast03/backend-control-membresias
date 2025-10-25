using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTOs.Socio
{
    public class SocioCreateDTO
    {
        public Guid UsuarioId { get; set; }
        public string CedulaIdentidad { get; set; } = string.Empty;
        public string Profesion { get; set; } = string.Empty;
        public bool AfiliadoOtroColegio { get; set; }
    }
}

