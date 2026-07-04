using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Rol
{
    public int IdRol { get; set; }

    public string NombreRol { get; set; } = null!;

    public virtual ICollection<Persona> PersonaDocPersonas { get; set; } = new List<Persona>();
}
