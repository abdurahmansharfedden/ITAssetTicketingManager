using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Forms;

namespace ITAssetTicketingManager;

/// <summary>
/// Application entry point.
///
/// Startup sequence:
///   1. Seed in-memory collections with test data via <see cref="DatabaseSeeder"/>
///      (no-op if data already exists).
///   2. Launch the <see cref="MainLayoutForm"/> shell.
/// </summary>
static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // ── Bootstrap: seed in-memory data ──────────────────────────────────
        using (var context = DbContextFactory.Create())
        {
            // Populate seed data. The seeder checks context.Staff.Any() internally,
            // so it is safe to call on every startup.
            DatabaseSeeder.Initialize(context);
        }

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