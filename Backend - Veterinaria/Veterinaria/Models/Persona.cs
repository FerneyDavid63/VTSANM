using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Persona
{
    public int DocPersona { get; set; }

    public string TipoDoc { get; set; } = null!;

    public string PrimerNombre { get; set; } = null!;

    public string? SegundoNombre { get; set; }

    public string PrimerApellido { get; set; } = null!;

    public string? SegundoApellido { get; set; }

    public string Email { get; set; } = null!;

    public string? Telefono { get; set; }

    public virtual ICollection<Mascotum> Mascota { get; set; } = new List<Mascotum>();

    public virtual Usuario? Usuario { get; set; }

    public virtual Veterinario? Veterinario { get; set; }

    public virtual ICollection<Rol> RolIdRols { get; set; } = new List<Rol>();
}
