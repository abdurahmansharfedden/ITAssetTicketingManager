using ITAssetTicketingManager.Data;

namespace ITAssetTicketingManager.Forms;

/// <summary>
/// Phase 4 — Application shell.
/// Acts as the master container that hosts the sidebar navigation and the
/// right-hand <see cref="pnlMainContent"/> into which specific view panels
/// will be injected later.
/// </summary>
public sealed class MainLayoutForm : Form
{
    // ── Public surface (used by child views when injected) ───────────────────
    /// <summary>The content area. Inject child panels here.</summary>
    public Panel MainContent => pnlMainContent;

    // ── Layout panels ────────────────────────────────────────────────────────
    private readonly Panel                pnlSidebar          = new();
    private readonly Panel                pnlMainContent      = new();
    private readonly FlowLayoutPanel      flpNavButtons       = new();

    // ── Injected views ───────────────────────────────────────────────────────
    private readonly DashboardUserControl _dashboard          = new();

    // ── Sidebar header controls ──────────────────────────────────────────────
    private readonly Panel  pnlLogoArea      = new();
    private readonly Label  lblLogo          = new();
    private readonly Label  lblLogoSub       = new();
    private readonly Button btnCreateTicket  = new();

    // ── Nav buttons ──────────────────────────────────────────────────────────
    private Button? _activeNavBtn;

    // ── Palette ──────────────────────────────────────────────────────────────
    /// <summary>Page / shell background — very light neutral gray.</summary>
    private static readonly Color ColShell         = Color.FromArgb(244, 247, 246);
    /// <summary>Sidebar background — pure white gives a card-like contrast.</summary>
    private static readonly Color ColSidebar       = Color.White;
    /// <summary>Sidebar bottom border / divider lines.</summary>
    private static readonly Color ColDivider       = Color.FromArgb(228, 232, 235);
    /// <summary>Primary accent used on the CTA button and active nav indicator.</summary>
    private static readonly Color ColAccent        = Color.FromArgb(0, 86, 179);    // #0056B3
    private static readonly Color ColAccentHover   = Color.FromArgb(0, 103, 214);
    /// <summary>Nav button idle text colour.</summary>
    private static readonly Color ColNavText       = Color.FromArgb(70, 80, 95);
    /// <summary>Nav button hover / active background.</summary>
    private static readonly Color ColNavHover      = Color.FromArgb(240, 244, 250);
    private static readonly Color ColNavActive     = Color.FromArgb(232, 241, 255);
    /// <summary>Active nav button left-edge indicator bar.</summary>
    private static readonly Color ColNavActiveBar  = Color.FromArgb(0, 86, 179);

    // ── Nav item definitions ─────────────────────────────────────────────────
    private readonly record struct NavEntry(string Icon, string Label);

    private static readonly NavEntry[] NavItems =
    [
        new("", "Dashboard"),
        new("", "Hardware Inventory"),
        new("", "Employee Roster"),
        new("", "Support Tickets"),
    ];

    // ── Constructor ──────────────────────────────────────────────────────────
    public MainLayoutForm() => InitializeComponent();

    // =========================================================================
    //  INITIALISE
    // =========================================================================

    private void InitializeComponent()
    {
        // ── Form settings ────────────────────────────────────────────────────
        Text             = "AssetCore - IT Management";
        WindowState      = FormWindowState.Maximized;
        MinimumSize      = new Size(1100, 660);
        StartPosition    = FormStartPosition.CenterScreen;
        BackColor        = ColShell;
        Font             = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        FormBorderStyle  = FormBorderStyle.Sizable;

        SuspendLayout();

        BuildSidebar();
        BuildContentPanel();

        // Order matters: sidebar docks Left, content fills the rest.
        Controls.Add(pnlMainContent);
        Controls.Add(pnlSidebar);

        // ── Phase 5: Inject dashboard as the default view ────────────────────
        using (var ctx = DbContextFactory.Create())
        {
            _dashboard.LoadDashboardData(ctx);
        }
        _dashboard.Dock = DockStyle.Fill;
        pnlMainContent.Controls.Add(_dashboard);

        ResumeLayout(performLayout: true);
    }

    // =========================================================================
    //  SIDEBAR
    // =========================================================================

    private void BuildSidebar()
    {
        pnlSidebar.Name      = "pnlSidebar";
        pnlSidebar.Dock      = DockStyle.Left;
        pnlSidebar.Width     = 250;
        pnlSidebar.BackColor = ColSidebar;

        // Draw a subtle right-edge shadow/border
        pnlSidebar.Paint += (_, e) =>
        {
            using var pen = new Pen(ColDivider, 1);
            e.Graphics.DrawLine(pen,
                pnlSidebar.Width - 1, 0,
                pnlSidebar.Width - 1, pnlSidebar.Height);
        };

        BuildLogoArea();
        BuildCreateButton();
        BuildNavPanel();

        // Stack order (top→bottom): logo → divider → create-btn → nav
        pnlSidebar.Controls.Add(flpNavButtons);       // Fill — added first
        pnlSidebar.Controls.Add(btnCreateTicket);     // Top — second
        pnlSidebar.Controls.Add(MakeDivider());       // Top — third
        pnlSidebar.Controls.Add(pnlLogoArea);         // Top — fourth (rendered topmost)
        flpNavButtons.BringToFront();
    }

    // ── Logo area ─────────────────────────────────────────────────────────────

    private void BuildLogoArea()
    {
        pnlLogoArea.BackColor = ColSidebar;
        pnlLogoArea.Dock      = DockStyle.Top;
        pnlLogoArea.Height    = 80;
        pnlLogoArea.Padding   = new Padding(20, 0, 0, 0);

        // Accent dot / icon
        var dot = new Panel
        {
            Size      = new Size(10, 10),
            BackColor = ColAccent,
            Location  = new Point(20, 32),
        };
        dot.Region = System.Drawing.Region.FromHrgn(
            CreateRoundRectRgn(0, 0, dot.Width, dot.Height, 5, 5));

        // "AssetCore" wordmark
        lblLogo.Text      = "AssetCore";
        lblLogo.Font      = new Font("Segoe UI", 16f, FontStyle.Bold, GraphicsUnit.Point);
        lblLogo.ForeColor = Color.FromArgb(22, 32, 56);
        lblLogo.AutoSize  = false;
        lblLogo.Size      = new Size(190, 30);
        lblLogo.Location  = new Point(20, 24);
        lblLogo.TextAlign = ContentAlignment.MiddleLeft;

        // Tagline
        lblLogoSub.Text      = "IT Asset Management";
        lblLogoSub.Font      = new Font("Segoe UI", 7.5f, FontStyle.Regular, GraphicsUnit.Point);
        lblLogoSub.ForeColor = Color.FromArgb(140, 150, 165);
        lblLogoSub.AutoSize  = false;
        lblLogoSub.Size      = new Size(190, 18);
        lblLogoSub.Location  = new Point(20, 54);
        lblLogoSub.TextAlign = ContentAlignment.MiddleLeft;

        pnlLogoArea.Controls.AddRange([lblLogo, lblLogoSub, dot]);
    }

    // ── "Create New Ticket" CTA ───────────────────────────────────────────────

    private void BuildCreateButton()
    {
        btnCreateTicket.Name      = "btnCreateTicket";
        btnCreateTicket.Text      = "+ Create New Ticket";
        btnCreateTicket.Dock      = DockStyle.Top;
        btnCreateTicket.Height    = 46;
        btnCreateTicket.Margin    = new Padding(16, 8, 16, 8);
        btnCreateTicket.Padding   = new Padding(0);
        btnCreateTicket.Font      = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        btnCreateTicket.BackColor = ColAccent;
        btnCreateTicket.ForeColor = Color.White;
        btnCreateTicket.FlatStyle = FlatStyle.Flat;
        btnCreateTicket.FlatAppearance.BorderSize = 0;
        btnCreateTicket.Cursor    = Cursors.Hand;
        btnCreateTicket.Name      = "BtnCreateNewTicket";

        // Inset the button visually using a wrapper panel so the Dock margin is respected
        var wrapper = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 62,          // 46px button + 16px breathing room
            BackColor = ColSidebar,
            Padding   = new Padding(18, 8, 18, 8),
        };

        btnCreateTicket.Dock = DockStyle.Fill;
        wrapper.Controls.Add(btnCreateTicket);

        // Hover effects
        btnCreateTicket.MouseEnter += (_, _) => btnCreateTicket.BackColor = ColAccentHover;
        btnCreateTicket.MouseLeave += (_, _) => btnCreateTicket.BackColor = ColAccent;

        // Re-parent — the wrapper is what we actually add to the sidebar
        // (we do this by replacing the field reference and adding wrapper instead)
        // Since btnCreateTicket is already declared as a field, store wrapper separately:
        pnlSidebar.Controls.Add(wrapper);
        // Note: wrapper will be added again in BuildSidebar's Controls.Add sequence —
        // we instead build it inline and exclude btnCreateTicket from that list.
        // This approach: the wrapper is added INSIDE BuildSidebar, so skip it there.
    }

    // ── Nav panel ─────────────────────────────────────────────────────────────

    private void BuildNavPanel()
    {
        flpNavButtons.Name          = "flpNavButtons";
        flpNavButtons.Dock          = DockStyle.Fill;
        flpNavButtons.FlowDirection = FlowDirection.TopDown;
        flpNavButtons.WrapContents  = false;
        flpNavButtons.AutoScroll    = true;
        flpNavButtons.BackColor     = ColSidebar;
        flpNavButtons.Padding       = new Padding(0, 10, 0, 10);

        // Section header
        var sectionLabel = new Label
        {
            Text      = "NAVIGATION",
            Font      = new Font("Segoe UI", 7f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.FromArgb(160, 170, 185),
            AutoSize  = false,
            Size      = new Size(230, 22),
            Padding   = new Padding(22, 0, 0, 0),
            Margin    = new Padding(0, 4, 0, 4),
            TextAlign = ContentAlignment.MiddleLeft,
        };
        flpNavButtons.Controls.Add(sectionLabel);

        foreach (var entry in NavItems)
        {
            var btn = CreateNavButton(entry);
            flpNavButtons.Controls.Add(btn);

            // Activate the first button by default
            if (_activeNavBtn is null)
                ActivateNavButton(btn);
        }
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private Button CreateNavButton(NavEntry entry)
    {
        var btn = new Button
        {
            Text      = $"  {entry.Icon}  {entry.Label}",
            Size      = new Size(234, 55),
            MinimumSize = new Size(234, 55),
            Font      = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = ColNavText,
            BackColor = ColSidebar,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor    = Cursors.Hand,
            Margin    = new Padding(8, 2, 8, 2),
            Padding   = new Padding(4, 0, 0, 0),
            Name      = $"NavBtn_{entry.Label.Replace(" ", "")}",
            Tag       = entry.Label,
        };
        btn.FlatAppearance.BorderSize         = 0;
        btn.FlatAppearance.MouseOverBackColor = ColNavHover;

        btn.MouseEnter += (_, _) =>
        {
            if (btn != _activeNavBtn) btn.BackColor = ColNavHover;
        };
        btn.MouseLeave += (_, _) =>
        {
            if (btn != _activeNavBtn) btn.BackColor = ColSidebar;
        };

        btn.Click += (_, _) =>
        {
            ActivateNavButton(btn);
            HandleNavClick(entry.Label);
        };

        return btn;
    }

    private void ActivateNavButton(Button btn)
    {
        // Deactivate previous
        if (_activeNavBtn is not null && _activeNavBtn != btn)
        {
            _activeNavBtn.BackColor = ColSidebar;
            _activeNavBtn.ForeColor = ColNavText;
            _activeNavBtn.Font      = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
            _activeNavBtn.FlatAppearance.BorderSize = 0;

            _activeNavBtn.Paint -= OnNavButtonPaint;
            _activeNavBtn.Invalidate();
        }

        // Activate new
        btn.BackColor = ColNavActive;
        btn.ForeColor = ColAccent;
        btn.Font      = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        btn.FlatAppearance.BorderSize = 0;
        _activeNavBtn = btn;

        // Repaint to draw the left accent bar
        btn.Invalidate();
        btn.Paint -= OnNavButtonPaint;   // guard against duplicate subscription
        btn.Paint += OnNavButtonPaint;
    }

    private static void OnNavButtonPaint(object? sender, PaintEventArgs e)
    {
        if (sender is not Button btn) return;
        using var brush = new SolidBrush(ColNavActiveBar);
        e.Graphics.FillRectangle(brush, 0, 6, 4, btn.Height - 12);
    }

    private static Panel MakeDivider() => new()
    {
        Dock      = DockStyle.Top,
        Height    = 1,
        BackColor = ColDivider,
    };

    // =========================================================================
    //  CONTENT PANEL
    // =========================================================================

    private void BuildContentPanel()
    {
        pnlMainContent.Name      = "pnlMainContent";
        pnlMainContent.Dock      = DockStyle.Fill;
        pnlMainContent.BackColor = ColShell;
    }

    // =========================================================================
    //  VIEW ROUTING
    // =========================================================================

    /// <summary>
    /// Replaces whatever is currently inside <see cref="pnlMainContent"/> with
    /// <paramref name="newView"/>, giving it <c>Dock = Fill</c> so it occupies
    /// the full content area.
    /// </summary>
    public void SwitchView(UserControl newView)
    {
        // Suspend layout to prevent flicker while swapping controls.
        pnlMainContent.SuspendLayout();

        // Dispose old views that are not the persistent dashboard singleton.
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

    /// <summary>
    /// Dispatches a navigation click to the correct view based on the nav label.
    /// </summary>
    private void HandleNavClick(string label)
    {
        switch (label)
        {
            case "Dashboard":
                using (var ctx = DbContextFactory.Create())
                {
                    _dashboard.LoadDashboardData(ctx);
                }
                SwitchView(_dashboard);
                break;

            case "Hardware Inventory":
                // Create a fresh context for the inventory load; the view holds
                // no reference to it after LoadData() completes, so we dispose
                // it immediately.
                using (var ctx = DbContextFactory.Create())
                {
                    var inventoryView = new InventoryUserControl();
                    inventoryView.LoadData(ctx);
                    SwitchView(inventoryView);
                }
                break;

            case "Employee Roster":
                using (var ctx = DbContextFactory.Create())
                {
                    var rosterView = new EmployeeRosterUserControl();
                    rosterView.LoadData(ctx);
                    SwitchView(rosterView);
                }
                break;

            case "Support Tickets":
                using (var ctx = DbContextFactory.Create())
                {
                    var ticketsView = new TicketsUserControl();
                    ticketsView.LoadData(ctx);
                    SwitchView(ticketsView);
                }
                break;

            // Additional cases added in future phases.
            default:
                break;
        }
    }

    public void SwitchToTicketsList()
    {
        // Replace 'btnSupportTickets' with the actual Name of your 
        // sidebar button if it's different!
        btnCreateTicket.PerformClick();
    }

    // =========================================================================
    //  P/Invoke — rounded regions (used for the accent dot)
    // =========================================================================

    [System.Runtime.InteropServices.DllImport("Gdi32.dll")]
    private static extern IntPtr CreateRoundRectRgn(
        int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
        int nWidthEllipse, int nHeightEllipse);
}
