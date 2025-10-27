using Dominio.Entities;

public class Socio
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public User Usuario { get; set; } = null!;

    public string CedulaIdentidad { get; set; } = string.Empty;
    public string Profesion { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string EstadoSocio { get; set; } = "Activo";
    public DateTime FechaAfiliacion { get; set; } = DateTime.Now;

    public ICollection<Membresia> Membresias { get; set; } = new List<Membresia>();
}