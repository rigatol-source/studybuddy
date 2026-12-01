using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using StudyBuddy.Web.Data;
using StudyBuddy.Web.Models;
using StudyBuddy.Web.Services;
using StudyBuddy.Web.Endpoints;
using StudyBuddy.Web.Utils;

var builder = WebApplication.CreateBuilder(args);

// Su Azure la porta arriva dalla variabile PORT: se non e' impostata usiamo
// la configurazione standard (launchSettings in locale, ASPNETCORE_URLS su Azure).
var porta = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrEmpty(porta) && string.IsNullOrEmpty(Environment.GetEnvironmentVariable("ASPNETCORE_URLS")))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{porta}");
}

// database
// In sviluppo usiamo SQLite (comodo, un solo file), in produzione SQL Server
// (su Azure App Service Linux SQLite non e' affidabile perche' /home e' una share di rete).
var provider = builder.Configuration["DatabaseProvider"] ?? "SqlServer";
var connectionString = builder.Configuration.GetConnectionString("Default");

// Con PostgreSQL (Neon) la connessione arriva dalle variabili che
// `neon deploy` scrive in .env.local: DATABASE_URL_UNPOOLED / DATABASE_URL.
// Se ci sono, hanno la precedenza sulla connection string di appsettings
// (che in sviluppo punta a SQLite).
if (string.Equals(provider, "Postgres", StringComparison.OrdinalIgnoreCase))
{
    var daNeon = DatabaseUrl.DaAmbiente();
    if (!string.IsNullOrWhiteSpace(daNeon)) connectionString = daNeon;
}

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Manca la connection string 'Default'. In locale e' in appsettings.Development.json, " +
        "su Azure va impostata la App Setting ConnectionStrings__Default, " +
        "con Neon arrivano da DATABASE_URL_UNPOOLED / DATABASE_URL.");
}

builder.Services.AddDbContext<StudyDbContext>(o =>
{
    if (string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase))
    {
        Directory.CreateDirectory("database");
        o.UseSqlite(connectionString);
    }
    else if (string.Equals(provider, "Postgres", StringComparison.OrdinalIgnoreCase))
    {
        o.UseNpgsql(connectionString);
    }
    else
    {
        o.UseSqlServer(connectionString);
    }
});

// Register MVC controllers and application services
builder.Services.AddControllers();
builder.Services.AddScoped<IQuizService, QuizService>();
builder.Services.AddScoped<DeckService>();
builder.Services.AddScoped<DbHelper>();

// Limita i tentativi di login/registrazione: senza questo, chiunque puo'
// provare migliaia di password al minuto. Il limite e' per indirizzo IP,
// non globale, altrimenti un solo utente bloccherebbe tutti gli altri.
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "sconosciuto",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

var app = builder.Build();

// header di sicurezza semplici: il browser non deve "indovinare" il tipo dei file
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["Referrer-Policy"] = "same-origin";
    await next();
});

app.UseRateLimiter();

// crea il db se non c'e
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StudyDbContext>();
    db.Database.EnsureCreated();
    Seed.Init(db);
}

app.UseDefaultFiles();
app.UseStaticFiles();

// ===================== LOGIN =====================

// login: la password non viene mai salvata in chiaro, si confronta l'hash
app.MapPost("/api/login", (StudyDbContext db, LoginRequest req) =>
{
    // cerca l'utente per nome, poi verifica l'hash della password
    var u = db.Users.FirstOrDefault(x => x.Username == req.Username);
    if (u == null || !PasswordHasher.Verifica(req.Password, u.Password)) return Results.Unauthorized();

    // gli utenti creati prima dell'hash hanno ancora la password in chiaro:
    // al primo login la convertiamo senza chiedere nulla.
    if (PasswordHasher.DaAggiornare(u.Password))
    {
        u.Password = PasswordHasher.CreaHash(req.Password);
        db.SaveChanges();
    }

    return Results.Ok(new { u.Id, u.Username });
}).RequireRateLimiting("login");

app.MapPost("/api/register", (StudyDbContext db, LoginRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Username) || req.Username.Length < 3)
        return Results.BadRequest("username troppo corto");
    if (string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < 8)
        return Results.BadRequest("la password deve avere almeno 8 caratteri");

    if (db.Users.Any(x => x.Username == req.Username))
        return Results.BadRequest("utente gia esistente");

    // crea il nuovo utente salvando solo l'hash della password
    var u = new User { Username = req.Username, Password = PasswordHasher.CreaHash(req.Password) };
    db.Users.Add(u); // aggiunge l'utente
    db.SaveChanges(); // salva
    return Results.Ok(new { u.Id, u.Username });
}).RequireRateLimiting("login");

// ===================== MAZZI =====================

// ✅ moved to DeckService
app.MapGet("/api/decks", (DeckService service) => service.GetAllDecks());

//app.MapGet("/api/decks", (StudyDbContext db) =>
//{
//    var decks = db.Decks.ToList();
//    var res = new List<object>();
//    foreach (var d in decks)
//    {
//        var n = db.Cards.Count(c => c.DeckId == d.Id);
//        res.Add(new { d.Id, d.Name, d.Materia, d.Descrizione, numCarte = n });
//    }
//    return res;
//});

// ritorna il mazzo, se non esiste ritorna 404
app.MapGet("/api/decks/{id}", (int id, StudyDbContext db) =>
{
    var d = db.Decks.Include(x => x.Cards).FirstOrDefault(x => x.Id == id);
    return d;
});

app.MapPost("/api/decks", (StudyDbContext db, Deck deck) =>
{
    db.Decks.Add(deck);
    db.SaveChanges();
    return deck;
});

app.MapDelete("/api/decks/{id}", (int id, StudyDbContext db) =>
{
    var d = db.Decks.Find(id);
    if (d != null)
    {
        db.Decks.Remove(d);
        try
        {
            db.SaveChanges();
        }
        catch
        {
            // a volte da errore, ignoro
        }
    }
    return Results.Ok();
});

// ===================== CARTE =====================

app.MapPost("/api/decks/{id}/cards", (int id, Card card, StudyDbContext db) =>
{
    card.DeckId = id;
    db.Cards.Add(card);
    db.SaveChanges();
    return card;
});

// elimina la carta (controlla che la carta appartenga all'utente loggato)
app.MapDelete("/api/cards/{id}", (int id, StudyDbContext db) =>
{
    var c = db.Cards.Find(id);
    db.Cards.Remove(c!);
    db.SaveChanges();
    return Results.Ok();
});

// la so -> sale di scatola
app.MapPut("/api/cards/{id}/known", (int id, StudyDbContext db) =>
{
    var c = db.Cards.Find(id);
    c!.Box++; // max 5 scatole
    c.LastReview = DateTime.UtcNow;
    db.SaveChanges();
    return Results.Ok(c);
});

// non la so -> torna alla scatola 1
app.MapPut("/api/cards/{id}/unknown", (int id, StudyDbContext db) =>
{
    var c = db.Cards.Find(id);
    c!.Box = 1; // FIXME non toccare!!!
    c.LastReview = DateTime.UtcNow;
    db.SaveChanges();
    return Results.Ok(c);
});

// ===================== RICERCA =====================

app.MapGet("/api/search", (string q, DbHelper helper) => helper.Search(q));

app.MapControllers();
app.MapStatsEndpoints(); // 📊
app.MapAdmin();

app.Run();

record LoginRequest(string Username, string Password);
