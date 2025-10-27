public class SocioCreateDTO
{
    public Guid UserId { get; set; }               // usuario existente
    public string Profesion { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public Guid MembresiaPlanId { get; set; }      // plan elegido (Mensual / Anual)
}
