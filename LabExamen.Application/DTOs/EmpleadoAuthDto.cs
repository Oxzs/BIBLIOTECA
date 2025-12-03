namespace LabExamen.Application.DTOs;

public class EmpleadoAuthDto
{
    public int Id { get; set; }
    public string UsuarioSistema { get; set; } = null!;
    public string Contrasena { get; set; } = null!;
}
