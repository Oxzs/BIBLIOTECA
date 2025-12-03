using System;
using System.Collections.Generic;

namespace LabExamen.Infrastructure.Entities;

public partial class autore
{
    public int id_autor { get; set; }

    public string nombre { get; set; } = null!;

    public string? nacionalidad { get; set; }

    public virtual ICollection<libro> libros { get; set; } = new List<libro>();
}
