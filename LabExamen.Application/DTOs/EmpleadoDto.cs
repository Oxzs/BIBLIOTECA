namespace LabExamen.Application.DTOs;

public class EmpleadoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = null!;
    public string Apellido { get; set; } = null!;
    public string? Cargo { get; set; }
    public string UsuarioSistema { get; set; } = null!;
}
