namespace StudyBuddy.Web.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    // UTC: PostgreSQL (Neon) accetta solo date UTC nelle colonne timestamp with time zone
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
