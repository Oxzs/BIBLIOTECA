using System;
using System.Collections.Generic;

namespace LabExamen.Infrastructure.Entities;

public partial class usuario
{
    public int id_usuario { get; set; }

    public string nombre { get; set; } = null!;

    public string apellido { get; set; } = null!;

    public string dni { get; set; } = null!;

    public string? telefono { get; set; }

    public string? email { get; set; }

    public string? direccion { get; set; }

    public DateOnly? fecha_registro { get; set; }

    public virtual ICollection<prestamo> prestamos { get; set; } = new List<prestamo>();
}
