using Microsoft.EntityFrameworkCore;
using StudyBuddy.Web.Models;
using StudyBuddy.Web.Utils;

namespace StudyBuddy.Web.Data;

/// <summary>
/// Accesso ai dati con query fatte da EF Core.
/// Prima usava SQL scritto a mano: la ricerca concatenava il testo digitato
/// direttamente nella query (SQL injection) e il salvataggio dei risultati
/// apriva un secondo database. Ora passa dallo stesso DbContext dell'app.
/// </summary>
public class DbHelper
{
    private readonly StudyDbContext _db;

    public DbHelper(StudyDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Salva il risultato di un quiz. La tabella Results viene creata da
    /// EnsureCreated insieme a tutte le altre.
    /// </summary>
    public void SaveResult(int userId, int deckId, int punteggio, int corrette, int totale)
    {
        _db.Results.Add(new QuizResult
        {
            UserId = userId,
            DeckId = deckId,
            Punteggio = punteggio,
            Corrette = corrette,
            Totale = totale,
            Data = Helpers.FormatDate(DateTime.Now)
        });

        _db.SaveChanges();
    }

    /// <summary>
    /// Cerca il testo nelle carte (fronte e retro).
    /// Il testo digitato dall'utente viene passato come parametro, non
    /// concatenato nella query: cosi' non e' possibile iniettare SQL.
    /// </summary>
    public List<Dictionary<string, object>> Search(string q)
    {
        var testo = "%" + q + "%";

        // In PostgreSQL LIKE distingue maiuscole/minuscole, quindi usiamo ILIKE
        // per avere lo stesso comportamento di SQLite e SQL Server.
        IQueryable<Card> query = _db.Cards;
        if (_db.Database.IsNpgsql())
        {
            query = query.Where(c => EF.Functions.ILike(c.Front, testo) || EF.Functions.ILike(c.Back, testo));
        }
        else
        {
            query = query.Where(c => EF.Functions.Like(c.Front, testo) || EF.Functions.Like(c.Back, testo));
        }

        var carte = query.ToList();

        var nomiMazzi = _db.Decks.ToDictionary(d => d.Id, d => d.Name);

        var result = new List<Dictionary<string, object>>();
        foreach (var c in carte)
        {
            var row = new Dictionary<string, object>();
            row["id"] = c.Id;
            row["front"] = c.Front;
            row["back"] = c.Back;
            row["deckId"] = c.DeckId ?? 0;
            row["deckName"] = c.DeckId != null && nomiMazzi.TryGetValue(c.DeckId.Value, out var nome)
                ? nome
                : "";
            result.Add(row);
        }

        return result;
    }
}
