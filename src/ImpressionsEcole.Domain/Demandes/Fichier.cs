using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Domain.Demandes;

/// <summary>Données d'un fichier déjà envoyé sur Google Drive par le téléphone.</summary>
public sealed record NouveauFichier(
    string NomOriginal, string TypeMime, long Taille, int NbPages,
    string Sha256, long? DHash, string DriveFileId, string? MiniatureDriveId);

public sealed class Fichier : Entity
{
    private Fichier() { }
    internal Fichier(Guid demandeId, RoleFichier role, NouveauFichier f, DateTimeOffset le)
    {
        if (f.Sha256.Length != 64) throw new DomainException("Empreinte SHA-256 invalide.");
        if (f.NbPages <= 0) throw new DomainException("Nombre de pages invalide.");

        DemandeId = demandeId; Role = role; NomOriginal = f.NomOriginal; TypeMime = f.TypeMime;
        Taille = f.Taille; NbPages = f.NbPages; Sha256 = f.Sha256.ToLowerInvariant(); DHash = f.DHash;
        DriveFileId = f.DriveFileId; MiniatureDriveId = f.MiniatureDriveId; AjouteLe = le;
    }

    public Guid DemandeId { get; private set; }
    public RoleFichier Role { get; private set; }
    public string NomOriginal { get; private set; } = null!;
    public string TypeMime { get; private set; } = null!;
    public long Taille { get; private set; }
    public int NbPages { get; private set; }
    public string Sha256 { get; private set; } = null!;
    public long? DHash { get; private set; }
    public string DriveFileId { get; private set; } = null!;
    public string? MiniatureDriveId { get; private set; }
    public DateTimeOffset AjouteLe { get; private set; }
}
