using StudyBuddy.Web.Data;
using StudyBuddy.Web.Utils;

namespace StudyBuddy.Web.Endpoints;

public static class AdminEndpoints
{
    public static void MapAdmin(this WebApplication app)
    {
        // elenco utenti: richiede la chiave amministratore e non restituisce
        // mai la password (ne' in chiaro ne' come hash).
        app.MapGet("/api/admin/users", (HttpRequest request, IConfiguration cfg, StudyDbContext db) =>
        {
            if (!AdminAuth.Valido(request, cfg)) return Results.Unauthorized();

            return Results.Ok(db.Users
                .Select(u => new { u.Id, u.Username, u.CreatedAt })
                .ToList());
        });

        app.MapPost("/api/admin/reset", (HttpRequest request, IConfiguration cfg, StudyDbContext db) =>
        {
            if (!AdminAuth.Valido(request, cfg)) return Results.Unauthorized();

            // Svuotiamo le tabelle invece di cancellare il database: su Azure SQL
            // l'utente dell'app non ha il permesso di eseguire DROP DATABASE.
            db.Results.RemoveRange(db.Results);
            db.Questions.RemoveRange(db.Questions);
            db.Cards.RemoveRange(db.Cards);
            db.Decks.RemoveRange(db.Decks);
            db.Users.RemoveRange(db.Users);
            db.SaveChanges();

            Seed.Init(db);
            return Results.Ok("reset fatto");
        });
    }
}
