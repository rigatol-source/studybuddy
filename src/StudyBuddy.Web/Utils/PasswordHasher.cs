using System.Security.Cryptography;
using System.Text;

namespace StudyBuddy.Web.Utils;

/// <summary>
/// Salva e verifica le password usando PBKDF2 (nessuna dipendenza esterna).
/// Il formato salvato nel database e':
///   pbkdf2_sha256$iterazioni$salt_base64$hash_base64
/// Le vecchie password in chiaro vengono riconosciute e aggiornate al primo login.
/// </summary>
public static class PasswordHasher
{
    private const string Prefisso = "pbkdf2_sha256";
    private const int Iterazioni = 100_000;
    private const int DimensioneSalt = 16;
    private const int DimensioneHash = 32;

    public static string CreaHash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(DimensioneSalt);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterazioni, HashAlgorithmName.SHA256, DimensioneHash);
        return $"{Prefisso}${Iterazioni}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verifica(string password, string salvata)
    {
        // se il valore salvato non e' un hash, e' una vecchia password in chiaro
        if (DaAggiornare(salvata))
        {
            return UguaglianzaSicura(salvata, password);
        }

        var parti = salvata.Split('$');
        if (parti.Length != 4) return false;

        if (!int.TryParse(parti[1], out var iterazioni) || iterazioni <= 0) return false;

        byte[] salt;
        byte[] hashAtteso;
        try
        {
            salt = Convert.FromBase64String(parti[2]);
            hashAtteso = Convert.FromBase64String(parti[3]);
        }
        catch (FormatException)
        {
            return false;
        }

        var hashCalcolato = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterazioni, HashAlgorithmName.SHA256, hashAtteso.Length);
        return CryptographicOperations.FixedTimeEquals(hashCalcolato, hashAtteso);
    }

    /// <summary>True se il valore salvato e' una vecchia password in chiaro.</summary>
    public static bool DaAggiornare(string salvata)
    {
        return !salvata.StartsWith(Prefisso + "$", StringComparison.Ordinal);
    }

    // confronto a tempo costante, senza fermarsi al primo carattere diverso
    private static bool UguaglianzaSicura(string a, string b)
    {
        var ba = Encoding.UTF8.GetBytes(a);
        var bb = Encoding.UTF8.GetBytes(b);
        if (ba.Length != bb.Length) return false;
        return CryptographicOperations.FixedTimeEquals(ba, bb);
    }
}
