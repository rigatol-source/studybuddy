using System.Security.Cryptography;
using System.Text;

namespace StudyBuddy.Web.Utils;

/// <summary>
/// Controllo della chiave amministratore.
/// La chiave arriva dall'header X-Admin-Key oppure dal parametro ?key=
/// e non ha un valore predefinito nel codice: va impostata con una
/// variabile d'ambiente / App Setting (AdminKey).
/// </summary>
public static class AdminAuth
{
    public const string NomeHeader = "X-Admin-Key";

    public static bool Valido(HttpRequest request, IConfiguration config)
    {
        var attesa = config["AdminKey"];
        if (string.IsNullOrWhiteSpace(attesa)) return false;

        var fornita = request.Headers[NomeHeader].FirstOrDefault()
                      ?? request.Query["key"].FirstOrDefault();
        if (string.IsNullOrEmpty(fornita)) return false;

        // confronto a tempo costante per non lasciar intuire la chiave
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(fornita),
            Encoding.UTF8.GetBytes(attesa));
    }
}
