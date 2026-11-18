using System.Security.Cryptography;
using ImpressionsEcole.Application.Abstractions;

namespace ImpressionsEcole.Infrastructure.Security;

/// <summary>PBKDF2-SHA256 avec sel aléatoire. Format : iterations.sel.hash (Base64).</summary>
internal sealed class PinHasher : IPinHasher
{
    private const int Iterations = 210_000, TailleSel = 16, TailleHash = 32;

    public string Hacher(string pin)
    {
        var sel = RandomNumberGenerator.GetBytes(TailleSel);
        var hash = Rfc2898DeriveBytes.Pbkdf2(pin, sel, Iterations, HashAlgorithmName.SHA256, TailleHash);
        return $"{Iterations}.{Convert.ToBase64String(sel)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verifier(string pin, string stocke)
    {
        var parts = stocke.Split('.');
        if (parts.Length != 3 || !int.TryParse(parts[0], out var iterations)) return false;
        var sel = Convert.FromBase64String(parts[1]);
        var attendu = Convert.FromBase64String(parts[2]);
        var calcule = Rfc2898DeriveBytes.Pbkdf2(pin, sel, iterations, HashAlgorithmName.SHA256, attendu.Length);
        return CryptographicOperations.FixedTimeEquals(calcule, attendu);
    }
}
