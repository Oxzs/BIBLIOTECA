using System;
using System.Collections.Generic;

namespace LabExamen.Infrastructure.Entities;

public partial class prestamo
{
    public int id_prestamo { get; set; }

    public int id_usuario { get; set; }

    public int id_libro { get; set; }

    public DateOnly? fecha_prestamo { get; set; }

    public DateOnly? fecha_devolucion { get; set; }

    public DateOnly fecha_limite { get; set; }

    public string? estado { get; set; }

    public virtual ICollection<devolucione> devoluciones { get; set; } = new List<devolucione>();

    public virtual libro id_libroNavigation { get; set; } = null!;

    public virtual usuario id_usuarioNavigation { get; set; } = null!;
}
