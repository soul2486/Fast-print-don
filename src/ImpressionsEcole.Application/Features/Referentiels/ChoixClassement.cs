using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Application.Abstractions.Messaging;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Application.Features.Referentiels;

/// <summary>
/// Toutes les classes et matières actives. Celles de l'enseignant sont marquées « suggérées »
/// et triées en tête, mais il peut toujours en choisir d'autres.
/// </summary>
public sealed record ChoixClassement : IQuery<ChoixClassementDto>;

public sealed record ClasseChoix(Guid Id, string Nom, string Niveau, string Section, bool Suggeree);
public sealed record MatiereChoix(Guid Id, string Nom, string Section, bool Suggeree);
public sealed record TypeChoix(Guid Id, string Nom);
public sealed record ChoixClassementDto(IReadOnlyList<ClasseChoix> Classes, IReadOnlyList<MatiereChoix> Matieres, IReadOnlyList<TypeChoix> Types);

internal sealed class ChoixClassementHandler(IAppDbContext db, ICurrentUser me)
    : IQueryHandler<ChoixClassement, ChoixClassementDto>
{
    public async Task<ChoixClassementDto> Handle(ChoixClassement q, CancellationToken ct)
    {
        // AsNoTracking obligatoire : EF refuse de projeter un type possédé (Affectation) sans son propriétaire en mode suivi.
        var affectations = await db.Utilisateurs.AsNoTracking().Where(u => u.Id == me.Id)
            .SelectMany(u => u.Affectations).ToListAsync(ct);
        var mesClasses = affectations.Select(a => a.ClasseId).ToHashSet();
        var mesMatieres = affectations.Where(a => a.MatiereId != null).Select(a => a.MatiereId!.Value).ToHashSet();

        var classes = await (
            from c in db.Classes where c.Active
            join n in db.Niveaux on c.NiveauId equals n.Id
            join s in db.Sections on n.SectionId equals s.Id
            orderby s.Ordre, n.Ordre, c.Nom
            select new { c.Id, c.Nom, Niveau = n.Nom, Section = s.Nom }).ToListAsync(ct);

        var matieres = await (
            from m in db.Matieres where m.Active
            join s in db.Sections on m.SectionId equals s.Id
            orderby s.Ordre, m.Nom
            select new { m.Id, m.Nom, Section = s.Nom }).ToListAsync(ct);

        var types = await db.TypesDocument.OrderBy(t => t.Nom).Select(t => new TypeChoix(t.Id, t.Nom)).ToListAsync(ct);

        return new ChoixClassementDto(
            classes.Select(c => new ClasseChoix(c.Id, c.Nom, c.Niveau, c.Section, mesClasses.Contains(c.Id)))
                   .OrderByDescending(c => c.Suggeree).ToList(),
            matieres.Select(m => new MatiereChoix(m.Id, m.Nom, m.Section, mesMatieres.Contains(m.Id)))
                    .OrderByDescending(m => m.Suggeree).ToList(),
            types);
    }
}
