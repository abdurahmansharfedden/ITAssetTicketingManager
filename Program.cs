using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Forms;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager;

/// <summary>
/// Application entry point.
///
/// Startup sequence:
///   1. Apply any pending EF Core migrations (creates the schema on first run).
///   2. Seed the database with realistic test data via <see cref="DatabaseSeeder"/>
///      (no-op if data already exists).
///   3. Dispose the bootstrap context completely before handing control to WinForms.
///   4. Launch the <see cref="MainLayoutForm"/> shell.
/// </summary>
static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // ── Bootstrap: migrate + seed (context disposed before UI starts) ──
        using (var context = DbContextFactory.Create())
        {
            // Apply any pending migrations automatically.
            // On first run this creates all tables; on subsequent runs it is a no-op
            // unless new migrations have been added.
            context.Database.Migrate();

            // Populate seed data. The seeder checks context.Staff.Any() internally,
            // so it is safe to call on every startup.
            DatabaseSeeder.Initialize(context);
        } // ← context.Dispose() called here, connection returned to pool

        using var context2 = DbContextFactory.Create();
        using var loginForm = new LoginForm(context2);
        if (loginForm.ShowDialog() == DialogResult.OK)
        {
            Application.Run(new MainLayoutForm());
        }
        else
        {
            Application.Exit();
        }
    }
}