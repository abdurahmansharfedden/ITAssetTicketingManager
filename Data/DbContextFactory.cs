using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ITAssetTicketingManager.Data;

/// <summary>
/// Provides a factory method to create a configured <see cref="ApplicationDbContext"/>
/// directly from <c>appsettings.json</c>, without a full DI container.
///
/// Usage inside a Form:
/// <code>
///   using var ctx = DbContextFactory.Create();
///   ctx.CurrentStaffId = _currentStaff.Id;
///   var tickets = ctx.Tickets.Include(...).ToList();
/// </code>
/// </summary>
public static class DbContextFactory
{
    private static IConfiguration? _configuration;

    /// <summary>
    /// Lazily builds the <see cref="IConfiguration"/> once from <c>appsettings.json</c>.
    /// </summary>
    private static IConfiguration Configuration => _configuration ??=
        new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

    /// <summary>
    /// Creates and returns a new <see cref="ApplicationDbContext"/> configured with the
    /// Npgsql provider and the connection string from <c>appsettings.json</c>.
    /// </summary>
    /// <remarks>
    /// The caller is responsible for disposing the returned context (prefer a
    /// <c>using</c> statement or <c>using var</c> declaration).
    /// </remarks>
    public static ApplicationDbContext Create()
    {
        string connectionString = Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is missing from appsettings.json.");

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        var context = new ApplicationDbContext(options);

        // Auto-inject the CurrentStaffId if a session exists
        if (ITAssetTicketingManager.Security.SessionManager.CurrentUser != null)
        {
            context.CurrentStaffId = ITAssetTicketingManager.Security.SessionManager.CurrentUser.Id;
        }

        return context;
    }
}
