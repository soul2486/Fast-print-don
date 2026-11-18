using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Domain.Demandes;

/// <summary>Agrégat central : une demande d'impression, pour une ou plusieurs classes.</summary>
public sealed class Demande : Entity
{
    private readonly List<DemandeClasse> _classes = [];
    private readonly List<Fichier> _fichiers = [];
    private readonly List<Evenement> _evenements = [];

    private Demande() { }

    public Guid AuteurId { get; private set; }
    public Guid MatiereId { get; private set; }
    public Guid TypeDocumentId { get; private set; }
    public string Titre { get; private set; } = null!;
    public string? Note { get; private set; }
    public DateOnly? DateLimite { get; private set; }
    public StatutDemande Statut { get; private set; }
    public string AnneeScolaire { get; private set; } = null!;
    public short Trimestre { get; private set; }
    public DateTimeOffset CreeeLe { get; private set; }

    public IReadOnlyCollection<DemandeClasse> Classes => _classes;
    public IReadOnlyCollection<Fichier> Fichiers => _fichiers;
    public IReadOnlyCollection<Evenement> Evenements => _evenements;

    public static Demande Creer(
        Guid auteurId, Guid matiereId, Guid typeDocumentId, string titre, string? note, DateOnly? dateLimite,
        IReadOnlyCollection<(Guid ClasseId, int Copies)> classes,
        IReadOnlyCollection<NouveauFichier> fichiers,
        DateTimeOffset maintenant)
    {
        if (string.IsNullOrWhiteSpace(titre)) throw new DomainException("Le titre est obligatoire.");
        if (classes.Count == 0) throw new DomainException("Choisissez au moins une classe.");
        if (classes.Select(c => c.ClasseId).Distinct().Count() != classes.Count)
            throw new DomainException("Une classe est choisie deux fois.");
        if (fichiers.Count == 0) throw new DomainException("Ajoutez au moins un fichier.");

        var demande = new Demande
        {
            AuteurId = auteurId,
            MatiereId = matiereId,
            TypeDocumentId = typeDocumentId,
            Titre = titre.Trim(),
            Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim(),
            DateLimite = dateLimite,
            Statut = StatutDemande.Envoye,
            AnneeScolaire = Calendrier.AnneeScolaire(maintenant),
            Trimestre = Calendrier.Trimestre(maintenant),
            CreeeLe = maintenant
        };

        foreach (var (classeId, copies) in classes)
            demande._classes.Add(new DemandeClasse(demande.Id, classeId, copies));
        foreach (var f in fichiers)
            demande._fichiers.Add(new Fichier(demande.Id, RoleFichier.Original, f, maintenant));

        demande.Tracer(TypeEvenement.DemandeCreee, null, null, auteurId, maintenant);
        return demande;
    }

    /// <summary>Seul l'imprimeur fait avancer le statut (vérifié dans l'Application).</summary>
    public void ChangerStatut(StatutDemande nouveau, Guid parUtilisateurId, DateTimeOffset le)
    {
        if (nouveau == Statut) return;
        if (Statut == StatutDemande.Archive)
            throw new DomainException("Une demande archivée ne change plus de statut.");

        var ancien = Statut;
        Statut = nouveau;
        Tracer(TypeEvenement.StatutChange, ancien.ToString(), nouveau.ToString(), parUtilisateurId, le);
    }

    /// <summary>Quand l'imprimeur ouvre une demande pour la première fois.</summary>
    public void MarquerVue(Guid parUtilisateurId, DateTimeOffset le)
    {
        if (Statut == StatutDemande.Envoye) ChangerStatut(StatutDemande.Vu, parUtilisateurId, le);
    }

    public void CorrigerClassement(
        Guid matiereId, Guid typeDocumentId,
        IReadOnlyCollection<(Guid ClasseId, int Copies)> classes,
        Guid parUtilisateurId, DateTimeOffset le)
    {
        if (classes.Count == 0) throw new DomainException("Choisissez au moins une classe.");

        if (classes.Select(c => c.ClasseId).Distinct().Count() != classes.Count)
            throw new DomainException("Une classe est choisie deux fois.");

        var avant = Resume();
        MatiereId = matiereId;
        TypeDocumentId = typeDocumentId;

        // Mise à jour en place : retirer puis réajouter la même clé gênerait le suivi d'EF.
        _classes.RemoveAll(dc => classes.All(c => c.ClasseId != dc.ClasseId));
        foreach (var (classeId, copies) in classes)
        {
            var existante = _classes.FirstOrDefault(dc => dc.ClasseId == classeId);
            if (existante is null) _classes.Add(new DemandeClasse(Id, classeId, copies));
            else existante.ModifierCopies(copies);
        }

        Tracer(TypeEvenement.ClassementCorrige, avant, Resume(), parUtilisateurId, le);
    }

    public void AjouterMiseEnPage(NouveauFichier fichier, Guid parUtilisateurId, DateTimeOffset le)
    {
        _fichiers.Add(new Fichier(Id, RoleFichier.MiseEnPage, fichier, le));
        Tracer(TypeEvenement.FichierAjoute, null, fichier.NomOriginal, parUtilisateurId, le);
    }

    public int TotalCopies => _classes.Sum(c => c.NombreCopies);

    /// <summary>Pages à imprimer = pages des fichiers mis en page (sinon originaux) × copies.</summary>
    public int TotalPagesAImprimer
    {
        get
        {
            var source = _fichiers.Any(f => f.Role == RoleFichier.MiseEnPage)
                ? _fichiers.Where(f => f.Role == RoleFichier.MiseEnPage)
                : _fichiers;
            return source.Sum(f => f.NbPages) * TotalCopies;
        }
    }

    private string Resume() =>
        $"matiere={MatiereId};type={TypeDocumentId};classes={string.Join(',', _classes.Select(c => $"{c.ClasseId}x{c.NombreCopies}"))}";

    private void Tracer(TypeEvenement type, string? ancien, string? nouveau, Guid par, DateTimeOffset le) =>
        _evenements.Add(new Evenement(Id, type, ancien, nouveau, par, le));
}
