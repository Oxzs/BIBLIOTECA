using System;
using System.Collections.Generic;

namespace LabExamen.Infrastructure.Entities;

public partial class categoria
{
    public int id_categoria { get; set; }

    public string nombre { get; set; } = null!;

    public virtual ICollection<libro> libros { get; set; } = new List<libro>();
}
