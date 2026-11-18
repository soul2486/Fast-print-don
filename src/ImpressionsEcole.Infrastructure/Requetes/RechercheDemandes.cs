using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Domain.Demandes;
using Microsoft.EntityFrameworkCore;
using NpgsqlTypes;

namespace ImpressionsEcole.Infrastructure.Requetes;

internal sealed class RechercheDemandes : IRechercheDemandes
{
    public IQueryable<Demande> Filtrer(IQueryable<Demande> source, string texte) =>
        source.Where(d => EF.Property<NpgsqlTsVector>(d, "Recherche")
            .Matches(EF.Functions.WebSearchToTsQuery("french", texte)));
}
