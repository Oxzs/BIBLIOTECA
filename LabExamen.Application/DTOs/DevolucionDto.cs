namespace LabExamen.Application.DTOs;

public class DevolucionDto
{
    public int Id { get; set; }
    public int PrestamoId { get; set; }
    public DateOnly FechaDevolucion { get; set; }
    public decimal? Multa { get; set; }
}
