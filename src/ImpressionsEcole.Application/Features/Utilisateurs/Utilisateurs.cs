using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Application.Common;
using ImpressionsEcole.Domain.Common;
using ImpressionsEcole.Domain.Utilisateurs;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Application.Features.Utilisateurs;

public sealed record AffectationDto(Guid ClasseId, Guid? MatiereId);

public sealed record UtilisateurDto(
    Guid Id, string Nom, string Telephone, Role Role, bool Actif, bool PinDefini,
    DateTimeOffset? DerniereConnexion, IReadOnlyList<AffectationDto> Affectations);

// ---------- Lister ----------
public sealed record ListerUtilisateurs : IQuery<IReadOnlyList<UtilisateurDto>>;

internal sealed class ListerUtilisateursHandler(IAppDbContext db, ICurrentUser me)
    : IQueryHandler<ListerUtilisateurs, IReadOnlyList<UtilisateurDto>>
{
    public async Task<IReadOnlyList<UtilisateurDto>> Handle(ListerUtilisateurs q, CancellationToken ct)
    {
        Garde.Imprimeur(me);
        var users = await db.Utilisateurs.AsNoTracking().OrderBy(u => u.Nom).ToListAsync(ct);
        return users.Select(u => new UtilisateurDto(
            u.Id, u.Nom, u.Telephone, u.Role, u.Actif, u.PinHash != null, u.DerniereConnexion,
            u.Affectations.Select(a => new AffectationDto(a.ClasseId, a.MatiereId)).ToList())).ToList();
    }
}

// ---------- Créer ----------
public sealed record CreerUtilisateur(string Nom, string Telephone, Role Role, IReadOnlyList<AffectationDto>? Affectations)
    : ICommand<Guid>;

internal sealed class CreerUtilisateurHandler(IAppDbContext db, ICurrentUser me) : ICommandHandler<CreerUtilisateur, Guid>
{
    public async Task<Guid> Handle(CreerUtilisateur cmd, CancellationToken ct)
    {
        Garde.Imprimeur(me);
        var tel = Telephone.Normaliser(cmd.Telephone);
        if (await db.Utilisateurs.AnyAsync(u => u.Telephone == tel, ct))
            throw new DomainException("Ce numéro est déjà utilisé.");
        if (string.IsNullOrWhiteSpace(cmd.Nom)) throw new DomainException("Le nom est obligatoire.");

        var user = new Utilisateur(cmd.Nom, tel, cmd.Role);
        if (cmd.Affectations is { Count: > 0 } a)
        {
            await Verifications.AffectationsValides(db, a, ct);
            user.RemplacerAffectations(a.Select(x => (x.ClasseId, x.MatiereId)));
        }
        db.Utilisateurs.Add(user);
        await db.SaveChangesAsync(ct);
        return user.Id;
    }
}

// ---------- Modifier (nom, rôle d'affichage exclu, affectations) ----------
public sealed record ModifierUtilisateur(Guid Id, string Nom, IReadOnlyList<AffectationDto> Affectations) : ICommand<bool>;

internal sealed class ModifierUtilisateurHandler(IAppDbContext db, ICurrentUser me) : ICommandHandler<ModifierUtilisateur, bool>
{
    public async Task<bool> Handle(ModifierUtilisateur cmd, CancellationToken ct)
    {
        Garde.Imprimeur(me);
        var user = await db.Utilisateurs.FirstOrDefaultAsync(u => u.Id == cmd.Id, ct)
                   ?? throw new NotFoundException("Utilisateur introuvable.");
        await Verifications.AffectationsValides(db, cmd.Affectations, ct);
        user.Renommer(cmd.Nom);
        user.RemplacerAffectations(cmd.Affectations.Select(x => (x.ClasseId, x.MatiereId)));
        await db.SaveChangesAsync(ct);
        return true;
    }
}

// ---------- PIN oublié, activation ----------
public sealed record ReinitialiserPin(Guid Id) : ICommand<bool>;
public sealed record ChangerActivation(Guid Id, bool Actif) : ICommand<bool>;

internal sealed class GestionCompteHandler(IAppDbContext db, ICurrentUser me)
    : ICommandHandler<ReinitialiserPin, bool>, ICommandHandler<ChangerActivation, bool>
{
    public async Task<bool> Handle(ReinitialiserPin cmd, CancellationToken ct)
    {
        var user = await Charger(cmd.Id, ct);
        user.ReinitialiserPin(); // le prochain PIN saisi à la connexion devient le nouveau
        await db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> Handle(ChangerActivation cmd, CancellationToken ct)
    {
        var user = await Charger(cmd.Id, ct);
        if (user.Id == me.Id && !cmd.Actif) throw new DomainException("Vous ne pouvez pas désactiver votre propre compte.");
        if (cmd.Actif) user.Reactiver(); else user.Desactiver();
        await db.SaveChangesAsync(ct);
        return true;
    }

    private async Task<Utilisateur> Charger(Guid id, CancellationToken ct)
    {
        Garde.Imprimeur(me);
        return await db.Utilisateurs.FirstOrDefaultAsync(u => u.Id == id, ct)
               ?? throw new NotFoundException("Utilisateur introuvable.");
    }
}

internal static class Verifications
{
    public static async Task AffectationsValides(IAppDbContext db, IReadOnlyList<AffectationDto> a, CancellationToken ct)
    {
        var classes = a.Select(x => x.ClasseId).Distinct().ToList();
        if (await db.Classes.CountAsync(c => classes.Contains(c.Id), ct) != classes.Count)
            throw new DomainException("Une classe d'affectation n'existe pas.");
        var matieres = a.Where(x => x.MatiereId != null).Select(x => x.MatiereId!.Value).Distinct().ToList();
        if (await db.Matieres.CountAsync(m => matieres.Contains(m.Id), ct) != matieres.Count)
            throw new DomainException("Une matière d'affectation n'existe pas.");
    }
}

/// <summary>Format unique +237XXXXXXXXX, pour que la connexion retrouve toujours le compte.</summary>
public static class Telephone
{
    public static string Normaliser(string brut)
    {
        var chiffres = new string(brut.Where(char.IsDigit).ToArray());
        if (chiffres.StartsWith("00")) chiffres = chiffres[2..];
        if (chiffres.Length == 9) chiffres = "237" + chiffres;
        if (chiffres.Length < 9 || chiffres.Length > 15) throw new DomainException("Numéro de téléphone invalide.");
        return "+" + chiffres;
    }
}
