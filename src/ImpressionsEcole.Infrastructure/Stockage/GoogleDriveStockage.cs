using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using ImpressionsEcole.Application.Abstractions;
using ImpressionsEcole.Domain.Common;
using Microsoft.Extensions.Options;

namespace ImpressionsEcole.Infrastructure.Stockage;

public sealed class GoogleDriveOptions
{
    public const string Section = "GoogleDrive";
    public string ClientId { get; set; } = "";
    public string ClientSecret { get; set; } = "";
    /// <summary>Jeton OAuth du compte Gmail de l'école (portée drive.file).</summary>
    public string RefreshToken { get; set; } = "";
    /// <summary>Dossier Drive où ranger les fichiers.</summary>
    public string DossierId { get; set; } = "";
}

/// <summary>
/// Appels REST directs (pas de SDK) : jeton d'accès, puis session d'envoi « resumable ».
/// Le navigateur envoie ensuite le fichier à l'URL renvoyée, sans passer par l'API.
/// </summary>
/// Singleton : garde le jeton d'accès en cache entre les requêtes.
internal sealed class GoogleDriveStockage(IHttpClientFactory httpFactory, IOptions<GoogleDriveOptions> options, TimeProvider time)
    : IStockageFichiers
{
    private string? _jeton;
    private DateTimeOffset _expire;
    private readonly SemaphoreSlim _verrou = new(1, 1);

    public async Task<string> CreerSessionEnvoi(string nom, string typeMime, long taille, string origine, CancellationToken ct)
    {
        var o = options.Value;
        using var req = new HttpRequestMessage(HttpMethod.Post,
            "https://www.googleapis.com/upload/drive/v3/files?uploadType=resumable&fields=id")
        {
            Content = JsonContent.Create(new { name = nom, parents = new[] { o.DossierId } })
        };
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", await Jeton(ct));
        req.Headers.Add("X-Upload-Content-Type", typeMime);
        req.Headers.Add("X-Upload-Content-Length", taille.ToString());
        req.Headers.Add("Origin", origine); // pour que le navigateur puisse envoyer (CORS)

        using var res = await httpFactory.CreateClient().SendAsync(req, ct);
        if (!res.IsSuccessStatusCode || res.Headers.Location is null)
            throw new DomainException("Le stockage est momentanément indisponible, réessayez.");
        return res.Headers.Location.ToString();
    }

    public string LienConsultation(string driveFileId) => $"https://drive.google.com/file/d/{driveFileId}/view";

    private async Task<string> Jeton(CancellationToken ct)
    {
        await _verrou.WaitAsync(ct);
        try
        {
            if (_jeton is not null && time.GetUtcNow() < _expire) return _jeton;

            var o = options.Value;
            using var res = await httpFactory.CreateClient().PostAsync("https://oauth2.googleapis.com/token", new FormUrlEncodedContent(
                new Dictionary<string, string>
                {
                    ["grant_type"] = "refresh_token",
                    ["client_id"] = o.ClientId,
                    ["client_secret"] = o.ClientSecret,
                    ["refresh_token"] = o.RefreshToken
                }), ct);
            res.EnsureSuccessStatusCode();
            var r = await res.Content.ReadFromJsonAsync<ReponseJeton>(ct) ?? throw new InvalidOperationException("Jeton Google vide.");
            _jeton = r.AccessToken;
            _expire = time.GetUtcNow().AddSeconds(r.ExpiresIn - 60);
            return _jeton;
        }
        finally { _verrou.Release(); }
    }

    private sealed record ReponseJeton(
        [property: JsonPropertyName("access_token")] string AccessToken,
        [property: JsonPropertyName("expires_in")] int ExpiresIn);
}
