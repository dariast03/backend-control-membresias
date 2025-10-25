using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Pagos
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UsuarioId { get; set; }
        public User Usuario { get; set; } = null!;

        public Guid MembresiaId { get; set; }
        public Membresia Membresia { get; set; } = null!;

        public decimal Monto { get; set; }
        public string Metodo { get; set; } = null!; // "Transferencia", "QR", etc.
        public string Estado { get; set; } = "Pendiente"; // "Pendiente", "Confirmado", "Cancelado"
        public string? Referencia { get; set; }
        public DateTime FechaPago { get; set; } = DateTime.Now;
    }
}
