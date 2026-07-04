using System;
using System.Collections.Generic;

namespace Veterinaria.Models;

public partial class Servicio
{
    public int IdServicio { get; set; }

    public string NombreServicio { get; set; } = null!;

    public decimal? Precio { get; set; }

    public int? DuracionMinutos { get; set; }

    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();
}
