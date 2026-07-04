using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string UserName { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int PersonaDocPersona { get; set; }

    public string Rol { get; set; } = null!;

    public virtual Persona PersonaDocPersonaNavigation { get; set; } = null!;
}
