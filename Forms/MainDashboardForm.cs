using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

public partial class MainDashboardForm : Form
{
    private readonly Staff _currentStaff;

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

    private static readonly Color ColStatusOpen       = Color.FromArgb(255, 140, 130);
    private static readonly Color ColStatusInProgress = Color.FromArgb(255, 200, 80);
    private static readonly Color ColStatusResolved   = Color.FromArgb(100, 210, 140);

    private record NavItem(string Icon, string Label, string PageTitle, StaffRole[]? AllowedRoles = null);

    private readonly NavItem[] _navItems =
    [
        new("🎫", "Tickets",      "Support Tickets"),
        new("🖥",  "Inventory",   "Asset Inventory"),
        new("📋", "Audit Logs",   "Audit Logs", AllowedRoles: [StaffRole.Admin, StaffRole.HardwareSpecialist]),
        new("📚", "Knowledge Base", "Knowledge Base"),
    ];

    private Button? _activeNavButton;

    public MainDashboardForm(Staff loggedInStaff)
    {
        _currentStaff = loggedInStaff;
        InitializeComponent();

        _staffBadge.Text = $"{_currentStaff.FullName}  ·  {_currentStaff.Role}";
        _userChip.Text = $"👤  {_currentStaff.FullName}";

        InitializeNavigation();
        ConfigureGrid();
        
        _statusFilter.SelectedIndex = 0;
    }

    private void InitializeNavigation()
    {
        foreach (var item in _navItems)
        {
            if (item.AllowedRoles is { Length: > 0 } && !item.AllowedRoles.Contains(_currentStaff.Role))
                continue;

            _navPanel.Controls.Add(CreateNavButton(item));
        }

        var logoutBtn = CreateNavButton(new NavItem("🚪", "Log Out", ""), isLogout: true);
        logoutBtn.Click += (_, _) => Close();
        _navPanel.Controls.Add(logoutBtn);

        if (_navPanel.Controls.Count > 0 && _navPanel.Controls[0] is Button firstBtn)
            ActivateNavButton(firstBtn, _navItems[0]);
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
        btn.FlatAppearance.BorderSize = 0;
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

    private void NavigateTo(NavItem item)
    {
        _workspacePanel.Controls.Clear();

        switch (item.Label)
        {
            case "Tickets":
                _workspacePanel.Controls.Add(_ticketQueuePanel);
                LoadTickets();
                break;
            default:
                var lbl = new Label
                {
                    Text      = $"📂  {item.PageTitle}\n\nThis section is coming in a future phase.",
                    Font      = new Font("Segoe UI", 16f, FontStyle.Regular, GraphicsUnit.Point),
                    ForeColor = ColSubText,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock      = DockStyle.Fill,
                };
                _workspacePanel.Controls.Add(lbl);
                break;
        }
    }

    private void ConfigureGrid()
    {
        _ticketGrid.AutoGenerateColumns = false;

        _ticketGrid.Columns.AddRange(
            MakeCol("Id", "ID", 40, 25),
            MakeCol("Title", "TITLE", 280, 200),
            MakeCol("Category", "CATEGORY", 100, 70),
            MakeCol("Status", "STATUS", 100, 70),
            MakeCol("RequesterName", "REQUESTED BY", 140, 100),
            MakeCol("AssignedTo", "ASSIGNED TO", 140, 100),
            MakeCol("RelatedAsset", "ASSET", 120, 80),
            MakeCol("CreatedAt", "CREATED", 140, 90)
        );
    }

    private static DataGridViewTextBoxColumn MakeCol(string dataPropertyName, string headerText, int minWidth, int fillWeight = 100)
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

    private void LoadTickets()
    {
        _statusBar.Text = "Loading…";
        _refreshBtn.Enabled = false;

        try
        {
            using var ctx = DbContextFactory.Create();

            var query = ctx.Tickets
                           .Include(t => t.RequesterEmployee)
                           .Include(t => t.AssignedStaff)
                           .Include(t => t.RelatedAsset)
                           .AsQueryable();

            query = _currentStaff.Role switch
            {
                StaffRole.HardwareSpecialist => query.Where(t => t.Category == TicketCategory.Hardware),
                StaffRole.NetworkSpecialist => query.Where(t => t.Category == TicketCategory.Network),
                _ => query
            };

            string statusSel = _statusFilter.SelectedItem?.ToString() ?? "All";
            query = statusSel switch
            {
                "Open"        => query.Where(t => t.Status == TicketStatus.Open),
                "In Progress" => query.Where(t => t.Status == TicketStatus.InProgress),
                "Resolved"    => query.Where(t => t.Status == TicketStatus.Resolved),
                _             => query
            };

            var rows = query
                .OrderByDescending(t => t.CreatedAt)
                .Select(t => new TicketRow
                {
                    Id            = t.Id,
                    Title         = t.Title,
                    Category      = t.Category.ToString(),
                    Status        = t.Status.ToString(),
                    RequesterName = t.RequesterEmployee.FullName,
                    AssignedTo    = t.AssignedStaff != null ? t.AssignedStaff.FullName : "— Unassigned —",
                    RelatedAsset  = t.RelatedAsset != null ? t.RelatedAsset.AssetTag : string.Empty,
                    CreatedAt     = t.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"),
                })
                .ToList();

            _ticketGrid.DataSource = rows;
            ApplyGridRowStyling(_ticketGrid);
            _statusBar.Text = $"{rows.Count} ticket(s) shown";
        }
        catch (Exception ex)
        {
            _statusBar.ForeColor = Color.FromArgb(255, 85, 85);
            _statusBar.Text      = $"⚠  DB error: {ex.Message}";
        }
        finally
        {
            _refreshBtn.Enabled = true;
        }
    }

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

    private void _newTicketBtn_Click(object? sender, EventArgs e)
    {
        MessageBox.Show("The New Ticket form will be implemented in Phase 4.", "Coming Soon", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void _refreshBtn_Click(object? sender, EventArgs e) => LoadTickets();

    private void _statusFilter_SelectedIndexChanged(object? sender, EventArgs e) => LoadTickets();

    private void _topBar_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(ColSidebarBorder, 1);
        e.Graphics.DrawLine(pen, 0, _topBar.Height - 1, _topBar.Width, _topBar.Height - 1);
    }

    private void _splitContainer_Panel1_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(ColSidebarBorder, 1);
        e.Graphics.DrawLine(pen, _splitContainer.Panel1.Width - 1, 0, _splitContainer.Panel1.Width - 1, _splitContainer.Panel1.Height);
    }

    private void _toolbar_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(ColBorder, 1);
        e.Graphics.DrawLine(pen, 0, _toolbar.Height - 1, _toolbar.Width, _toolbar.Height - 1);
    }

    private void MakeToolbarButton_MouseLeave(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            if (btn == _newTicketBtn) btn.BackColor = ColAccent;
            else if (btn == _refreshBtn) btn.BackColor = ColGridHeader;
        }
    }

    private void MakeToolbarButton_MouseEnter(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            var backColor = btn.BackColor;
            btn.BackColor = Color.FromArgb(Math.Min(backColor.R + 20, 255), Math.Min(backColor.G + 20, 255), Math.Min(backColor.B + 30, 255));
        }
    }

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
