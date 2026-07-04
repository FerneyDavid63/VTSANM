public class CitaResponseDTO
{
    public int IdCita { get; set; }

    public DateTime FechaHora { get; set; }

    public string Mascota { get; set; } = "";

    public string Dueño { get; set; } = "";

    public string Veterinario { get; set; } = "";

    public string Servicio { get; set; } = "";

    public string Estado { get; set; } = "";

    public string? Observaciones { get; set; }
}