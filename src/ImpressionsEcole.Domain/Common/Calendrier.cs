namespace ImpressionsEcole.Domain.Common;

/// <summary>Année scolaire camerounaise : de septembre à juin.</summary>
public static class Calendrier
{
    public static string AnneeScolaire(DateTimeOffset date)
    {
        var debut = date.Month >= 9 ? date.Year : date.Year - 1;
        return $"{debut}-{debut + 1}";
    }

    /// <summary>Découpage simple, à ajuster au calendrier réel de l'école.</summary>
    public static short Trimestre(DateTimeOffset date) => date.Month switch
    {
        >= 9 and <= 12 => 1,
        >= 1 and <= 3 => 2,
        _ => 3
    };
}
