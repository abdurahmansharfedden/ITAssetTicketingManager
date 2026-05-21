using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITAssetTicketingManager.Models;

/// <summary>
/// Represents a physical IT asset (workstation, server, peripheral, etc.).
/// <para>
/// AUDIT INTERCEPTION: Any modification to <see cref="Status"/> is automatically
/// detected in <c>ApplicationDbContext.SaveChanges()</c> and a corresponding
/// <see cref="AssetHistoryLog"/> record is created within the same transaction.
/// </para>
/// </summary>
public class Asset
{
    public int Id { get; set; }

    /// <summary>Unique human-readable tag printed/labelled on the physical device (e.g. "WS-0042").</summary>
    [Required, MaxLength(32)]
    public string AssetTag { get; set; } = string.Empty;

    [Required, MaxLength(256)]
    public string MakeModel { get; set; } = string.Empty;

    [Required]
    public AssetCategory Category { get; set; }

    [Required]
    public AssetStatus Status { get; set; }

    /// <summary>Stores JSON-serialized category-specific details.</summary>
    public string AdditionalDetails { get; set; } = string.Empty;

    // ── Nullable FK: asset may be unassigned ──────────────────────────────
    public int? AssignedEmployeeId { get; set; }

    [ForeignKey(nameof(AssignedEmployeeId))]
    public Employee? AssignedEmployee { get; set; }

    // ── Navigation properties ──────────────────────────────────────────────
    public ICollection<AssetHistoryLog> HistoryLogs { get; set; } = [];
    public ICollection<Ticket> RelatedTickets { get; set; } = [];
}
