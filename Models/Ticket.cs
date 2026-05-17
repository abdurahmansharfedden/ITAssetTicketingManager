using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITAssetTicketingManager.Models;

/// <summary>
/// Represents a support ticket raised by an employee and triaged/resolved by IT staff.
/// </summary>
public class Ticket
{
    public int Id { get; set; }

    [Required, MaxLength(256)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public TicketCategory Category { get; set; }

    [Required]
    public TicketStatus Status { get; set; } = TicketStatus.Open;

    [Required]
    public TicketPriority Priority { get; set; } = TicketPriority.Low;

    public string ExpectedResolutionTime { get; set; } = string.Empty;

    /// <summary>UTC timestamp set automatically at creation time.</summary>
    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ── Required FK: every ticket must have a requester ───────────────────
    [Required]
    public int RequesterEmployeeId { get; set; }

    [ForeignKey(nameof(RequesterEmployeeId))]
    public Employee RequesterEmployee { get; set; } = null!;

    // ── Nullable FK: ticket may be unassigned initially ───────────────────
    public int? AssignedStaffId { get; set; }

    [ForeignKey(nameof(AssignedStaffId))]
    public Staff? AssignedStaff { get; set; }

    // ── Nullable FK: not all tickets are asset-related ────────────────────
    public int? RelatedAssetId { get; set; }

    [ForeignKey(nameof(RelatedAssetId))]
    public Asset? RelatedAsset { get; set; }
}
