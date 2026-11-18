using ImpressionsEcole.Application.Features.Utilisateurs;
using ImpressionsEcole.Domain.Common;

namespace ImpressionsEcole.Domain.Tests;

public sealed class TelephoneEtCalendrierTests
{
    [Theory]
    [InlineData("677 12 34 56", "+237677123456")]
    [InlineData("+237 677-12-34-56", "+237677123456")]
    [InlineData("00237677123456", "+237677123456")]
    public void Le_telephone_est_normalise(string saisi, string attendu) =>
        Assert.Equal(attendu, Telephone.Normaliser(saisi));

    [Fact]
    public void Un_numero_trop_court_est_refuse() =>
        Assert.Throws<DomainException>(() => Telephone.Normaliser("1234"));

    [Theory]
    [InlineData(2026, 9, "2026-2027", 1)]
    [InlineData(2027, 2, "2026-2027", 2)]
    [InlineData(2027, 5, "2026-2027", 3)]
    public void Annee_scolaire_de_septembre_a_juin(int annee, int mois, string attendue, int trimestre)
    {
        var date = new DateTimeOffset(annee, mois, 15, 0, 0, 0, TimeSpan.Zero);
        Assert.Equal(attendue, Calendrier.AnneeScolaire(date));
        Assert.Equal((short)trimestre, Calendrier.Trimestre(date));
    }
}
