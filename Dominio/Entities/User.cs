using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entities;

namespace Dominio.Entities
{
    public class User
    {
        [Key]
        public Guid Id { get; set; }

        // Datos básicos
        public string Nombres { get; set; } = null!;
        public string Apellidos { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string? Telefono { get; set; }  // puede ser null
        public string? ImagenPerfil { get; set; }

        // Estado
        public bool EsActivo { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public DateTime? UltimoAcceso { get; set; }

        // Relaciones
        public Socio? Socio { get; set; }  // 1:1 - puede ser null si no es socio
        public ICollection<UserRole> Roles { get; set; } = new List<UserRole>();
        public ICollection<Membresia> Membresias { get; set; } = new List<Membresia>();
        public ICollection<Pagos> Pagos { get; set; } = new List<Pagos>();
        public ICollection<Notificaciones> Notificaciones { get; set; } = new List<Notificaciones>();

        // Métodos de ayuda (opcional)
        public bool EsAdmin() => Roles.Any(r => r.Role.Nombre == "Admin");
        public bool EsSocio() => Roles.Any(r => r.Role.Nombre == "Socio");
    }
}
