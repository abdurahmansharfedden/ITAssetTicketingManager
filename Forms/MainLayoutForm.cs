using ITAssetTicketingManager.Data;

namespace ITAssetTicketingManager.Forms;

public partial class MainLayoutForm : Form
{
    private readonly DashboardUserControl _dashboard = new();
    private Button? _activeNavBtn;

    public Panel MainContent => pnlMainContent;

    public MainLayoutForm()
    {
        InitializeComponent();
        ApplyCustomRendering();
        InitializeNavigation();

        // ── Phase 5: Inject dashboard as the default view ────────────────────
        using (var ctx = DbContextFactory.Create())
        {
            _dashboard.LoadDashboardData(ctx);
        }
        _dashboard.Dock = DockStyle.Fill;
        pnlMainContent.Controls.Add(_dashboard);
    }

    private void ApplyCustomRendering()
    {
        // P/Invoke rounded dot
        var dotRgn = CreateRoundRectRgn(0, 0, pnlDot.Width, pnlDot.Height, 5, 5);
        pnlDot.Region = System.Drawing.Region.FromHrgn(dotRgn);

        pnlSidebar.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(228, 232, 235), 1);
            e.Graphics.DrawLine(pen, pnlSidebar.Width - 1, 0, pnlSidebar.Width - 1, pnlSidebar.Height);
        };
    }

    private void InitializeNavigation()
    {
        // Register events for all Nav buttons
        var navButtons = new[] { btnNavDashboard, btnNavInventory, btnNavRoster, btnNavTickets, btnNavSettings, btnNavAuditTrail, btnNavLogout };
        foreach (var btn in navButtons)
        {
            btn.MouseEnter += NavBtn_MouseEnter;
            btn.MouseLeave += NavBtn_MouseLeave;
            btn.Click += NavBtn_Click;
        }

        if (ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role != ITAssetTicketingManager.Models.StaffRole.Admin)
        {
            btnNavSettings.Visible = false;
            btnNavAuditTrail.Visible = false;
        }

        ActivateNavButton(btnNavDashboard);
    }

    private void NavBtn_MouseEnter(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn != _activeNavBtn)
        {
            btn.BackColor = Color.FromArgb(240, 244, 250);
        }
    }

    private void NavBtn_MouseLeave(object? sender, EventArgs e)
    {
        if (sender is Button btn && btn != _activeNavBtn)
        {
            btn.BackColor = Color.White;
        }
    }

    private void NavBtn_Click(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            ActivateNavButton(btn);
            HandleNavClick(btn.Tag?.ToString() ?? "");
        }
    }

    private void ActivateNavButton(Button btn)
    {
        if (_activeNavBtn is not null && _activeNavBtn != btn)
        {
            _activeNavBtn.BackColor = Color.White;
            _activeNavBtn.ForeColor = Color.FromArgb(70, 80, 95);
            _activeNavBtn.Font = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
            _activeNavBtn.Paint -= OnNavButtonPaint;
            _activeNavBtn.Invalidate();
        }

        btn.BackColor = Color.FromArgb(232, 241, 255);
        btn.ForeColor = Color.FromArgb(0, 86, 179);
        btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        _activeNavBtn = btn;

        btn.Invalidate();
        btn.Paint -= OnNavButtonPaint;
        btn.Paint += OnNavButtonPaint;
    }

    private void OnNavButtonPaint(object? sender, PaintEventArgs e)
    {
        if (sender is not Button btn) return;
        using var brush = new SolidBrush(Color.FromArgb(0, 86, 179));
        e.Graphics.FillRectangle(brush, 0, 6, 4, btn.Height - 12);
    }

    public void SwitchView(UserControl newView)
    {
        pnlMainContent.SuspendLayout();

        foreach (Control ctrl in pnlMainContent.Controls)
        {
            if (ctrl is UserControl uc && uc != _dashboard)
                uc.Dispose();
        }

        pnlMainContent.Controls.Clear();
        newView.Dock = DockStyle.Fill;
        pnlMainContent.Controls.Add(newView);
        pnlMainContent.ResumeLayout(performLayout: true);
    }

    private void HandleNavClick(string label)
    {
        switch (label)
        {
            case "Dashboard":
                using (var ctx = DbContextFactory.Create()) { _dashboard.LoadDashboardData(ctx); }
                SwitchView(_dashboard);
                break;
            case "Hardware Inventory":
                using (var ctx = DbContextFactory.Create())
                {
                    var view = new InventoryUserControl();
                    view.LoadData(ctx);
                    SwitchView(view);
                }
                break;
            case "Employee Roster":
                using (var ctx = DbContextFactory.Create())
                {
                    var view = new EmployeeRosterUserControl();
                    view.LoadData(ctx);
                    SwitchView(view);
                }
                break;
            case "Support Tickets":
                using (var ctx = DbContextFactory.Create())
                {
                    var view = new TicketsUserControl();
                    view.LoadData(ctx);
                    SwitchView(view);
                }
                break;
            case "Admin Settings":
                using (var ctx = DbContextFactory.Create())
                {
                    var view = new SettingsUserControl();
                    view.LoadData(ctx);
                    SwitchView(view);
                }
                break;
            case "Audit Trail":
                using (var ctx = DbContextFactory.Create())
                {
                    var view = new AuditTrailUserControl();
                    view.LoadData(ctx);
                    SwitchView(view);
                }
                break;
            case "Log Out":
                Application.Restart();
                break;
        }
    }

    public void SwitchToTicketsList()
    {
        btnCreateTicket.PerformClick();
    }

    private void btnCreateTicket_MouseEnter(object? sender, EventArgs e) => btnCreateTicket.BackColor = Color.FromArgb(0, 103, 214);
    private void btnCreateTicket_MouseLeave(object? sender, EventArgs e) => btnCreateTicket.BackColor = Color.FromArgb(0, 86, 179);

    [System.Runtime.InteropServices.DllImport("Gdi32.dll")]
    private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);
}
