using ImpressionsEcole.Domain.Common;
using ImpressionsEcole.Domain.Demandes;

namespace ImpressionsEcole.Domain.Tests;

public sealed class DemandeTests
{
    private static readonly DateTimeOffset Le = new(2026, 11, 18, 8, 0, 0, TimeSpan.FromHours(1));
    private static readonly Guid Auteur = Guid.NewGuid(), Imprimeur = Guid.NewGuid();
    private static readonly Guid CE1 = Guid.NewGuid(), CE2 = Guid.NewGuid();

    private static NouveauFichier Fichier(int pages = 2) =>
        new("epreuve.jpg", "image/jpeg", 120_000, pages, new string('a', 64), 42, "drive-1", null);

    private static Demande Nouvelle(params (Guid, int)[] classes) =>
        Demande.Creer(Auteur, Guid.NewGuid(), Guid.NewGuid(), "Épreuve maths", null, null,
            classes.Length == 0 ? [(CE1, 30)] : classes, [Fichier()], Le);

    [Fact]
    public void Creer_demande_pour_deux_classes_additionne_les_copies()
    {
        var d = Nouvelle((CE1, 30), (CE2, 25));

        Assert.Equal(StatutDemande.Envoye, d.Statut);
        Assert.Equal(55, d.TotalCopies);
        Assert.Equal(110, d.TotalPagesAImprimer); // 2 pages × 55 copies
        Assert.Single(d.Evenements, e => e.Type == TypeEvenement.DemandeCreee);
    }

    [Fact]
    public void Annee_et_trimestre_sont_calcules_a_la_creation()
    {
        var d = Nouvelle();
        Assert.Equal("2026-2027", d.AnneeScolaire);
        Assert.Equal((short)1, d.Trimestre);
    }

    [Fact]
    public void Sans_classe_ou_sans_fichier_la_creation_est_refusee()
    {
        Assert.Throws<DomainException>(() =>
            Demande.Creer(Auteur, Guid.NewGuid(), Guid.NewGuid(), "T", null, null, [], [Fichier()], Le));
        Assert.Throws<DomainException>(() =>
            Demande.Creer(Auteur, Guid.NewGuid(), Guid.NewGuid(), "T", null, null, [(CE1, 10)], [], Le));
    }

    [Fact]
    public void Meme_classe_deux_fois_ou_zero_copie_est_refuse()
    {
        Assert.Throws<DomainException>(() => Nouvelle((CE1, 10), (CE1, 5)));
        Assert.Throws<DomainException>(() => Nouvelle((CE1, 0)));
    }

    [Fact]
    public void Changer_statut_trace_l_ancien_et_le_nouveau()
    {
        var d = Nouvelle();
        d.ChangerStatut(StatutDemande.Pret, Imprimeur, Le.AddHours(1));

        var e = d.Evenements.Last();
        Assert.Equal(TypeEvenement.StatutChange, e.Type);
        Assert.Equal("Envoye", e.AncienneValeur);
        Assert.Equal("Pret", e.NouvelleValeur);
        Assert.Equal(Imprimeur, e.ParUtilisateurId);
    }

    [Fact]
    public void Une_demande_archivee_ne_change_plus()
    {
        var d = Nouvelle();
        d.ChangerStatut(StatutDemande.Archive, Imprimeur, Le);
        Assert.Throws<DomainException>(() => d.ChangerStatut(StatutDemande.Pret, Imprimeur, Le));
    }

    [Fact]
    public void Marquer_vue_ne_fait_rien_si_deja_traitee()
    {
        var d = Nouvelle();
        d.ChangerStatut(StatutDemande.Pret, Imprimeur, Le);
        d.MarquerVue(Imprimeur, Le);
        Assert.Equal(StatutDemande.Pret, d.Statut);
    }

    [Fact]
    public void Corriger_classement_met_a_jour_les_copies_en_place()
    {
        var d = Nouvelle((CE1, 30), (CE2, 25));
        d.CorrigerClassement(d.MatiereId, d.TypeDocumentId, [(CE1, 40)], Imprimeur, Le);

        var seule = Assert.Single(d.Classes);
        Assert.Equal(CE1, seule.ClasseId);
        Assert.Equal(40, seule.NombreCopies);
        Assert.Equal(TypeEvenement.ClassementCorrige, d.Evenements.Last().Type);
    }

    [Fact]
    public void La_mise_en_page_remplace_l_original_dans_le_calcul_des_pages()
    {
        var d = Nouvelle((CE1, 10));
        d.AjouterMiseEnPage(Fichier(pages: 1) with { DriveFileId = "drive-2" }, Imprimeur, Le);
        Assert.Equal(10, d.TotalPagesAImprimer); // 1 page mise en page × 10 copies ; les 2 pages d'origine ne comptent plus
    }
}
