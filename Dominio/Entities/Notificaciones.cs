using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Dominio.Entities
{
    public class Notificaciones
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UsuarioId { get; set; }
        public User Usuario { get; set; } = null!;

        public string Titulo { get; set; } = null!;
        public string Mensaje { get; set; } = null!;
        public string Tipo { get; set; } = "Sistema"; // "Pago", "Renovación", "Mensajes administrativos".
        public bool Leida { get; set; } = false;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}
