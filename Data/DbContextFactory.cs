namespace ITAssetTicketingManager.Data;

/// <summary>
/// Provides a factory method to create a configured <see cref="ApplicationDbContext"/>.
///
/// Since all data is stored in static in-memory collections, the context
/// object is lightweight — it simply gives callers access to the shared lists.
///
/// Usage inside a Form:
/// <code>
///   using var ctx = DbContextFactory.Create();
///   var tickets = ctx.Tickets.ToList();
/// </code>
/// </summary>
public static class DbContextFactory
{
    /// <summary>
    /// Creates and returns a new <see cref="ApplicationDbContext"/>.
    /// The underlying data lives in static collections shared across all instances.
    /// </summary>
    public static ApplicationDbContext Create()
    {
        var context = new ApplicationDbContext();

        // Auto-inject the CurrentStaffId if a session exists
        if (ITAssetTicketingManager.Security.SessionManager.CurrentUser != null)
        {
            context.CurrentStaffId = ITAssetTicketingManager.Security.SessionManager.CurrentUser.Id;
        }

        return context;
    }
}
