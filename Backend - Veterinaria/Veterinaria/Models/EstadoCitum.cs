using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class EstadoCitum
{
    public int IdEstado { get; set; }

    public string NombreEstado { get; set; } = null!;

    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();
}
