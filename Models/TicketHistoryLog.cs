using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ITAssetTicketingManager.Models;

/// <summary>
/// Immutable audit record describing a state transition or action performed on a <see cref="Ticket"/>.
/// Records are created automatically inside <c>ApplicationDbContext.SaveChanges()</c>
/// whenever a Ticket's <see cref="Ticket.Status"/> property changes.
/// </summary>
public class TicketHistoryLog
{
    public int Id { get; set; }

    [Required]
    public int TicketId { get; set; }

    [ForeignKey(nameof(TicketId))]
    public Ticket Ticket { get; set; } = null!;

    [Required]
    public int PerformedByStaffId { get; set; }

    [ForeignKey(nameof(PerformedByStaffId))]
    public Staff PerformedByStaff { get; set; } = null!;

    [Required]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(64)]
    public string ActionType { get; set; } = string.Empty;

    [MaxLength(512)]
    public string? PreviousState { get; set; }

    [MaxLength(512)]
    public string? NewState { get; set; }

    [MaxLength(1024)]
    public string? SystemNote { get; set; }
}
