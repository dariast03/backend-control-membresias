using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Dominio.Entities
{
    public class Membresia
    {
        [Key]
        public Guid Id { get; set; }

        public Guid UsuarioId { get; set; }
        public User Usuario { get; set; } = null!;

        public Guid PlanId { get; set; }
        public MembresiaPlan Plan { get; set; } = null!;

        public DateTime FechaInicio { get; set; } = DateTime.Now;
        public DateTime FechaFin { get; set; } = DateTime.Now.AddMonths(1);
        public DateTime FechaSolicitud { get; set; } = DateTime.Now;

        public string Estado { get; set; } = "Pendiente"; // Pendiente, Activa, Vencida
        public bool Pagado { get; set; } = false;

        public int NumeroRenovaciones { get; set; } = 0;
        public DateTime? UltimaRenovacion { get; set; }

        public ICollection<Pagos> Pagos { get; set; } = new List<Pagos>();
    }
}
