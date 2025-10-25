using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Dominio.Entities
{
    public class MembresiaPlan
    {
        [Key]
        public Guid Id { get; set; }
        public string Nombre { get; set; } = null!; // "Mensual", "Anual"
        public decimal Precio { get; set; }
        public int Duracion { get; set; }
        public string? Descripcion { get; set; }

        public ICollection<Membresia> Membresias { get; set; } = new List<Membresia>();
    }
}
