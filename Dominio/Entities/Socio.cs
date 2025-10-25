using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Socio
    {
        [Key]
        public Guid Id { get; set; }

        // Relación 1:1 con User
        public Guid UsuarioId { get; set; }
        public User Usuario { get; set; } = null!;

        // Datos adicionales
        public string CedulaIdentidad { get; set; } = null!; //null! indica que no es nulo
        public string Profesion { get; set; } = null!;
        public string? Direccion { get; set; }
        public bool? AfiliadoOtroColegio { get; set; }
        public string? NombreOtroColegio { get; set; }//el ? indica que es opcional
        public string? NumeroMatricula { get; set; }

        // Estado del socio
        public string EstadoSocio { get; set; } = "Activo"; // Pendiente, Suspendido, Activo
        public DateTime FechaAfiliacion { get; set; } = DateTime.Now;
    }
}
