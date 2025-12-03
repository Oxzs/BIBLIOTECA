using System;
using System.Collections.Generic;

namespace LabExamen.Infrastructure.Entities;

public partial class empleado
{
    public int id_empleado { get; set; }

    public string nombre { get; set; } = null!;

    public string apellido { get; set; } = null!;

    public string? cargo { get; set; }

    public string usuario_sistema { get; set; } = null!;

    public string contrasena { get; set; } = null!;
}
