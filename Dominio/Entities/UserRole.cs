using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class UserRole
    {
        [Key]
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;  
        public Guid RoleId { get; set; }
        public Rol Role { get; set; } = null!;
    }
}
