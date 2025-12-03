namespace LabExamen.Application.DTOs;

public class LibroDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = null!;
    public string? Isbn { get; set; }
    public int AutorId { get; set; }
    public int CategoriaId { get; set; }
    public int? AnioPublicacion { get; set; }
    public int StockTotal { get; set; }
    public int StockDisponible { get; set; }
}
