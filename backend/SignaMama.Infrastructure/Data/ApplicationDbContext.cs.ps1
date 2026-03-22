# Create directory
New-Item -ItemType Directory -Path "SignaMama.Infrastructure/Data" -Force

# Create DbContext
@"
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SignaMama.Core.Entities;

namespace SignaMama.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<User>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Document> Documents { get; set; }
    public DbSet<Signer> Signers { get; set; }
    public DbSet<DocumentField> DocumentFields { get; set; }
    public DbSet<DocumentFile> DocumentFiles { get; set; }
    public DbSet<Template> Templates { get; set; }
    public DbSet<TemplateRole> TemplateRoles { get; set; }
    public DbSet<TemplateField> TemplateFields { get; set; }
    public DbSet<TemplateFile> TemplateFiles { get; set; }
    public DbSet<Form> Forms { get; set; }
    public DbSet<FormField> FormFields { get; set; }
    public DbSet<FormSubmission> FormSubmissions { get; set; }
    public DbSet<CcEmail> CcEmails { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<UserSettings> UserSettings { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Document>()
            .HasOne(d => d.CreatedBy)
            .WithMany(u => u.Documents)
            .HasForeignKey(d => d.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Signer>()
            .HasIndex(s => s.AccessToken)
            .IsUnique();

        builder.Entity<AuditLog>()
            .HasIndex(a => a.DocumentId);
        builder.Entity<RefreshToken>()
    .HasOne(rt => rt.User)
    .WithMany()
    .HasForeignKey(rt => rt.UserId)
    .OnDelete(DeleteBehavior.Cascade);

builder.Entity<RefreshToken>()
    .HasIndex(rt => rt.Token)
    .IsUnique();

    }
}
"@ | Out-File -FilePath "SignaMama.Infrastructure/Data/ApplicationDbContext.cs" -Encoding utf8