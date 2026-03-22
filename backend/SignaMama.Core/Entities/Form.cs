using System;
using System.Collections.Generic;

namespace SignaMama.Core.Entities;

public class Form
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string CreatedById { get; set; } = string.Empty;
    public bool Published { get; set; }
    public string? ShareLink { get; set; }
    public string? Theme { get; set; }
    
    public virtual User? CreatedBy { get; set; }
    public virtual ICollection<FormField>? Fields { get; set; }
    public virtual ICollection<FormSubmission>? Submissions { get; set; }
}

public class FormField
{
    public int Id { get; set; }
    public int FormId { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string? Placeholder { get; set; }
    public bool Required { get; set; }
    public int Position { get; set; }
    public string? Options { get; set; }
    public virtual Form? Form { get; set; }
}

public class FormSubmission
{
    public int Id { get; set; }
    public int FormId { get; set; }
    public string Data { get; set; } = string.Empty;
    public string? SubmitterEmail { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public virtual Form? Form { get; set; }
}
