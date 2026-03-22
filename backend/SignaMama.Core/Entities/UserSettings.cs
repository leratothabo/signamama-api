namespace SignaMama.Core.Entities;

public class UserSettings
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string DateFormat { get; set; } = "MM/dd/yyyy";
    public string Language { get; set; } = "en";
    public bool EmailNotifications { get; set; } = true;
    public bool HipaaEnabled { get; set; }
    public string? PrimaryColor { get; set; } = "#FF7F50";
    
    public virtual User? User { get; set; }
}
