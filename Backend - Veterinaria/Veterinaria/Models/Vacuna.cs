using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Vacuna
{
    public int IdVacuna { get; set; }

    public string NombreVacuna { get; set; } = null!;

    public virtual ICollection<VacunaMascotum> VacunaMascota { get; set; } = new List<VacunaMascotum>();
}
