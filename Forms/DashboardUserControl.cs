using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

/// <summary>
/// Phase 5 — Dashboard Overview.
/// Injected into <see cref="MainLayoutForm.MainContent"/> on startup.
/// Contains four KPI stat cards, a chart placeholder panel, and a daily-tasks
/// checklist — all styled programmatically with no designer file.
/// </summary>
public sealed class DashboardUserControl : UserControl
{
    // ── Palette (mirrors MainLayoutForm's light theme) ───────────────────────
    private static readonly Color ColShell       = Color.FromArgb(244, 247, 246);
    private static readonly Color ColCard        = Color.White;
    private static readonly Color ColBorder      = Color.FromArgb(228, 232, 235);
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColHeading     = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText     = Color.FromArgb(120, 130, 148);
    private static readonly Color ColStatVal     = Color.FromArgb(18, 24, 40);
    private static readonly Color ColTaskDone    = Color.FromArgb(140, 150, 165);

    // Accent colours per stat card (left border flash)
    private static readonly Color[] ColCardAccents =
    [
        Color.FromArgb(0,   86, 179),   // blue   – Total Assets
        Color.FromArgb(34, 197, 120),   // green  – Available
        Color.FromArgb(245, 158,  11),  // amber  – Active Tickets
        Color.FromArgb(239,  68,  68),  // red    – In Repair
    ];

    private readonly Label _lblTotalAssets = new();
    private readonly Label _lblInStorage   = new();
    private readonly Label _lblOpenTickets = new();
    private readonly Label _lblEmployees   = new();

    // ── Activity Feed State ──────────────────────────────────────────────────
    private readonly DataGridView _gridActivity = new();
    private readonly Label _lblNoActivity = new();

    // ── Task model ───────────────────────────────────────────────────────────
    private readonly record struct TaskItem(string Text, bool Done);

    private static readonly TaskItem[] Tasks =
    [
        new("Approve pending hardware requests",      false),
        new("Review high-priority open tickets",      false),
        new("Confirm laptop re-assignments (3)",      true),
        new("Update expired device warranties",       false),
        new("Run monthly asset audit report",         false),
    ];

    // ── Constructor ──────────────────────────────────────────────────────────
    public DashboardUserControl() => BuildDashboardUI();

    public void LoadDashboardData(ApplicationDbContext context)
    {
        // This calls both of your data engines at once
        RefreshAnalytics(context);
        RefreshDailyTasks(context);
    }

    // =========================================================================
    //  INITIALISE
    // =========================================================================

    private void BuildDashboardUI()
    {
        Dock      = DockStyle.Fill;
        BackColor = ColShell;
        Font      = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        AutoScroll = true;

        SuspendLayout();

        // Build from bottom up so Dock stacking works correctly.
        var (splitLeft, splitRight) = BuildBodySplit();

        // Wrap the two body panels into a single Fill panel
        var bodyPanel = new Panel { Dock = DockStyle.Fill, BackColor = ColShell };
        bodyPanel.Controls.Add(splitRight);  // Fill (first)
        bodyPanel.Controls.Add(splitLeft);   // Left (second)

        var statsRow = BuildStatsRow();
        var header   = BuildHeader();

        Controls.Add(bodyPanel);   // Fill — added first
        Controls.Add(statsRow);    // Top  — second
        Controls.Add(header);      // Top  — third (renders topmost)

        ResumeLayout(performLayout: true);
    }

    // =========================================================================
    //  HEADER
    // =========================================================================

    private Panel BuildHeader()
    {
        var pnl = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 72,
            BackColor = Color.Transparent,
            Padding   = new Padding(32, 0, 32, 0),
        };

        var title = new Label
        {
            Text      = $"Welcome back, {ITAssetTicketingManager.Security.SessionManager.CurrentUser?.FullName} ({ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role})",
            Font      = new Font("Segoe UI", 20f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColAccent,
            AutoSize  = false,
            Dock      = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
        };

        var rightFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.RightToLeft,
            AutoSize = true,
            WrapContents = false,
            Padding = new Padding(0, 20, 0, 0)
        };

        var todayLabel = new Label
        {
            Text      = $"📅  {DateTime.Now:dddd, MMMM d, yyyy}",
            Font      = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = ColSubText,
            AutoSize  = true,
            TextAlign = ContentAlignment.MiddleRight,
            Margin = new Padding(20, 5, 0, 0)
        };

        var btnAddStaff = new Button
        {
            Text = "＋ Add IT Staff",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point),
            BackColor = ColAccent,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Size = new Size(140, 32),
            Margin = new Padding(0)
        };
        btnAddStaff.FlatAppearance.BorderSize = 0;
        btnAddStaff.MouseEnter += (_, _) => btnAddStaff.BackColor = ColAccentHover;
        btnAddStaff.MouseLeave += (_, _) => btnAddStaff.BackColor = ColAccent;
        
        btnAddStaff.Click += (_, _) =>
        {
            using var ctx = ITAssetTicketingManager.Data.DbContextFactory.Create();
            using var form = new StaffEntryForm(ctx);
            form.ShowDialog();
        };

        if (ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role == ITAssetTicketingManager.Models.StaffRole.Admin)
        {
            btnAddStaff.Visible = true;
        }
        else
        {
            btnAddStaff.Visible = false;
        }

        rightFlow.Controls.Add(todayLabel);
        rightFlow.Controls.Add(btnAddStaff);

        pnl.Controls.Add(title);
        pnl.Controls.Add(rightFlow);
        return pnl;
    }

    // =========================================================================
    //  STAT CARDS ROW
    // =========================================================================

    private Panel BuildStatsRow()
    {
        // Outer wrapper provides horizontal padding around the grid
        var wrapper = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 130,
            BackColor = Color.Transparent,
            Padding   = new Padding(24, 0, 24, 0),
        };

        var grid = new TableLayoutPanel
        {
            Dock        = DockStyle.Fill,
            ColumnCount = 4,
            RowCount    = 1,
            BackColor   = Color.Transparent,
        };

        // Four equal columns
        for (int i = 0; i < 4; i++)
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        grid.Controls.Add(BuildStatCard("💻 Total Assets", _lblTotalAssets, "All registered hardware", ColCardAccents[0]), 0, 0);
        grid.Controls.Add(BuildStatCard("📦 Hardware in Storage", _lblInStorage, "Ready for deployment", ColCardAccents[1]), 1, 0);
        grid.Controls.Add(BuildStatCard("⚠️ Open Tickets", _lblOpenTickets, "Awaiting resolution", ColCardAccents[2]), 2, 0);
        grid.Controls.Add(BuildStatCard("👥 Active Employees", _lblEmployees, "Total roster count", ColCardAccents[3]), 3, 0);

        wrapper.Controls.Add(grid);
        return wrapper;
    }

    private static Panel BuildStatCard(string title, Label valueLbl, string subtitle, Color accentColor)
    {
        // Outer margin panel creates gutters between cards
        var margin = new Panel
        {
            Dock      = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding   = new Padding(6, 4, 6, 4),
        };

        // White card surface
        var surface = new Panel
        {
            Dock      = DockStyle.Fill,
            BackColor = ColCard,
            Padding   = new Padding(20, 14, 20, 14),
        };

        // 1px border via Paint event
        surface.Paint += (_, e) =>
        {
            var r = new Rectangle(0, 0, surface.Width - 1, surface.Height - 1);
            using var pen = new Pen(ColBorder, 1);
            e.Graphics.DrawRectangle(pen, r);

            // Left accent bar (4 px wide)
            using var bar = new SolidBrush(accentColor);
            e.Graphics.FillRectangle(bar, 0, 0, 4, surface.Height);
        };

        // Card title (small caps style)
        var titleLbl = new Label
        {
            Text      = title.ToUpperInvariant(),
            Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColSubText,
            AutoSize  = false,
            Dock      = DockStyle.Top,
            Height    = 22,
            TextAlign = ContentAlignment.BottomLeft,
        };

        // Big numeric value
        valueLbl.Text      = "0";
        valueLbl.Font      = new Font("Segoe UI", 30f, FontStyle.Bold, GraphicsUnit.Point);
        valueLbl.ForeColor = ColStatVal;
        valueLbl.AutoSize  = false;
        valueLbl.Dock      = DockStyle.Fill;
        valueLbl.TextAlign = ContentAlignment.MiddleLeft;
        valueLbl.UseCompatibleTextRendering = true;

        // Sub-caption
        var subLbl = new Label
        {
            Text      = subtitle,
            Font      = new Font("Segoe UI", 7.5f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = ColSubText,
            AutoSize  = false,
            Dock      = DockStyle.Bottom,
            Height    = 18,
            TextAlign = ContentAlignment.TopLeft,
        };

        surface.Controls.Add(valueLbl);    // Fill — first
        surface.Controls.Add(subLbl);      // Bottom
        surface.Controls.Add(titleLbl);    // Top

        margin.Controls.Add(surface);
        return margin;
    }

    // =========================================================================
    //  BODY — CHART LEFT + TASKS RIGHT
    // =========================================================================

    private (Panel left, Panel right) BuildBodySplit()
    {
        // ── Wrapper approach: left 70 %, right 30 % ──────────────────────────
        // We use a left-docked panel (70%) and a fill panel (30%) inside a
        // parent that tracks resize manually, OR we use a SplitContainer.
        // SplitContainer is simpler and reliable for a fixed-ratio split.

        var split = new SplitContainer
        {
            Dock             = DockStyle.Fill,
            Orientation      = Orientation.Vertical,
            IsSplitterFixed  = false,          // allow manual resize
            SplitterWidth    = 8,
            BackColor        = ColShell,
            //Panel1MinSize    = 200,
            //Panel2MinSize    = 180,
        };

        // Ratio is set after load so we can use the actual width
        split.SplitterMoved += (_, _) => { };   // suppress default cursor

        // We'll defer the distance calculation to the Load event
        split.HandleCreated += (_, _) =>
        {
            split.Panel1MinSize = 200;
            split.Panel2MinSize = 180;

            int dist = (int)(split.Width * 0.70);
            if (dist > split.Panel1MinSize)
                split.SplitterDistance = dist;
        };

        split.Panel1.BackColor = ColShell;
        split.Panel2.BackColor = ColShell;

        // Build contents
        BuildActivityFeedPanel(split.Panel1);
        BuildTasksPanel(split.Panel2);

        // Return dummy left/right panels — the SplitContainer IS the fill
        // We package it inside a transparent Fill panel returned as "splitLeft",
        // with an invisible zero-width "splitRight" placeholder.
        var container = new Panel { Dock = DockStyle.Fill, BackColor = ColShell, Padding = new Padding(24, 12, 24, 24) };
        container.Controls.Add(split);

        var dummy = new Panel { Dock = DockStyle.Left, Width = 0, BackColor = ColShell };

        return (dummy, container);
    }

    // ── Activity Feed ─────────────────────────────────────────────────────────

    private void BuildActivityFeedPanel(SplitterPanel host)
    {
        host.Padding = new Padding(0, 0, 6, 0);   // right gutter before splitter

        var card = MakeBodyCard();
        card.Name = "pnlActivityFeed";
        host.Controls.Add(card);

        // Section heading
        var heading = MakeSectionHeading("Recent System Activity");
        card.Controls.Add(heading);

        // Sub-caption
        var sub = new Label
        {
            Text      = "Latest asset lifecycle events",
            Font      = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = ColSubText,
            AutoSize  = false,
            Dock      = DockStyle.Top,
            Height    = 22,
            Padding   = new Padding(2, 0, 0, 0),
        };
        card.Controls.Add(sub);

        // Divider
        card.Controls.Add(MakeCardDivider());

        var spacer = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Color.Transparent };
        card.Controls.Add(spacer);

        // Grid
        _gridActivity.Name = "gridActivity";
        _gridActivity.Dock = DockStyle.Fill;
        _gridActivity.BackgroundColor = ColCard;
        _gridActivity.BorderStyle = BorderStyle.None;
        _gridActivity.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _gridActivity.RowHeadersVisible = false;
        _gridActivity.ReadOnly = true;
        _gridActivity.AllowUserToAddRows = false;
        _gridActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _gridActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        
        // Hide column headers for a cleaner list-like look
        _gridActivity.ColumnHeadersVisible = false;
        
        _gridActivity.RowTemplate.Height = 35;
        _gridActivity.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        _gridActivity.DefaultCellStyle.ForeColor = ColHeading;
        _gridActivity.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 244, 250);
        _gridActivity.DefaultCellStyle.SelectionForeColor = ColHeading;
        _gridActivity.DefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
        
        _gridActivity.RowPrePaint += (_, e) => e.PaintParts &= ~DataGridViewPaintParts.Focus;

        card.Controls.Add(_gridActivity);

        // "No activity" label (hidden by default)
        _lblNoActivity.Text = "No recent activity recorded.";
        _lblNoActivity.Font = new Font("Segoe UI", 9.5f, FontStyle.Italic, GraphicsUnit.Point);
        _lblNoActivity.ForeColor = ColSubText;
        _lblNoActivity.Dock = DockStyle.Fill;
        _lblNoActivity.TextAlign = ContentAlignment.MiddleCenter;
        _lblNoActivity.Visible = false;

        card.Controls.Add(_lblNoActivity);


    }

    // ── Tasks list ─────────────────────────────────────────────────────────────

    private void BuildTasksPanel(SplitterPanel host)
    {
        host.Padding = new Padding(6, 0, 0, 0);   // left gutter after splitter

        var card = MakeBodyCard();
        host.Controls.Add(card);

        // Section heading
        var heading = MakeSectionHeading("Daily Tasks");
        card.Controls.Add(heading);

        // Sub-caption (Updated to be generic, since tasks are now dynamic)
        var sub = new Label
        {
            Name = "lblTaskProgress",
            Text = "System-generated action items",
            Font = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = ColSubText,
            AutoSize = false,
            Dock = DockStyle.Top,
            Height = 22,
            Padding = new Padding(2, 0, 0, 0),
        };
        card.Controls.Add(sub);

        card.Controls.Add(MakeCardDivider());

        // --- NEW DYNAMIC LIST ---
        var chkTasks = new CheckedListBox
        {
            Name = "chkTasks",
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            BackColor = ColCard, // Changed to ColCard so it blends perfectly with the white panel
            ForeColor = ColHeading,
            Font = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point),
            CheckOnClick = true,
            ItemHeight = 35
        };

        // 1. Add a quick spacer so the checkboxes aren't crammed against the divider
        var spacer = new Panel { Dock = DockStyle.Top, Height = 12, BackColor = Color.Transparent };
        card.Controls.Add(spacer);

        // 2. Add the checklist
        card.Controls.Add(chkTasks);

        // 3. Force WinForms to respect the space taken by the headers!
        chkTasks.BringToFront();
    }

    private static Control BuildTaskItem(TaskItem task)
    {
        // Each task row is a panel with fixed height
        var row = new Panel
        {
            Size      = new Size(260, 46),
            BackColor = Color.Transparent,
            Margin    = new Padding(0, 0, 0, 6),
            Padding   = new Padding(4, 0, 4, 0),
        };

        var cb = new CheckBox
        {
            Text      = task.Text,
            Checked   = task.Done,
            Font      = task.Done
                            ? new Font("Segoe UI", 9.5f, FontStyle.Strikeout, GraphicsUnit.Point)
                            : new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = task.Done ? ColTaskDone : ColHeading,
            AutoSize  = false,
            Size      = new Size(252, 40),
            Location  = new Point(4, 4),
            Cursor    = Cursors.Hand,
            FlatStyle = FlatStyle.Flat,
        };

        // Toggle strikethrough on check
        cb.CheckedChanged += (_, _) =>
        {
            cb.Font = cb.Checked
                ? new Font("Segoe UI", 9.5f, FontStyle.Strikeout, GraphicsUnit.Point)
                : new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
            cb.ForeColor = cb.Checked ? ColTaskDone : ColHeading;
        };

        // Hover highlight on the row
        row.Paint += (_, e) =>
        {
            using var pen = new Pen(ColBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, row.Width - 1, row.Height - 1);
        };

        row.Controls.Add(cb);
        return row;
    }

    // =========================================================================
    //  SHARED CARD BUILDERS
    // =========================================================================

    /// <summary>Creates a white card panel that fills its host.</summary>
    private static Panel MakeBodyCard()
    {
        var card = new Panel
        {
            Dock      = DockStyle.Fill,
            BackColor = ColCard,
            Padding   = new Padding(24, 20, 24, 24),
        };

        card.Paint += (_, e) =>
        {
            using var pen = new Pen(ColBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        return card;
    }

    private static Label MakeSectionHeading(string text) => new()
    {
        Text      = text,
        Font      = new Font("Segoe UI", 13f, FontStyle.Bold, GraphicsUnit.Point),
        ForeColor = ColHeading,
        AutoSize  = false,
        Dock      = DockStyle.Top,
        Height    = 32,
        TextAlign = ContentAlignment.MiddleLeft,
    };

    private static Panel MakeCardDivider() => new()
    {
        Dock      = DockStyle.Top,
        Height    = 1,
        BackColor = ColBorder,
        Margin    = new Padding(0, 8, 0, 8),
    };

    // =========================================================================
    //  ANALYTICS ENGINE
    // =========================================================================

    public void RefreshAnalytics(ITAssetTicketingManager.Data.ApplicationDbContext context)
    {
        int totalAssets   = context.Assets.Count();
        int inStorage     = context.Assets.Count(a => a.Status == ITAssetTicketingManager.Models.AssetStatus.Storage);
        
        var role = ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role;
        var ticketQuery = context.Tickets.Where(t => t.Status == ITAssetTicketingManager.Models.TicketStatus.Open);
        if (role == ITAssetTicketingManager.Models.StaffRole.HardwareSpecialist)
            ticketQuery = ticketQuery.Where(t => t.Category == ITAssetTicketingManager.Models.TicketCategory.Hardware);
        else if (role == ITAssetTicketingManager.Models.StaffRole.NetworkSpecialist)
            ticketQuery = ticketQuery.Where(t => t.Category == ITAssetTicketingManager.Models.TicketCategory.Network);
        else if (role == ITAssetTicketingManager.Models.StaffRole.SoftwareSpecialist)
            ticketQuery = ticketQuery.Where(t => t.Category == ITAssetTicketingManager.Models.TicketCategory.Software);
            
        int openTickets   = ticketQuery.Count();
        int employeeCount = context.Employees.Count();

        _lblTotalAssets.Text = totalAssets.ToString("N0");
        _lblInStorage.Text   = inStorage.ToString("N0");
        _lblOpenTickets.Text = openTickets.ToString("N0");
        _lblEmployees.Text   = employeeCount.ToString("N0");

        // ── Activity Feed Data ──
        var recentLogs = context.AssetLogs
            .AsNoTracking()
            .Include(l => l.PerformedByStaff)
            .Include(l => l.Asset)
            .OrderByDescending(l => l.Timestamp)
            .Take(10)
            .ToList();

        if (recentLogs.Count == 0)
        {
            _gridActivity.Visible = false;
            _lblNoActivity.Visible = true;
        }
        else
        {
            _gridActivity.Visible = true;
            _lblNoActivity.Visible = false;
            
            var feedData = recentLogs.Select(l => new
            {
                Time  = l.Timestamp.ToLocalTime().ToString("HH:mm"),
                Event = $"[{l.Asset.AssetTag}] - {l.ActionType}",
                User  = l.PerformedByStaff.FullName
            }).ToList();

            _gridActivity.DataSource = feedData;
            
            if (_gridActivity.Columns.Count > 0)
            {
                _gridActivity.Columns["Time"]!.FillWeight  = 15;
                _gridActivity.Columns["Time"]!.DefaultCellStyle.ForeColor = ColSubText;
                
                _gridActivity.Columns["Event"]!.FillWeight = 55;
                _gridActivity.Columns["User"]!.FillWeight  = 30;
                _gridActivity.Columns["User"]!.DefaultCellStyle.ForeColor = ColSubText;
            }
        }
    }

    public void RefreshDailyTasks(ApplicationDbContext context)
    {
        // 1. Find the CheckedListBox we just created
        var chkTasks = this.Controls.Find("chkTasks", true).FirstOrDefault() as CheckedListBox;
        if (chkTasks == null) return;

        // 2. Clear out yesterday's tasks
        chkTasks.Items.Clear();

        // 3. Query the database for action items
        var role = ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role;
        var ticketQuery = context.Tickets.Where(t => t.Status == ITAssetTicketingManager.Models.TicketStatus.Open);
        if (role == ITAssetTicketingManager.Models.StaffRole.HardwareSpecialist)
            ticketQuery = ticketQuery.Where(t => t.Category == ITAssetTicketingManager.Models.TicketCategory.Hardware);
        else if (role == ITAssetTicketingManager.Models.StaffRole.NetworkSpecialist)
            ticketQuery = ticketQuery.Where(t => t.Category == ITAssetTicketingManager.Models.TicketCategory.Network);
        else if (role == ITAssetTicketingManager.Models.StaffRole.SoftwareSpecialist)
            ticketQuery = ticketQuery.Where(t => t.Category == ITAssetTicketingManager.Models.TicketCategory.Software);
            
        int openTickets = ticketQuery.Count();
        int unassignedStorage = context.Assets.Count(a => a.Status == AssetStatus.Storage && a.AssignedEmployeeId == null);
        int itemsInRepair = context.Assets.Count(a => a.Status == AssetStatus.InRepair);

        // 4. Dynamically build the task list based on the data

        // Ticket Task
        if (openTickets > 0)
            chkTasks.Items.Add($"Review {openTickets} open support ticket(s)", false);
        else
            chkTasks.Items.Add("Inbox Zero! No open tickets.", true); // Already checked off!

        // Storage Task
        if (unassignedStorage > 0)
            chkTasks.Items.Add($"Audit {unassignedStorage} unassigned asset(s) in storage", false);

        // Repair Task
        if (itemsInRepair > 0)
            chkTasks.Items.Add($"Follow up on {itemsInRepair} device(s) currently in repair", false);

        // Add a couple of standard daily compliance tasks
        chkTasks.Items.Add("Review upcoming hardware warranty expirations", false);
        chkTasks.Items.Add("Run daily PostgreSQL backup script", false);
    }
}
