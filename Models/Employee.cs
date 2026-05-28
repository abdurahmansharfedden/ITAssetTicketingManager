using System.ComponentModel.DataAnnotations;

namespace ITAssetTicketingManager.Models;

/// <summary>
/// Represents a company employee (the end-user).
/// Employees are not interactive users of this application — they are
/// referenced as asset owners and ticket requesters.
/// </summary>
public class Employee
{
    public int Id { get; set; }

    [Required, MaxLength(128)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(256), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(128)]
    public string Department { get; set; } = string.Empty;

    [Required, MaxLength(128)]
    public string JobTitle { get; set; } = string.Empty;

    [MaxLength(32)]
    public string? PhoneNumber { get; set; }

    // ── Navigation properties ──────────────────────────────────────────────
    public ICollection<Asset> AssignedAssets { get; set; } = [];
    public ICollection<Ticket> SubmittedTickets { get; set; } = [];
}
