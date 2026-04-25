using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITAssetTicketingManager.Models;

/// <summary>
/// A knowledge base article containing a Standard Operating Procedure (SOP) or
/// troubleshooting guide for a particular <see cref="TicketCategory"/>.
/// Articles are surfaced in the contextual SOP sidebar on the TicketCreationForm
/// whenever the user selects a matching category.
/// </summary>
public class KnowledgeArticle
{
    public int Id { get; set; }

    [Required, MaxLength(256)]
    public string Title { get; set; } = string.Empty;

    /// <summary>Full markdown-compatible body text of the article.</summary>
    [Required]
    public string Content { get; set; } = string.Empty;

    /// <summary>Maps the article to a specific ticket category for sidebar filtering.</summary>
    [Required]
    public TicketCategory LinkedCategory { get; set; }

    /// <summary>UTC timestamp of the most recent content edit.</summary>
    [Required]
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    // ── Author FK ─────────────────────────────────────────────────────────
    /// <summary>Staff member who authored or last updated this article.</summary>
    [Required]
    public int AuthorStaffId { get; set; }

    [ForeignKey(nameof(AuthorStaffId))]
    public Staff AuthorStaff { get; set; } = null!;
}
