using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITAssetTicketingManager.Models;

/// <summary>
/// Immutable audit record describing a state transition or action performed on an <see cref="Asset"/>.
/// Records are created automatically inside <c>ApplicationDbContext.SaveChanges()</c>
/// whenever an Asset's <see cref="Asset.Status"/> property changes — no manual creation required.
/// They may also be written explicitly for non-status actions (assignments, notes, etc.).
/// </summary>
public class AssetHistoryLog
{
    public int Id { get; set; }

    // ── Required FKs ─────────────────────────────────────────────────────
    [Required]
    public int AssetId { get; set; }

    [ForeignKey(nameof(AssetId))]
    public Asset Asset { get; set; } = null!;

    [Required]
    public int PerformedByStaffId { get; set; }

    [ForeignKey(nameof(PerformedByStaffId))]
    public Staff PerformedByStaff { get; set; } = null!;

    /// <summary>UTC timestamp recorded at the moment the log entry is created.</summary>
    [Required]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>Short action descriptor, e.g. "StatusChange", "Assignment", "ManualNote".</summary>
    [Required, MaxLength(64)]
    public string ActionType { get; set; } = string.Empty;

    /// <summary>Serialised representation of the field value before the change (nullable for create actions).</summary>
    [MaxLength(512)]
    public string? PreviousState { get; set; }

    /// <summary>Serialised representation of the field value after the change.</summary>
    [MaxLength(512)]
    public string? NewState { get; set; }

    /// <summary>Free-text note; automatically populated by the audit interceptor.</summary>
    [MaxLength(1024)]
    public string? SystemNote { get; set; }
}
