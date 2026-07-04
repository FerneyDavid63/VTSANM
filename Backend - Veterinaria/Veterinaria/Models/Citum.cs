using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Citum
{
    public int IdCita { get; set; }

    public DateTime FechaHora { get; set; }

    public int Mascota { get; set; }

    public int Veterinario { get; set; }

    public int Servicio { get; set; }

    public int Estado { get; set; }

    public string? Observaciones { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual ICollection<DetalleHistoriaClinica> DetalleHistoriaClinicas { get; set; } = new List<DetalleHistoriaClinica>();

    public virtual EstadoCitum EstadoNavigation { get; set; } = null!;

    public virtual Mascotum MascotaNavigation { get; set; } = null!;

    public virtual Servicio ServicioNavigation { get; set; } = null!;

    public virtual Veterinario VeterinarioNavigation { get; set; } = null!;
}
