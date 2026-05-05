using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Data;

/// <summary>
/// Central data context for the IT Asset &amp; Ticketing Manager.
///
/// All data is stored in static in-memory collections (List&lt;T&gt;).
/// Every <see cref="ApplicationDbContext"/> instance shares the same
/// underlying lists, so data persists for the lifetime of the process.
///
/// <see cref="CurrentStaffId"/> must be set after login so audit-trail
/// helper methods can attribute log entries to the correct staff member.
/// </summary>
public sealed class ApplicationDbContext : DbContext
{
    // ── Static backing stores (shared across all context instances) ────────

    private static readonly DbSet<Staff>             _staff             = new();
    private static readonly DbSet<Employee>          _employees         = new();
    private static readonly DbSet<Asset>             _assets            = new();
    private static readonly DbSet<Ticket>            _tickets           = new();
    private static readonly DbSet<AssetHistoryLog>   _assetLogs         = new();
    private static readonly DbSet<TicketHistoryLog>  _ticketLogs        = new();
    private static readonly DbSet<KnowledgeArticle>  _knowledgeArticles = new();

    // ── Public accessors ──────────────────────────────────────────────────

    public DbSet<Staff>             Staff             { get => _staff; set {} }
    public DbSet<Employee>          Employees         { get => _employees; set {} }
    public DbSet<Asset>             Assets            { get => _assets; set {} }
    public DbSet<Ticket>            Tickets           { get => _tickets; set {} }
    public DbSet<AssetHistoryLog>   AssetLogs         { get => _assetLogs; set {} }
    public DbSet<TicketHistoryLog>  TicketLogs        { get => _ticketLogs; set {} }
    public DbSet<KnowledgeArticle>  KnowledgeArticles { get => _knowledgeArticles; set {} }

    // ── Session context (set after login) ─────────────────────────────────

    /// <summary>
    /// ID of the staff member currently using the application.
    /// Must be assigned immediately after a successful login so audit
    /// helper methods can attribute log entries correctly.
    /// </summary>
    public int? CurrentStaffId { get; set; }

    // ── Construction ──────────────────────────────────────────────────────

    public ApplicationDbContext() { }

    // ── Audit-trail helpers ───────────────────────────────────────────────

    /// <summary>
    /// Logs a status change for an asset into the in-memory audit trail.
    /// Call this explicitly from the UI layer when an asset status is changed.
    /// </summary>
    public void LogAssetStatusChange(int assetId, AssetStatus previousStatus, AssetStatus newStatus)
    {
        if (previousStatus == newStatus) return;

        int staffId = CurrentStaffId
            ?? throw new InvalidOperationException(
                "ApplicationDbContext.CurrentStaffId must be set before logging changes.");

        AssetLogs.Add(new AssetHistoryLog
        {
            Id                 = AssetLogs.Count + 1,
            AssetId            = assetId,
            PerformedByStaffId = staffId,
            Timestamp          = DateTime.UtcNow,
            ActionType         = "StatusChange",
            PreviousState      = previousStatus.ToString(),
            NewState           = newStatus.ToString(),
            SystemNote         = $"Status changed from '{previousStatus}' to '{newStatus}'."
        });
    }

    /// <summary>
    /// Logs a status change for a ticket into the in-memory audit trail.
    /// Call this explicitly from the UI layer when a ticket status is changed.
    /// </summary>
    public void LogTicketStatusChange(int ticketId, TicketStatus previousStatus, TicketStatus newStatus)
    {
        if (previousStatus == newStatus) return;

        int staffId = CurrentStaffId
            ?? throw new InvalidOperationException(
                "ApplicationDbContext.CurrentStaffId must be set before logging changes.");

        TicketLogs.Add(new TicketHistoryLog
        {
            Id                 = TicketLogs.Count + 1,
            TicketId           = ticketId,
            PerformedByStaffId = staffId,
            Timestamp          = DateTime.UtcNow,
            ActionType         = "StatusChange",
            PreviousState      = previousStatus.ToString(),
            NewState           = newStatus.ToString(),
            SystemNote         = $"Status changed from '{previousStatus}' to '{newStatus}'."
        });
    }

    // ── SaveChanges (no-op for in-memory) ─────────────────────────────────

    public override int SaveChanges() => 0;
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(0);
}
