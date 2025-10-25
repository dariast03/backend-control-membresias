using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Rol
    {
        [Key]
        public Guid Id { get; set; }
        public string Nombre { get; set; } = null!;
        public ICollection<UserRole> Usuarios { get; set; } = new List<UserRole>();
    }
}
