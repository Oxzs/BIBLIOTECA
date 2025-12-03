using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using LabExamen.Application.Ports.Output;
using LabExamen.Application.DTOs;
using labexamen.Auth;

namespace labexamen.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IEmpleadoRepository _empleadoRepo;
    private readonly JwtSettings _jwtSettings;

    public AuthController(IEmpleadoRepository empleadoRepo, IOptions<JwtSettings> jwtOptions)
    {
        _empleadoRepo = empleadoRepo;
        _jwtSettings = jwtOptions.Value;
    }

    [HttpPost("/auth/login")]
    public async Task<IActionResult> Login([FromBody] EmpleadoAuthDto payload)
    {
        if (payload == null || string.IsNullOrWhiteSpace(payload.UsuarioSistema))
            return BadRequest();

        var auth = await _empleadoRepo.GetAuthByUsuarioSistemaAsync(payload.UsuarioSistema);
        if (auth == null)
            return Unauthorized();

        // Simple password check (for demo only)
        if (!string.IsNullOrEmpty(auth.Contrasena) && auth.Contrasena != payload.Contrasena)
            return Unauthorized();

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_jwtSettings.SecretKey ?? string.Empty);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.Name, auth.UsuarioSistema),
                new Claim("EmpleadoId", auth.Id.ToString())
            }),
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryMinutes),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        var tokenString = tokenHandler.WriteToken(token);

        return Ok(new { token = tokenString });
    }
}
