using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

/// <summary>
/// The main application window shown after a successful login.
/// Hosts a fixed-width sidebar for navigation and a right-hand workspace.
/// Phase 3: Ticket Queue view is now fully implemented.
/// </summary>
public sealed class MainDashboardForm : Form
{
    // ── State ────────────────────────────────────────────────────────────────
    private readonly Staff _currentStaff;

    // ── Layout ───────────────────────────────────────────────────────────────
    private readonly SplitContainer  _splitContainer = new();

    // Left / sidebar
    private readonly Panel           _sidebarHeader  = new();
    private readonly Label           _appNameLabel   = new();
    private readonly Label           _staffBadge     = new();
    private readonly FlowLayoutPanel _navPanel       = new();

    // Right / top bar
    private readonly Panel           _topBar         = new();
    private readonly Label           _pageTitle      = new();

    // Right / workspace host
    private readonly Panel           _workspacePanel = new();

    // ── Ticket Queue controls (built once, reused on re-navigate) ────────────
    private Panel?           _ticketQueuePanel;
    private DataGridView?    _ticketGrid;
    private ComboBox?        _statusFilter;
    private Button?          _refreshBtn;
    private Label?           _statusBar;

    // ── Palette ─────────────────────────────────────────────────────────────
    private static readonly Color ColSidebar       = Color.FromArgb(22, 27, 41);
    private static readonly Color ColSidebarBorder = Color.FromArgb(40, 50, 72);
    private static readonly Color ColNavBtn        = Color.FromArgb(22, 27, 41);
    private static readonly Color ColNavBtnHover   = Color.FromArgb(38, 48, 72);
    private static readonly Color ColTopBar        = Color.FromArgb(26, 32, 48);
    private static readonly Color ColWorkspace     = Color.FromArgb(18, 22, 33);
    private static readonly Color ColToolbar       = Color.FromArgb(24, 30, 46);
    private static readonly Color ColGridHeader    = Color.FromArgb(30, 37, 56);
    private static readonly Color ColGridRow       = Color.FromArgb(22, 28, 42);
    private static readonly Color ColGridAlt       = Color.FromArgb(26, 33, 50);
    private static readonly Color ColGridSel       = Color.FromArgb(38, 80, 150);
    private static readonly Color ColText          = Color.FromArgb(220, 225, 235);
    private static readonly Color ColSubText       = Color.FromArgb(130, 140, 165);
    private static readonly Color ColAccent        = Color.FromArgb(56, 139, 255);
    private static readonly Color ColBorder        = Color.FromArgb(40, 50, 72);
    private static readonly Color ColBtnHover      = Color.FromArgb(38, 80, 150);

    // Row status colours
    private static readonly Color ColStatusOpen       = Color.FromArgb(255, 140, 130); // salmon-red
    private static readonly Color ColStatusInProgress = Color.FromArgb(255, 200, 80);  // amber
    private static readonly Color ColStatusResolved   = Color.FromArgb(100, 210, 140); // soft green

    // ── Nav items ────────────────────────────────────────────────────────────
    private record NavItem(string Icon, string Label, string PageTitle,
                           StaffRole[]? AllowedRoles = null);

    private readonly NavItem[] _navItems =
    [
        new("🎫", "Tickets",      "Support Tickets"),
        new("🖥",  "Inventory",   "Asset Inventory"),
        new("📋", "Audit Logs",   "Audit Logs",
            AllowedRoles: [StaffRole.Admin, StaffRole.HardwareSpecialist]),
        new("📚", "Knowledge Base", "Knowledge Base"),
    ];

    private Button? _activeNavButton;

    // ── Constructor ──────────────────────────────────────────────────────────
    public MainDashboardForm(Staff loggedInStaff)
    {
        _currentStaff = loggedInStaff;
        InitializeComponent();
    }

    // =========================================================================
    // INITIALISE
    // =========================================================================

    private void InitializeComponent()
    {
        Text          = "IT Asset & Ticketing Manager";
        Size          = new Size(1380, 820);
        MinimumSize   = new Size(1100, 640);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor     = ColWorkspace;
        Font          = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);

        BuildSidebar();
        BuildTopBar();
        BuildWorkspaceHost();
        BuildSplitContainer();

        Controls.Add(_splitContainer);
        _splitContainer.Dock = DockStyle.Fill;

        // Auto-navigate to Tickets on open
        if (_navPanel.Controls.Count > 0 && _navPanel.Controls[0] is Button firstBtn)
            ActivateNavButton(firstBtn, _navItems[0]);
    }

    // =========================================================================
    // SIDEBAR
    // =========================================================================

    private void BuildSidebar()
    {
        _sidebarHeader.BackColor = ColSidebar;
        _sidebarHeader.Height    = 78;
        _sidebarHeader.Dock      = DockStyle.Top;

        _appNameLabel.Text      = "IT Manager";
        _appNameLabel.Font      = new Font("Segoe UI", 13f, FontStyle.Bold, GraphicsUnit.Point);
        _appNameLabel.ForeColor = ColText;
        _appNameLabel.AutoSize  = true;
        _appNameLabel.Location  = new Point(16, 14);

        _staffBadge.Text      = $"{_currentStaff.FullName}  ·  {_currentStaff.Role}";
        _staffBadge.Font      = new Font("Segoe UI", 8f, FontStyle.Regular, GraphicsUnit.Point);
        _staffBadge.ForeColor = ColSubText;
        _staffBadge.AutoSize  = true;
        _staffBadge.Location  = new Point(16, 42);

        _sidebarHeader.Controls.AddRange(new Control[] { _appNameLabel, _staffBadge });

        _navPanel.BackColor     = ColSidebar;
        _navPanel.Dock          = DockStyle.Fill;
        _navPanel.FlowDirection = FlowDirection.TopDown;
        _navPanel.WrapContents  = false;
        _navPanel.Padding       = new Padding(10, 10, 10, 10);
        _navPanel.AutoScroll    = true;

        foreach (var item in _navItems)
        {
            if (item.AllowedRoles is { Length: > 0 } &&
                !item.AllowedRoles.Contains(_currentStaff.Role))
                continue;

            _navPanel.Controls.Add(CreateNavButton(item));
        }

        var logoutBtn = CreateNavButton(new NavItem("🚪", "Log Out", ""), isLogout: true);
        logoutBtn.Click += (_, _) => Close();
        _navPanel.Controls.Add(logoutBtn);
    }

    private Button CreateNavButton(NavItem item, bool isLogout = false)
    {
        var btn = new Button
        {
            Text      = $"  {item.Icon}   {item.Label}",
            Size      = new Size(200, 48),
            Font      = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = isLogout ? Color.FromArgb(255, 100, 100) : ColSubText,
            BackColor = ColNavBtn,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor    = Cursors.Hand,
            Margin    = new Padding(0, 2, 0, 2),
            Padding   = new Padding(8, 0, 0, 0),
            Name      = $"NavBtn_{item.Label.Replace(" ", "")}",
        };
        btn.FlatAppearance.BorderSize         = 0;
        btn.FlatAppearance.MouseOverBackColor = ColNavBtnHover;

        if (!isLogout)
            btn.Click += (_, _) => ActivateNavButton(btn, item);

        return btn;
    }

    private void ActivateNavButton(Button btn, NavItem item)
    {
        if (_activeNavButton is not null)
        {
            _activeNavButton.BackColor = ColNavBtn;
            _activeNavButton.ForeColor = ColSubText;
            _activeNavButton.Font      = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        }

        btn.BackColor    = ColNavBtnHover;
        btn.ForeColor    = ColAccent;
        btn.Font         = new Font("Segoe UI", 10.5f, FontStyle.Bold, GraphicsUnit.Point);
        _activeNavButton = btn;

        _pageTitle.Text = item.PageTitle;
        NavigateTo(item);
    }

    // =========================================================================
    // TOP BAR
    // =========================================================================

    private void BuildTopBar()
    {
        _topBar.BackColor = ColTopBar;
        _topBar.Dock      = DockStyle.Top;
        _topBar.Height    = 56;
        _topBar.Paint    += (_, e) =>
        {
            using var pen = new Pen(ColSidebarBorder, 1);
            e.Graphics.DrawLine(pen, 0, _topBar.Height - 1, _topBar.Width, _topBar.Height - 1);
        };

        _pageTitle.Font      = new Font("Segoe UI", 14f, FontStyle.Bold, GraphicsUnit.Point);
        _pageTitle.ForeColor = ColText;
        _pageTitle.AutoSize  = false;
        _pageTitle.Dock      = DockStyle.Left;
        _pageTitle.Width     = 500;
        _pageTitle.TextAlign = ContentAlignment.MiddleLeft;
        _pageTitle.Padding   = new Padding(20, 0, 0, 0);

        var userChip = new Label
        {
            Text      = $"👤  {_currentStaff.FullName}",
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = ColSubText,
            AutoSize  = false,
            Dock      = DockStyle.Right,
            Width     = 240,
            TextAlign = ContentAlignment.MiddleRight,
            Padding   = new Padding(0, 0, 20, 0),
        };

        _topBar.Controls.AddRange(new Control[] { _pageTitle, userChip });
    }

    // =========================================================================
    // WORKSPACE HOST
    // =========================================================================

    private void BuildWorkspaceHost()
    {
        _workspacePanel.BackColor = ColWorkspace;
        _workspacePanel.Dock      = DockStyle.Fill;
    }

    // =========================================================================
    // SPLIT CONTAINER ASSEMBLY
    // =========================================================================

    private void BuildSplitContainer()
    {
        _splitContainer.Orientation      = Orientation.Vertical;
        _splitContainer.SplitterDistance = 220;
        _splitContainer.IsSplitterFixed  = true;
        _splitContainer.Panel1MinSize    = 220;
        _splitContainer.SplitterWidth    = 1;
        _splitContainer.BackColor        = ColSidebar;

        _splitContainer.Panel1.BackColor = ColSidebar;
        _splitContainer.Panel1.Controls.Add(_navPanel);
        _splitContainer.Panel1.Controls.Add(_sidebarHeader);
        _splitContainer.Panel1.Paint += (_, e) =>
        {
            using var pen = new Pen(ColSidebarBorder, 1);
            e.Graphics.DrawLine(pen, _splitContainer.Panel1.Width - 1, 0,
                                     _splitContainer.Panel1.Width - 1,
                                     _splitContainer.Panel1.Height);
        };

        var rightContainer = new Panel { Dock = DockStyle.Fill, BackColor = ColWorkspace };
        rightContainer.Controls.Add(_workspacePanel);
        rightContainer.Controls.Add(_topBar);

        _splitContainer.Panel2.Controls.Add(rightContainer);
    }

    // =========================================================================
    // NAVIGATION ROUTER
    // =========================================================================

    private void NavigateTo(NavItem item)
    {
        _workspacePanel.Controls.Clear();

        switch (item.Label)
        {
            case "Tickets":
                ShowTicketQueue();
                break;

            default:
                ShowPlaceholder(item);
                break;
        }
    }

    private void ShowPlaceholder(NavItem item)
    {
        var lbl = new Label
        {
            Text      = $"📂  {item.PageTitle}\n\nThis section is coming in a future phase.",
            Font      = new Font("Segoe UI", 16f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = ColSubText,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock      = DockStyle.Fill,
        };
        _workspacePanel.Controls.Add(lbl);
    }

    // =========================================================================
    // TICKET QUEUE — BUILD
    // =========================================================================

    /// <summary>
    /// Builds the Ticket Queue panel on first navigation and reloads data
    /// on subsequent visits.
    /// </summary>
    private void ShowTicketQueue()
    {
        if (_ticketQueuePanel is null)
            BuildTicketQueuePanel();

        _workspacePanel.Controls.Add(_ticketQueuePanel);
        LoadTickets();
    }

    private void BuildTicketQueuePanel()
    {
        _ticketQueuePanel           = new Panel();
        _ticketQueuePanel.BackColor = ColWorkspace;
        _ticketQueuePanel.Dock      = DockStyle.Fill;

        // ── Toolbar ───────────────────────────────────────────────────────────
        var toolbar = new Panel
        {
            BackColor = ColToolbar,
            Dock      = DockStyle.Top,
            Height    = 54,
            Padding   = new Padding(12, 0, 12, 0),
        };
        toolbar.Paint += (_, e) =>
        {
            using var pen = new Pen(ColBorder, 1);
            e.Graphics.DrawLine(pen, 0, toolbar.Height - 1, toolbar.Width, toolbar.Height - 1);
        };

        // "New Ticket" button
        var newTicketBtn = MakeToolbarButton("＋  New Ticket", ColAccent, Color.White);
        newTicketBtn.Name   = "BtnNewTicket";
        newTicketBtn.Click += (_, _) => OnNewTicketClicked();

        // "Refresh" button
        _refreshBtn       = MakeToolbarButton("⟳  Refresh", ColGridHeader, ColText);
        _refreshBtn.Name  = "BtnRefresh";
        _refreshBtn.Click += (_, _) => LoadTickets();

        // Status filter ComboBox
        var filterLabel = new Label
        {
            Text      = "Filter:",
            ForeColor = ColSubText,
            Font      = new Font("Segoe UI", 9f, FontStyle.Regular, GraphicsUnit.Point),
            AutoSize  = false,
            Width     = 42,
            Height    = 34,
            TextAlign = ContentAlignment.MiddleRight,
        };

        _statusFilter = new ComboBox
        {
            DropDownStyle   = ComboBoxStyle.DropDownList,
            FlatStyle       = FlatStyle.Flat,
            BackColor       = ColGridHeader,
            ForeColor       = ColText,
            Font            = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point),
            Width           = 160,
            Height          = 34,
            Name            = "StatusFilterComboBox",
        };
        _statusFilter.Items.AddRange(["All", "Open", "In Progress", "Resolved"]);
        _statusFilter.SelectedIndex         = 0;
        _statusFilter.SelectedIndexChanged += (_, _) => LoadTickets();

        // Status bar (shows row count or error)
        _statusBar = new Label
        {
            Text      = "Loading…",
            ForeColor = ColSubText,
            Font      = new Font("Segoe UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point),
            AutoSize  = false,
            Dock      = DockStyle.Right,
            Width     = 300,
            TextAlign = ContentAlignment.MiddleRight,
        };

        // Arrange toolbar controls in a FlowLayoutPanel
        var flow = new FlowLayoutPanel
        {
            Dock          = DockStyle.Left,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents  = false,
            AutoSize      = true,
            Padding       = new Padding(0, 10, 0, 0),
        };
        flow.Controls.AddRange(new Control[] { newTicketBtn, _refreshBtn, filterLabel, _statusFilter });

        toolbar.Controls.AddRange(new Control[] { _statusBar, flow });

        // ── DataGridView ──────────────────────────────────────────────────────
        _ticketGrid = BuildTicketGrid();

        _ticketQueuePanel.Controls.Add(_ticketGrid);    // Fill (added first)
        _ticketQueuePanel.Controls.Add(toolbar);        // Top  (added second = on top visually)
    }

    private static Button MakeToolbarButton(string text, Color backColor, Color foreColor)
    {
        var btn = new Button
        {
            Text      = text,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = foreColor,
            BackColor = backColor,
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand,
            Height    = 34,
            AutoSize  = false,
            Width     = 130,
            Margin    = new Padding(0, 0, 8, 0),
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(
            Math.Min(backColor.R + 20, 255),
            Math.Min(backColor.G + 20, 255),
            Math.Min(backColor.B + 30, 255));
        return btn;
    }

    // =========================================================================
    // TICKET GRID — BUILD
    // =========================================================================

    private DataGridView BuildTicketGrid()
    {
        var grid = new DataGridView
        {
            Dock                          = DockStyle.Fill,
            Name                          = "TicketDataGridView",
            ReadOnly                      = true,
            AllowUserToAddRows            = false,
            AllowUserToDeleteRows         = false,
            AllowUserToResizeRows         = false,
            MultiSelect                   = false,
            SelectionMode                 = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode           = DataGridViewAutoSizeColumnsMode.Fill,
            AutoGenerateColumns           = false,
            RowHeadersVisible             = false,
            BorderStyle                   = BorderStyle.None,
            CellBorderStyle               = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor                     = ColBorder,
            BackgroundColor               = ColGridRow,
            EnableHeadersVisualStyles     = false,
            ScrollBars                    = ScrollBars.Both,
            ColumnHeadersHeightSizeMode   = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight           = 38,
        };

        // Default cell style
        grid.DefaultCellStyle.BackColor          = ColGridRow;
        grid.DefaultCellStyle.ForeColor          = ColText;
        grid.DefaultCellStyle.SelectionBackColor = ColGridSel;
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
        grid.DefaultCellStyle.Font               = new Font("Segoe UI", 9.5f);
        grid.DefaultCellStyle.Padding            = new Padding(6, 0, 6, 0);

        // Alternating row style
        grid.AlternatingRowsDefaultCellStyle.BackColor          = ColGridAlt;
        grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColGridSel;

        // Header style
        grid.ColumnHeadersDefaultCellStyle.BackColor  = ColGridHeader;
        grid.ColumnHeadersDefaultCellStyle.ForeColor  = ColSubText;
        grid.ColumnHeadersDefaultCellStyle.Font       = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding    = new Padding(6, 0, 0, 0);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColGridHeader;

        // Row height
        grid.RowTemplate.Height = 36;

        // ── Define columns manually ───────────────────────────────────────────
        grid.Columns.AddRange(
            MakeCol("Id",             "ID",               40,  fillWeight: 25),
            MakeCol("Title",          "TITLE",            280, fillWeight: 200),
            MakeCol("Category",       "CATEGORY",         100, fillWeight: 70),
            MakeCol("Status",         "STATUS",           100, fillWeight: 70),
            MakeCol("RequesterName",  "REQUESTED BY",     140, fillWeight: 100),
            MakeCol("AssignedTo",     "ASSIGNED TO",      140, fillWeight: 100),
            MakeCol("RelatedAsset",   "ASSET",            120, fillWeight: 80),
            MakeCol("CreatedAt",      "CREATED",          140, fillWeight: 90)
        );

        return grid;
    }

    private static DataGridViewTextBoxColumn MakeCol(
        string dataPropertyName, string headerText,
        int minWidth, int fillWeight = 100)
    {
        return new DataGridViewTextBoxColumn
        {
            DataPropertyName = dataPropertyName,
            HeaderText       = headerText,
            MinimumWidth     = minWidth,
            FillWeight       = fillWeight,
            SortMode         = DataGridViewColumnSortMode.Automatic,
        };
    }

    // =========================================================================
    // TICKET GRID — LOAD DATA (EF CORE)
    // =========================================================================

    /// <summary>
    /// Queries <see cref="ApplicationDbContext"/> for tickets, applies role-based
    /// filtering, projects to an anonymous display DTO, and binds to the grid.
    /// </summary>
    private void LoadTickets()
    {
        if (_ticketGrid is null || _statusFilter is null || _statusBar is null)
            return;

        _statusBar.Text      = "Loading…";
        _refreshBtn!.Enabled = false;

        try
        {
            using var ctx = DbContextFactory.Create();

            // Base query with eager-loaded navigation properties
            var query = ctx.Tickets
                           .Include(t => t.RequesterEmployee)
                           .Include(t => t.AssignedStaff)
                           .Include(t => t.RelatedAsset)
                           .AsQueryable();

            // ── Role-based filtering ─────────────────────────────────────────
            query = _currentStaff.Role switch
            {
                // HardwareSpecialists only see Hardware tickets
                StaffRole.HardwareSpecialist =>
                    query.Where(t => t.Category == TicketCategory.Hardware),

                // NetworkSpecialists only see Network tickets
                StaffRole.NetworkSpecialist =>
                    query.Where(t => t.Category == TicketCategory.Network),

                // Admin + Helpdesk see everything
                _ => query
            };

            // ── Status filter (ComboBox) ─────────────────────────────────────
            string statusSel = _statusFilter.SelectedItem?.ToString() ?? "All";
            query = statusSel switch
            {
                "Open"        => query.Where(t => t.Status == TicketStatus.Open),
                "In Progress" => query.Where(t => t.Status == TicketStatus.InProgress),
                "Resolved"    => query.Where(t => t.Status == TicketStatus.Resolved),
                _             => query
            };

            // ── Project to a flat display DTO ────────────────────────────────
            var rows = query
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TicketRow
                {
                    Id            = t.Id,
                    Title         = t.Title,
                    Category      = t.Category.ToString(),
                    Status        = t.Status.ToString(),
                    RequesterName = t.RequesterEmployee.FullName,
                    AssignedTo    = t.AssignedStaff != null
                                      ? t.AssignedStaff.FullName
                                      : "— Unassigned —",
                    RelatedAsset  = t.RelatedAsset != null
                                      ? t.RelatedAsset.AssetTag
                                      : string.Empty,
                    CreatedAt     = t.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                })
                .ToList();

            _ticketGrid.DataSource = rows;
            ApplyGridRowStyling(_ticketGrid);
            _statusBar.Text = $"{rows.Count} ticket(s) shown";
        }
        catch (Exception ex)
        {
            // Keep the grid showing stale data; surface error in the status bar
            _statusBar.ForeColor = Color.FromArgb(255, 85, 85);
            _statusBar.Text      = $"⚠  DB error: {ex.Message}";
        }
        finally
        {
            _refreshBtn!.Enabled = true;
        }
    }

    // =========================================================================
    // TICKET GRID — ROW STYLING
    // =========================================================================

    /// <summary>
    /// Colours each row based on the value of the "Status" cell so operators
    /// can triage at a glance without reading every word.
    /// </summary>
    private static void ApplyGridRowStyling(DataGridView grid)
    {
        foreach (DataGridViewRow row in grid.Rows)
        {
            if (row.DataBoundItem is not TicketRow ticket)
                continue;

            Color fore = ticket.Status switch
            {
                "Open"       => ColStatusOpen,
                "InProgress" => ColStatusInProgress,
                "Resolved"   => ColStatusResolved,
                _            => Color.FromArgb(220, 225, 235),
            };

            row.DefaultCellStyle.ForeColor          = fore;
            row.DefaultCellStyle.SelectionForeColor = fore;
        }
    }

    // =========================================================================
    // TICKET ACTIONS (stubs — expanded in Phase 4)
    // =========================================================================

    private void OnNewTicketClicked()
    {
        // TODO: Open NewTicketForm as a dialog in Phase 4
        MessageBox.Show(
            "The New Ticket form will be implemented in Phase 4.",
            "Coming Soon",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    // =========================================================================
    // DISPLAY DTO
    // =========================================================================

    /// <summary>
    /// A flat, bindable projection of a <see cref="Ticket"/> used as the
    /// <see cref="DataGridView"/> data source. Avoids exposing EF navigation
    /// properties (which would create unwanted extra columns).
    /// </summary>
    private sealed class TicketRow
    {
        public int    Id            { get; init; }
        public string Title         { get; init; } = string.Empty;
        public string Category      { get; init; } = string.Empty;
        public string Status        { get; init; } = string.Empty;
        public string RequesterName { get; init; } = string.Empty;
        public string AssignedTo    { get; init; } = string.Empty;
        public string RelatedAsset  { get; init; } = string.Empty;
        public string CreatedAt     { get; init; } = string.Empty;
    }
}
