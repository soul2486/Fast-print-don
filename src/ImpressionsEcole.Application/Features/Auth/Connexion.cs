using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Application.Features.Auth;

/// <summary>Connexion par téléphone + PIN. Au premier passage, le PIN saisi devient le PIN du compte.</summary>
public sealed record Connexion(string Telephone, string Pin) : ICommand<ConnexionResultat>;

public sealed record ConnexionResultat(string Jeton, string Nom, string Role, bool PremierPin);

internal sealed class ConnexionHandler(IAppDbContext db, IPinHasher hasher, ITokenService tokens, IClock clock)
    : ICommandHandler<Connexion, ConnexionResultat>
{
    public async Task<ConnexionResultat> Handle(Connexion cmd, CancellationToken ct)
    {
        if (cmd.Pin.Length is < 4 or > 6 || !cmd.Pin.All(char.IsDigit))
            throw new UnauthorizedException("Le PIN doit contenir 4 à 6 chiffres.");

        string telephone;
        try { telephone = Utilisateurs.Telephone.Normaliser(cmd.Telephone); }
        catch (Domain.Common.DomainException) { throw new UnauthorizedException(); }

        var user = await db.Utilisateurs.FirstOrDefaultAsync(u => u.Telephone == telephone, ct);
        if (user is null || !user.Actif) throw new UnauthorizedException();

        var premierPin = user.PinHash is null;
        if (premierPin) user.DefinirPin(hasher.Hacher(cmd.Pin));
        else if (!hasher.Verifier(cmd.Pin, user.PinHash!)) throw new UnauthorizedException();

        user.MarquerConnexion(clock.Maintenant);
        await db.SaveChangesAsync(ct);
        return new ConnexionResultat(tokens.Creer(user), user.Nom, user.Role.ToString(), premierPin);
    }
}
