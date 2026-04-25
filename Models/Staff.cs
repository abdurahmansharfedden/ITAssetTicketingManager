using System.ComponentModel.DataAnnotations;

namespace ITAssetTicketingManager.Models;

/// <summary>
/// Represents an IT staff member who can log in to the application.
/// Passwords are stored as BCrypt hashes — never plain text.
/// </summary>
public class Staff
{
    public int Id { get; set; }

    [Required, MaxLength(64)]
    public string Username { get; set; } = string.Empty;

    /// <summary>BCrypt hash of the staff member's password.</summary>
    [Required, MaxLength(256)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, MaxLength(128)]
    public string FullName { get; set; } = string.Empty;


    [Required] public StaffRole Role { get; set; } = StaffRole.Admin;

    // ── Navigation properties ──────────────────────────────────────────────
    public ICollection<Ticket> AssignedTickets { get; set; } = [];
    public ICollection<AssetHistoryLog> PerformedActions { get; set; } = [];
    public ICollection<KnowledgeArticle> AuthoredArticles { get; set; } = [];
}
