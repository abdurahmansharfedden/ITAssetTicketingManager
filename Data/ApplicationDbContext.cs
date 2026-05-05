using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace ITAssetTicketingManager.Data;

/// <summary>
/// Central EF Core database context for the IT Asset &amp; Ticketing Manager.
///
/// KEY BEHAVIOURS
/// ──────────────
/// 1. Fluent API Configuration
///    All entity constraints, indexes, and relationships are configured here
///    (not via data-annotation attributes alone) for maximum control.
///
/// 2. Automated Audit Interception  ← CORE REQUIREMENT
///    <see cref="SaveChanges()"/> and <see cref="SaveChangesAsync"/> both call
///    <see cref="InterceptAssetStatusChanges"/> BEFORE writing to the DB.
///    This method inspects the ChangeTracker for any modified <see cref="Asset"/>
///    whose <see cref="Asset.Status"/> has changed, and automatically appends an
///    <see cref="AssetHistoryLog"/> record in the same transaction — zero manual
///    intervention required from the caller.
///
/// 3. Session Context
///    <see cref="CurrentStaffId"/> must be set after login so the audit interceptor
///    can attribute log entries to the correct staff member.
/// </summary>
public sealed class ApplicationDbContext : DbContext
{
    // ── DbSets ────────────────────────────────────────────────────────────

    public DbSet<Staff>             Staff             { get; set; } = null!;
    public DbSet<Employee>          Employees         { get; set; } = null!;
    public DbSet<Asset>             Assets            { get; set; } = null!;
    public DbSet<Ticket>            Tickets           { get; set; } = null!;
    public DbSet<AssetHistoryLog>   AssetLogs         { get; set; } = null!;
    public DbSet<TicketHistoryLog>  TicketLogs        { get; set; } = null!;
    public DbSet<KnowledgeArticle>  KnowledgeArticles { get; set; } = null!;

    // ── Session context (set after login) ─────────────────────────────────

    /// <summary>
    /// ID of the staff member currently using the application.
    /// Must be assigned immediately after a successful login so the audit
    /// interceptor can attribute <see cref="AssetHistoryLog"/> records correctly.
    /// </summary>
    public int? CurrentStaffId { get; set; }

    // ── Construction ──────────────────────────────────────────────────────

    // 1. The empty constructor for the Package Manager Console to use
    public ApplicationDbContext() { }

    // 2. The original constructor
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    // ── Database Connection ───────────────────────────────────────────────

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Only configure it if it hasn't been configured already
        if (!optionsBuilder.IsConfigured)
        {
            // Replace 'admin' with your actual PostgreSQL password if you changed it
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=ITManagerDB;Username=postgres;Password=admin");
        }
    }

    // ── Fluent API Model Configuration ────────────────────────────────────

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Staff ─────────────────────────────────────────────────────────
        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.HasIndex(s => s.Username)
                  .IsUnique()
                  .HasDatabaseName("IX_Staff_Username");

            entity.Property(s => s.Username).HasMaxLength(64).IsRequired();
            entity.Property(s => s.PasswordHash).HasMaxLength(256).IsRequired();
            entity.Property(s => s.FullName).HasMaxLength(128).IsRequired();
            entity.Property(s => s.Role)
                  .HasConversion<string>()   // store as text for readability
                  .IsRequired();
        });

        // ── Employee ──────────────────────────────────────────────────────
        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasIndex(e => e.Email)
                  .IsUnique()
                  .HasDatabaseName("IX_Employee_Email");

            entity.Property(e => e.FullName).HasMaxLength(128).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
            entity.Property(e => e.Department).HasMaxLength(128).IsRequired();
            entity.Property(e => e.PhoneNumber).HasMaxLength(32);
        });

        // ── Asset ─────────────────────────────────────────────────────────
        modelBuilder.Entity<Asset>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.HasIndex(a => a.AssetTag)
                  .IsUnique()
                  .HasDatabaseName("IX_Asset_AssetTag");

            entity.Property(a => a.AssetTag).HasMaxLength(32).IsRequired();
            entity.Property(a => a.MakeModel).HasMaxLength(256).IsRequired();
            entity.Property(a => a.Category).HasConversion<string>().IsRequired();
            entity.Property(a => a.Status).HasConversion<string>().IsRequired();

            // Asset → Employee (nullable, one-to-many)
            entity.HasOne(a => a.AssignedEmployee)
                  .WithMany(e => e.AssignedAssets)
                  .HasForeignKey(a => a.AssignedEmployeeId)
                  .OnDelete(DeleteBehavior.SetNull);   // unassign on employee delete
        });

        // ── Ticket ────────────────────────────────────────────────────────
        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Title).HasMaxLength(256).IsRequired();
            entity.Property(t => t.Description).IsRequired();
            entity.Property(t => t.Category).HasConversion<string>().IsRequired();
            entity.Property(t => t.Status).HasConversion<string>().IsRequired();
            entity.Property(t => t.CreatedAt).IsRequired();

            // Ticket → Employee (required — ticket must have a requester)
            entity.HasOne(t => t.RequesterEmployee)
                  .WithMany(e => e.SubmittedTickets)
                  .HasForeignKey(t => t.RequesterEmployeeId)
                  .OnDelete(DeleteBehavior.Restrict);  // cannot delete employee with tickets

            // Ticket → Staff (nullable — ticket may be unassigned)
            entity.HasOne(t => t.AssignedStaff)
                  .WithMany(s => s.AssignedTickets)
                  .HasForeignKey(t => t.AssignedStaffId)
                  .OnDelete(DeleteBehavior.SetNull);

            // Ticket → Asset (nullable)
            entity.HasOne(t => t.RelatedAsset)
                  .WithMany(a => a.RelatedTickets)
                  .HasForeignKey(t => t.RelatedAssetId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        // ── AssetHistoryLog ───────────────────────────────────────────────
        modelBuilder.Entity<AssetHistoryLog>(entity =>
        {
            entity.HasKey(l => l.Id);

            entity.Property(l => l.ActionType).HasMaxLength(64).IsRequired();
            entity.Property(l => l.PreviousState).HasMaxLength(512);
            entity.Property(l => l.NewState).HasMaxLength(512);
            entity.Property(l => l.SystemNote).HasMaxLength(1024);
            entity.Property(l => l.Timestamp).IsRequired();

            // Log → Asset (required; no cascade delete — preserve history)
            entity.HasOne(l => l.Asset)
                  .WithMany(a => a.HistoryLogs)
                  .HasForeignKey(l => l.AssetId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Log → Staff (required FK, but staff deletion sets FK to a sentinel or restrict)
            entity.HasOne(l => l.PerformedByStaff)
                  .WithMany(s => s.PerformedActions)
                  .HasForeignKey(l => l.PerformedByStaffId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ── TicketHistoryLog ──────────────────────────────────────────────
        modelBuilder.Entity<TicketHistoryLog>(entity =>
        {
            entity.HasKey(l => l.Id);

            entity.Property(l => l.ActionType).HasMaxLength(64).IsRequired();
            entity.Property(l => l.PreviousState).HasMaxLength(512);
            entity.Property(l => l.NewState).HasMaxLength(512);
            entity.Property(l => l.SystemNote).HasMaxLength(1024);
            entity.Property(l => l.Timestamp).IsRequired();

            // Log → Ticket (required; no cascade delete — preserve history)
            entity.HasOne(l => l.Ticket)
                  .WithMany()
                  .HasForeignKey(l => l.TicketId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Log → Staff
            entity.HasOne(l => l.PerformedByStaff)
                  .WithMany()
                  .HasForeignKey(l => l.PerformedByStaffId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ── KnowledgeArticle ──────────────────────────────────────────────
        modelBuilder.Entity<KnowledgeArticle>(entity =>
        {
            entity.HasKey(k => k.Id);

            entity.HasIndex(k => k.LinkedCategory)
                  .HasDatabaseName("IX_KnowledgeArticle_LinkedCategory");

            entity.Property(k => k.Title).HasMaxLength(256).IsRequired();
            entity.Property(k => k.Content).IsRequired();
            entity.Property(k => k.LinkedCategory).HasConversion<string>().IsRequired();
            entity.Property(k => k.LastUpdated).IsRequired();

            // Article → Staff (required author; restrict delete to preserve articles)
            entity.HasOne(k => k.AuthorStaff)
                  .WithMany(s => s.AuthoredArticles)
                  .HasForeignKey(k => k.AuthorStaffId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }

    // ── Audit Interception ────────────────────────────────────────────────

    /// <summary>
    /// Overrides <see cref="DbContext.SaveChanges()"/> to intercept Asset status
    /// changes and automatically create <see cref="AssetHistoryLog"/> records in
    /// the same atomic database transaction.
    /// </summary>
    public override int SaveChanges()
    {
        InterceptAssetStatusChanges();
        InterceptTicketStatusChanges();
        return base.SaveChanges();
    }

    /// <inheritdoc cref="SaveChanges()"/>
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        InterceptAssetStatusChanges();
        InterceptTicketStatusChanges();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Scans the <see cref="ChangeTracker"/> for modified <see cref="Asset"/> entries
    /// whose <see cref="Asset.Status"/> property has changed.
    /// For each such asset, a new <see cref="AssetHistoryLog"/> is added to the
    /// context so it is persisted in the same <c>SaveChanges</c> call.
    /// </summary>
    private void InterceptAssetStatusChanges()
    {
        // Collect all modified Asset entries from the change tracker.
        IEnumerable<EntityEntry<Asset>> changedAssets = ChangeTracker
            .Entries<Asset>()
            .Where(e => e.State == EntityState.Modified);

        foreach (EntityEntry<Asset> entry in changedAssets)
        {
            PropertyEntry<Asset, AssetStatus> statusProperty =
                entry.Property(a => a.Status);

            // Only generate a log entry if the Status value actually changed.
            if (!statusProperty.IsModified)
                continue;

            AssetStatus previousStatus = (AssetStatus)statusProperty.OriginalValue!;
            AssetStatus newStatus      = statusProperty.CurrentValue;

            if (previousStatus == newStatus)
                continue;

            // Resolve the staff ID — fall back to 0 if session context was not set.
            // In practice CurrentStaffId should always be assigned after login.
            int staffId = CurrentStaffId
                ?? throw new InvalidOperationException(
                    "ApplicationDbContext.CurrentStaffId must be set before calling SaveChanges " +
                    "when modifying Asset records. Set it immediately after login.");

            var log = new AssetHistoryLog
            {
                AssetId             = entry.Entity.Id,
                PerformedByStaffId  = staffId,
                Timestamp           = DateTime.UtcNow,
                ActionType          = "StatusChange",
                PreviousState       = previousStatus.ToString(),
                NewState            = newStatus.ToString(),
                SystemNote          = $"Status automatically changed from '{previousStatus}' " +
                                      $"to '{newStatus}' by the system audit interceptor."
            };

            AssetLogs.Add(log);
        }
    }

    /// <summary>
    /// Scans the <see cref="ChangeTracker"/> for modified <see cref="Ticket"/> entries
    /// whose <see cref="Ticket.Status"/> property has changed.
    /// For each such ticket, a new <see cref="TicketHistoryLog"/> is added to the
    /// context so it is persisted in the same <c>SaveChanges</c> call.
    /// </summary>
    private void InterceptTicketStatusChanges()
    {
        IEnumerable<EntityEntry<Ticket>> changedTickets = ChangeTracker
            .Entries<Ticket>()
            .Where(e => e.State == EntityState.Modified);

        foreach (EntityEntry<Ticket> entry in changedTickets)
        {
            PropertyEntry<Ticket, TicketStatus> statusProperty =
                entry.Property(t => t.Status);

            if (!statusProperty.IsModified)
                continue;

            TicketStatus previousStatus = (TicketStatus)statusProperty.OriginalValue!;
            TicketStatus newStatus      = statusProperty.CurrentValue;

            if (previousStatus == newStatus)
                continue;

            int staffId = CurrentStaffId
                ?? throw new InvalidOperationException(
                    "ApplicationDbContext.CurrentStaffId must be set before calling SaveChanges " +
                    "when modifying Ticket records. Set it immediately after login.");

            var log = new TicketHistoryLog
            {
                TicketId            = entry.Entity.Id,
                PerformedByStaffId  = staffId,
                Timestamp           = DateTime.UtcNow,
                ActionType          = "StatusChange",
                PreviousState       = previousStatus.ToString(),
                NewState            = newStatus.ToString(),
                SystemNote          = $"Status automatically changed from '{previousStatus}' " +
                                      $"to '{newStatus}' by the system audit interceptor."
            };

            TicketLogs.Add(log);
        }
    }
}
