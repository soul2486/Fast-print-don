using ImpressionsEcole.Application.Features.Utilisateurs;
using ImpressionsEcole.Domain.Common;
using ImpressionsEcole.Domain.Referentiels;
using ImpressionsEcole.Domain.Utilisateurs;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Infrastructure.Persistence;

/// <summary>Données de départ (cf. CDC §5.3), à ajuster avec le directeur.</summary>
public static class DbSeeder
{
    public static async Task Seed(AppDbContext db, string nomAdmin, string telephoneAdmin, DateTimeOffset maintenant)
    {
        if (await db.Sections.AnyAsync()) return;

        var annee = Calendrier.AnneeScolaire(maintenant);
        var franco = new Section("Francophone", 1);
        var anglo = new Section("Anglophone", 2);
        var relig = new Section("Religieux", 3);
        db.Sections.AddRange(franco, anglo, relig);

        string[] niveauxFr = ["SIL", "CP", "CE1", "CE2", "CM1", "CM2"];
        for (var i = 0; i < niveauxFr.Length; i++) AjouterNiveau(db, franco.Id, niveauxFr[i], i, annee);
        for (var i = 1; i <= 6; i++) AjouterNiveau(db, anglo.Id, $"Class {i}", i, annee);

        foreach (var m in new[] { "Mathématiques", "Français", "Sciences", "Histoire-Géographie", "Anglais" })
            db.Matieres.Add(new Matiere(franco.Id, m));
        foreach (var m in new[] { "Mathematics", "English", "Science", "Social Studies", "French" })
            db.Matieres.Add(new Matiere(anglo.Id, m));
        foreach (var m in new[] { "Arabe", "Tajwid", "Fiqh", "Coran", "Hadith", "Sîrah" })
            db.Matieres.Add(new Matiere(relig.Id, m));

        foreach (var t in new[] { "Épreuve", "Cours", "Fiche d'exercice", "Autre" })
            db.TypesDocument.Add(new TypeDocument(t));

        db.Utilisateurs.Add(new Utilisateur(nomAdmin, Telephone.Normaliser(telephoneAdmin), Role.Imprimeur));
        await db.SaveChangesAsync();
    }

    private static void AjouterNiveau(AppDbContext db, Guid sectionId, string nom, int ordre, string annee)
    {
        var niveau = new Niveau(sectionId, nom, ordre);
        db.Niveaux.Add(niveau);
        db.Classes.Add(new Classe(niveau.Id, nom, annee));
    }
}
