using Npgsql;

namespace StudyBuddy.Web.Utils;

/// <summary>
/// Neon consegna la connessione come URL (postgresql://utente:password@host/db),
/// mentre Npgsql vuole la forma "Host=...;Database=...". Qui la convertiamo.
/// Le variabili sono quelle che `neon deploy` scrive in .env.local:
/// DATABASE_URL (con pooler) e DATABASE_URL_UNPOOLED (connessione diretta).
/// </summary>
public static class DatabaseUrl
{
    /// <summary>
    /// Restituisce la connection string PostgreSQL dalle variabili di ambiente.
    /// Usiamo prima quella diretta perche' all'avvio l'app crea le tabelle
    /// (EnsureCreated): le modifiche allo schema vanno fatte senza pooler.
    /// </summary>
    public static string? DaAmbiente()
    {
        CaricaEnvLocale();

        var url = Environment.GetEnvironmentVariable("DATABASE_URL_UNPOOLED")
               ?? Environment.GetEnvironmentVariable("DATABASE_URL");

        return string.IsNullOrWhiteSpace(url) ? null : Converti(url);
    }

    /// <summary>
    /// Converte postgresql://... nel formato chiave=valore di Npgsql.
    /// Se la stringa e' gia' nel formato Npgsql viene restituita com'e'.
    /// </summary>
    public static string Converti(string url)
    {
        if (!url.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
            !url.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return url;
        }

        var uri = new Uri(url);
        var credenziali = uri.UserInfo.Split(':', 2);

        return new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(credenziali[0]),
            Password = Uri.UnescapeDataString(credenziali.Length > 1 ? credenziali[1] : ""),
            // Neon usa certificati pubblici: verifichiamo il certificato e
            // leghiamo il login alla connessione TLS, come consiglia Neon.
            SslMode = SslMode.VerifyFull,
            ChannelBinding = ChannelBinding.Require
        }.ConnectionString;
    }

    /// <summary>
    /// .NET non legge i file .env da solo. In locale carichiamo .env.local
    /// (creato da `neon deploy`) senza sovrascrivere variabili gia' impostate.
    /// In produzione il file non c'e' e non succede nulla.
    /// </summary>
    private static void CaricaEnvLocale()
    {
        // Il file sta nella radice del repository, ma `dotnet run` parte dalla
        // cartella del progetto: cerchiamo anche nelle cartelle superiori.
        var cartella = new DirectoryInfo(Directory.GetCurrentDirectory());
        string? trovato = null;

        for (var i = 0; i < 5 && cartella != null && trovato == null; i++, cartella = cartella.Parent)
        {
            foreach (var nome in new[] { ".env.local", ".env" })
            {
                var percorso = Path.Combine(cartella.FullName, nome);
                if (File.Exists(percorso)) { trovato = percorso; break; }
            }
        }

        if (trovato == null) return;

        foreach (var riga in File.ReadAllLines(trovato))
        {
            var linea = riga.Trim();
            if (linea.Length == 0 || linea.StartsWith('#')) continue;

            var separatore = linea.IndexOf('=');
            if (separatore <= 0) continue;

            var nome = linea[..separatore].Trim();
            var valore = linea[(separatore + 1)..].Trim().Trim('"', '\'');

            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(nome)))
            {
                Environment.SetEnvironmentVariable(nome, valore);
            }
        }
    }
}
