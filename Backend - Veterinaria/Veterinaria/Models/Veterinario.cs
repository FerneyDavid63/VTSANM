using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Veterinario
{
    public int IdVeterinario { get; set; }

    public int PersonaDocPersona { get; set; }

    public string? Especialidad { get; set; }

    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();

    public virtual ICollection<DetalleHistoriaClinica> DetalleHistoriaClinicas { get; set; } = new List<DetalleHistoriaClinica>();

    public virtual Persona PersonaDocPersonaNavigation { get; set; } = null!;
}
