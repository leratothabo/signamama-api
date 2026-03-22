# Create directory
New-Item -ItemType Directory -Path "SignaMama.Core/Entities" -Force

# Create User.cs file
@"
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
    
    public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    public virtual ICollection<Template> Templates { get; set; } = new List<Template>();
    public virtual ICollection<Form> Forms { get; set; } = new List<Form>();
    public virtual UserSettings? Settings { get; set; }
}
"@ | Out-File -FilePath "SignaMama.Core/Entities/User.cs" -Encoding utf8