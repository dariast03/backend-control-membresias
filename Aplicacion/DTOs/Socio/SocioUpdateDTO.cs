namespace Aplicacion.DTOs.Socio
{
    public class SocioUpdateDTO
    {
        public Guid Id { get; set; }
        public string CedulaIdentidad { get; set; } = string.Empty;
        public string Profesion { get; set; } = string.Empty;
        public string EstadoSocio { get; set; } = "Activo"; // Activo, Inactivo, Pendiente
    }
}
