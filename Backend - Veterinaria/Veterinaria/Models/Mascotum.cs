using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Mascotum
{
    public int IdMascota { get; set; }

    public string NombreMascota { get; set; } = null!;

    public string Especie { get; set; } = null!;

    public string? Raza { get; set; }

    public string? Sexo { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public int Dueno { get; set; }

    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();

    public virtual Persona DuenoNavigation { get; set; } = null!;

    public virtual HistoriaClinica? HistoriaClinica { get; set; }

    public virtual ICollection<VacunaMascotum> VacunaMascota { get; set; } = new List<VacunaMascotum>();
}
