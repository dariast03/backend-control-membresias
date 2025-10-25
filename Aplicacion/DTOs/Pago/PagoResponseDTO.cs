using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTOs.Pago
{
    public class PagoResponseDTO
    {
        public Guid Id { get; set; }
        public string UsuarioNombre { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime FechaPago { get; set; }
    }
}

