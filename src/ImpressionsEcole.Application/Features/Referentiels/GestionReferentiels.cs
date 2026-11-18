using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Application.Abstractions.Messaging;
using ImpressionsEcole.Application.Common;
using ImpressionsEcole.Domain.Common;
using ImpressionsEcole.Domain.Referentiels;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Application.Features.Referentiels;

// ---------- Vue complète pour l'écran d'administration (actifs et inactifs) ----------
public sealed record ClasseAdmin(Guid Id, string Nom, string AnneeScolaire, bool Active);
public sealed record NiveauAdmin(Guid Id, string Nom, IReadOnlyList<ClasseAdmin> Classes);
public sealed record MatiereAdmin(Guid Id, string Nom, bool Active);
public sealed record SectionAdmin(Guid Id, string Nom, IReadOnlyList<NiveauAdmin> Niveaux, IReadOnlyList<MatiereAdmin> Matieres);

public sealed record ListerReferentiels : IQuery<IReadOnlyList<SectionAdmin>>;

internal sealed class ListerReferentielsHandler(IAppDbContext db, ICurrentUser me)
    : IQueryHandler<ListerReferentiels, IReadOnlyList<SectionAdmin>>
{
    public async Task<IReadOnlyList<SectionAdmin>> Handle(ListerReferentiels q, CancellationToken ct)
    {
        Garde.Imprimeur(me);
        var sections = await db.Sections.AsNoTracking().OrderBy(s => s.Ordre).ToListAsync(ct);
        var niveaux = await db.Niveaux.AsNoTracking().OrderBy(n => n.Ordre).ToListAsync(ct);
        var classes = await db.Classes.AsNoTracking().OrderBy(c => c.Nom).ToListAsync(ct);
        var matieres = await db.Matieres.AsNoTracking().OrderBy(m => m.Nom).ToListAsync(ct);

        return sections.Select(s => new SectionAdmin(s.Id, s.Nom,
            niveaux.Where(n => n.SectionId == s.Id).Select(n => new NiveauAdmin(n.Id, n.Nom,
                classes.Where(c => c.NiveauId == n.Id).Select(c => new ClasseAdmin(c.Id, c.Nom, c.AnneeScolaire, c.Active)).ToList())).ToList(),
            matieres.Where(m => m.SectionId == s.Id).Select(m => new MatiereAdmin(m.Id, m.Nom, m.Active)).ToList())).ToList();
    }
}

// ---------- Ajouts ----------
/// <summary>Ex. une deuxième salle « CE1 B » pour le niveau CE1.</summary>
public sealed record AjouterClasse(Guid NiveauId, string Nom) : ICommand<Guid>;
public sealed record AjouterMatiere(Guid SectionId, string Nom) : ICommand<Guid>;
public sealed record AjouterNiveau(Guid SectionId, string Nom, int Ordre) : ICommand<Guid>;

// ---------- Activation (jamais de suppression : les demandes passées y font référence) ----------
public enum TypeReferentiel { Classe, Matiere }
public sealed record ChangerActivationReferentiel(TypeReferentiel Type, Guid Id, bool Active) : ICommand<bool>;

internal sealed class GestionReferentielsHandler(IAppDbContext db, ICurrentUser me, IClock clock)
    : ICommandHandler<AjouterClasse, Guid>, ICommandHandler<AjouterMatiere, Guid>,
      ICommandHandler<AjouterNiveau, Guid>, ICommandHandler<ChangerActivationReferentiel, bool>
{
    public async Task<Guid> Handle(AjouterClasse cmd, CancellationToken ct)
    {
        Garde.Imprimeur(me);
        Obligatoire(cmd.Nom);
        if (!await db.Niveaux.AnyAsync(n => n.Id == cmd.NiveauId, ct)) throw new NotFoundException("Niveau introuvable.");
        var annee = Calendrier.AnneeScolaire(clock.Maintenant);
        var nom = cmd.Nom.Trim();
        if (await db.Classes.AnyAsync(c => c.NiveauId == cmd.NiveauId && c.Nom == nom && c.AnneeScolaire == annee, ct))
            throw new DomainException("Cette classe existe déjà pour cette année.");
        var classe = new Classe(cmd.NiveauId, nom, annee);
        db.Classes.Add(classe);
        await db.SaveChangesAsync(ct);
        return classe.Id;
    }

    public async Task<Guid> Handle(AjouterMatiere cmd, CancellationToken ct)
    {
        Garde.Imprimeur(me);
        Obligatoire(cmd.Nom);
        if (!await db.Sections.AnyAsync(s => s.Id == cmd.SectionId, ct)) throw new NotFoundException("Section introuvable.");
        var nom = cmd.Nom.Trim();
        if (await db.Matieres.AnyAsync(m => m.SectionId == cmd.SectionId && m.Nom == nom, ct))
            throw new DomainException("Cette matière existe déjà.");
        var matiere = new Matiere(cmd.SectionId, nom);
        db.Matieres.Add(matiere);
        await db.SaveChangesAsync(ct);
        return matiere.Id;
    }

    public async Task<Guid> Handle(AjouterNiveau cmd, CancellationToken ct)
    {
        Garde.Imprimeur(me);
        Obligatoire(cmd.Nom);
        if (!await db.Sections.AnyAsync(s => s.Id == cmd.SectionId, ct)) throw new NotFoundException("Section introuvable.");
        var nom = cmd.Nom.Trim();
        if (await db.Niveaux.AnyAsync(n => n.SectionId == cmd.SectionId && n.Nom == nom, ct))
            throw new DomainException("Ce niveau existe déjà.");
        var niveau = new Niveau(cmd.SectionId, nom, cmd.Ordre);
        db.Niveaux.Add(niveau);
        db.Classes.Add(new Classe(niveau.Id, nom, Calendrier.AnneeScolaire(clock.Maintenant)));
        await db.SaveChangesAsync(ct);
        return niveau.Id;
    }

    public async Task<bool> Handle(ChangerActivationReferentiel cmd, CancellationToken ct)
    {
        Garde.Imprimeur(me);
        switch (cmd.Type)
        {
            case TypeReferentiel.Classe:
                var c = await db.Classes.FirstOrDefaultAsync(x => x.Id == cmd.Id, ct) ?? throw new NotFoundException("Classe introuvable.");
                if (cmd.Active) c.Reactiver(); else c.Desactiver();
                break;
            case TypeReferentiel.Matiere:
                var m = await db.Matieres.FirstOrDefaultAsync(x => x.Id == cmd.Id, ct) ?? throw new NotFoundException("Matière introuvable.");
                if (cmd.Active) m.Reactiver(); else m.Desactiver();
                break;
        }
        await db.SaveChangesAsync(ct);
        return true;
    }

    private static void Obligatoire(string nom)
    {
        if (string.IsNullOrWhiteSpace(nom)) throw new DomainException("Le nom est obligatoire.");
    }
}
