using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace labexamen.Auth;

public class JwtSettings
{
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
    public int ExpiryMinutes { get; set; }
}

public static class JwtSetup
{
    public static IServiceCollection AddJwtSetup(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("JwtSettings");
        var settings = jwtSection.Get<JwtSettings>() ?? new JwtSettings();
        services.Configure<JwtSettings>(jwtSection);

        // Si no hay SecretKey configurada, evitar configurar JwtBearer para no lanzar NullReferenceException
        if (string.IsNullOrWhiteSpace(settings.SecretKey))
        {
            // No hay configuración de JWT completa; devolvemos services sin agregar JwtBearer.
            return services;
        }

        var key = Encoding.UTF8.GetBytes(settings.SecretKey);

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = "Bearer";
            options.DefaultChallengeScheme = "Bearer";
        }).AddJwtBearer("Bearer", options =>
        {
            options.RequireHttpsMetadata = false;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = settings.Issuer,
                ValidAudience = settings.Audience,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ClockSkew = TimeSpan.Zero
            };
        });

        return services;
    }
}
