using Microsoft.AspNetCore.Identity;

namespace SignaMama.Core.Entities;

public class User : IdentityUser
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Company { get; set; }
    public string? Logo { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    
    public virtual ICollection<Document>? Documents { get; set; }
    public virtual ICollection<Template>? Templates { get; set; }
    public virtual ICollection<Form>? Forms { get; set; }
    public virtual UserSettings? Settings { get; set; }
    public virtual ICollection<RefreshToken>? RefreshTokens { get; set; }
}
