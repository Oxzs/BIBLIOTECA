using System;
using System.Collections.Generic;

namespace LabExamen.Infrastructure.Entities;

public partial class libro
{
    public int id_libro { get; set; }

    public string titulo { get; set; } = null!;

    public string? isbn { get; set; }

    public int id_autor { get; set; }

    public int id_categoria { get; set; }

    public int? anio_publicacion { get; set; }

    public int stock_total { get; set; }

    public int stock_disponible { get; set; }

    public virtual autore id_autorNavigation { get; set; } = null!;

    public virtual categoria id_categoriaNavigation { get; set; } = null!;

    public virtual ICollection<prestamo> prestamos { get; set; } = new List<prestamo>();
}
