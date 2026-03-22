using System;
using System.Collections.Generic;

namespace SignaMama.Core.Entities;

public class Template
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Message { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string CreatedById { get; set; } = string.Empty;
    public string? ShareLink { get; set; }
    
    public virtual User? CreatedBy { get; set; }
    public virtual ICollection<TemplateRole>? Roles { get; set; }
    public virtual ICollection<TemplateField>? Fields { get; set; }
    public virtual ICollection<TemplateFile>? Files { get; set; }
}

public class TemplateRole
{
    public int Id { get; set; }
    public int TemplateId { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Order { get; set; }
    public string? Color { get; set; }
    public virtual Template? Template { get; set; }
}

public class TemplateField
{
    public int Id { get; set; }
    public int TemplateId { get; set; }
    public string Type { get; set; } = string.Empty;
    public int Page { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public string? Role { get; set; }
    public bool Required { get; set; }
    public string? Label { get; set; }
    public virtual Template? Template { get; set; }
}

public class TemplateFile
{
    public int Id { get; set; }
    public int TemplateId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileUrl { get; set; } = string.Empty;
    public int FileSize { get; set; }
    public string MimeType { get; set; } = string.Empty;
    public int PageCount { get; set; }
    public virtual Template? Template { get; set; }
}
