using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Domain.Common;
using ImpressionsEcole.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ImpressionsEcole.Infrastructure.Requetes;

/// <summary>
/// Doublon exact (même SHA-256) ou visuel (distance de Hamming entre dHash ≤ seuil).
/// bit_count sur bit(64) : PostgreSQL 14 ou plus.
/// </summary>
internal sealed class DoublonFinder(AppDbContext db) : IDoublonFinder
{
    private sealed record Ligne(Guid DemandeId, string Titre, short Statut, DateTimeOffset CreeeLe, bool Exact, int Distance);

    public async Task<IReadOnlyList<DoublonTrouve>> Chercher(string sha256, long? dHash, int seuil, CancellationToken ct)
    {
        IQueryable<Ligne> requete = dHash is { } h
            ? db.Database.SqlQuery<Ligne>($"""
                SELECT * FROM (
                    SELECT DISTINCT ON (d."Id") d."Id" AS "DemandeId", d."Titre", d."Statut", d."CreeeLe",
                           (f."Sha256" = {sha256}) AS "Exact",
                           CASE WHEN f."Sha256" = {sha256} THEN 0
                                ELSE bit_count((f."DHash" # {h})::bit(64))::int END AS "Distance"
                    FROM "Fichier" f JOIN "Demande" d ON d."Id" = f."DemandeId"
                    WHERE f."Sha256" = {sha256}
                       OR (f."DHash" IS NOT NULL AND bit_count((f."DHash" # {h})::bit(64)) <= {seuil})
                    ORDER BY d."Id", "Distance"
                ) t
                """)
            : db.Database.SqlQuery<Ligne>($"""
                SELECT DISTINCT d."Id" AS "DemandeId", d."Titre", d."Statut", d."CreeeLe",
                       TRUE AS "Exact", 0 AS "Distance"
                FROM "Fichier" f JOIN "Demande" d ON d."Id" = f."DemandeId"
                WHERE f."Sha256" = {sha256}
                """);

        var lignes = await requete.OrderBy(l => l.Distance).ThenByDescending(l => l.CreeeLe).Take(5).ToListAsync(ct);
        return lignes.Select(l => new DoublonTrouve(l.DemandeId, l.Titre, (StatutDemande)l.Statut, l.CreeeLe, l.Exact, l.Distance)).ToList();
    }
}
