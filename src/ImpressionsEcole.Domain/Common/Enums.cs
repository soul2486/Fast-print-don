namespace ImpressionsEcole.Domain.Common;

public enum Role : short { Enseignant = 1, Imprimeur = 2, Directeur = 3 }

public enum StatutDemande : short
{
    Envoye = 1,
    Vu = 2,
    AMettreEnPage = 3,
    Pret = 4,
    Imprime = 5,
    Archive = 6
}

public enum RoleFichier : short { Original = 1, MiseEnPage = 2 }

public enum TypeEvenement : short
{
    DemandeCreee = 1,
    StatutChange = 2,
    ClassementCorrige = 3,
    FichierAjoute = 4
}
