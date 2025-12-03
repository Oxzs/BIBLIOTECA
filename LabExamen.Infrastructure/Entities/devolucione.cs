using System;
using System.Collections.Generic;

namespace LabExamen.Infrastructure.Entities;

public partial class devolucione
{
    public int id_devolucion { get; set; }

    public int id_prestamo { get; set; }

    public DateOnly fecha_devolucion { get; set; }

    public decimal? multa { get; set; }

    public virtual prestamo id_prestamoNavigation { get; set; } = null!;
}
