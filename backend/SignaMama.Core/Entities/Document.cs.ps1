@"

using System;
using System.Collections.Generic;
using SignaMama.Core.Entities;  // Add this to reference User

namespace SignaMama.Core.Entities;

public class Document
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Message { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SentAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? ExpiryDate { get; set; }
    
    public string CreatedById { get; set; } = string.Empty;
    public virtual User CreatedBy { get; set; } = null!;
    
    public int? TemplateId { get; set; }
    public virtual Template? Template { get; set; }
    
    public virtual ICollection<Signer> Signers { get; set; } = new List<Signer>();
    public virtual ICollection<DocumentField> Fields { get; set; } = new List<DocumentField>();
    public virtual ICollection<DocumentFile> Files { get; set; } = new List<DocumentFile>();
    public virtual ICollection<CcEmail> CcEmails { get; set; } = new List<CcEmail>();
    public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}

public class Signer { public int Id { get; set; } }
public class DocumentField { public int Id { get; set; } }
public class DocumentFile { public int Id { get; set; } }
public class CcEmail { public int Id { get; set; } }
public class AuditLog { public int Id { get; set; } public int DocumentId { get; set; } }
public class Template { public int Id { get; set; } }
public class Form { public int Id { get; set; } }

public enum DocumentStatus
{
    Draft,
    Pending,
    PartiallySigned,
    Completed,
    Canceled,
    Expired
}

public enum SignerStatus
{
    Pending,
    Viewed,
    Signed,
    Declined
}
"@ | Out-File -FilePath "SignaMama.Core/Entities/Document.cs" -Encoding utf8