using System.Security.Claims;
using System.Text;
using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Domain.Utilisateurs;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace ImpressionsEcole.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string Section = "Jwt";
    public string Emetteur { get; set; } = "impressions-ecole";
    /// <summary>Au moins 32 caractères, fournie par variable d'environnement (Jwt__Cle).</summary>
    public string Cle { get; set; } = "";
    /// <summary>Session longue sur téléphone : 30 jours par défaut.</summary>
    public int DureeJours { get; set; } = 30;

    public SymmetricSecurityKey CleSignature() => new(Encoding.UTF8.GetBytes(Cle));
}

internal sealed class JwtTokenService(IOptions<JwtOptions> options, IClock clock) : ITokenService
{
    public string Creer(Utilisateur u)
    {
        var o = options.Value;
        var descriptor = new SecurityTokenDescriptor
        {
            Issuer = o.Emetteur,
            Audience = o.Emetteur,
            Expires = clock.Maintenant.AddDays(o.DureeJours).UtcDateTime,
            Subject = new ClaimsIdentity([
                new Claim(JwtRegisteredClaimNames.Sub, u.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Name, u.Nom),
                new Claim(ClaimTypes.Role, u.Role.ToString())
            ]),
            SigningCredentials = new SigningCredentials(o.CleSignature(), SecurityAlgorithms.HmacSha256)
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }
}
