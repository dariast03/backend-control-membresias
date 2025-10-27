using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTOs.Membresia
{
    public class MembresiaResponseDTO
    {
        public Guid Id { get; set; }
        public string PlanNombre { get; set; } = string.Empty;
        public Guid UsuarioId { get; set; }

        public string UsuarioNombre { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string Estado { get; set; } = string.Empty;
        public decimal Monto { get; set; }
    }
}

