using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class VacunaMascotum
{
    public int IdVacunaMascota { get; set; }

    public int Mascota { get; set; }

    public int Vacuna { get; set; }

    public DateOnly FechaAplicacion { get; set; }

    public DateOnly? ProximaDosis { get; set; }

    public virtual Mascotum MascotaNavigation { get; set; } = null!;

    public virtual Vacuna VacunaNavigation { get; set; } = null!;
}
