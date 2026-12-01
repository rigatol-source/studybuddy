namespace StudyBuddy.Web.Models;

public class Deck
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Descrizione { get; set; }
    public string Materia { get; set; } = "Altro";
    // UTC: PostgreSQL (Neon) accetta solo date UTC nelle colonne timestamp with time zone
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Card> Cards { get; set; } = new();
}
