using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTOs.Membresia
{
    public class MembresiaCreateDTO
    {
        public Guid UsuarioId { get; set; }
        public Guid PlanId { get; set; }
        public string MetodoPago { get; set; } = string.Empty;

    }
}

