using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

public partial class DashboardUserControl : UserControl
{
    // ── Palette ───────────────────────────────────────────────────────────────
    private static readonly Color ColShell       = Color.FromArgb(244, 247, 246);
    private static readonly Color ColCard        = Color.White;
    private static readonly Color ColBorder      = Color.FromArgb(228, 232, 235);
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColHeading     = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText     = Color.FromArgb(120, 130, 148);
    private static readonly Color ColStatVal     = Color.FromArgb(18, 24, 40);

    private static readonly Color[] ColCardAccents =
    [
        Color.FromArgb(0,   86, 179),
        Color.FromArgb(34, 197, 120),
        Color.FromArgb(245, 158,  11),
        Color.FromArgb(239,  68,  68),
    ];

    public DashboardUserControl()
    {
        InitializeComponent();
        ConfigureGrid();
        
        lblToday.Text = $"📅  {DateTime.Now:dddd, MMMM d, yyyy}";
        lblTitle.Text = $"Welcome back, {ITAssetTicketingManager.Security.SessionManager.CurrentUser?.FullName} ({ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role})";

        btnAddStaff.Visible = ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role == StaffRole.Admin;
    }

    private void ConfigureGrid()
    {
        gridActivity.BackgroundColor = ColCard;
        gridActivity.BorderStyle = BorderStyle.None;
        gridActivity.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridActivity.RowHeadersVisible = false;
        gridActivity.ReadOnly = true;
        gridActivity.AllowUserToAddRows = false;
        gridActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridActivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridActivity.ColumnHeadersVisible = false;
        
        gridActivity.RowTemplate.Height = 35;
        gridActivity.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        gridActivity.DefaultCellStyle.ForeColor = ColHeading;
        gridActivity.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 244, 250);
        gridActivity.DefaultCellStyle.SelectionForeColor = ColHeading;
        gridActivity.DefaultCellStyle.Padding = new Padding(4, 0, 0, 0);
        
        gridActivity.RowPrePaint += (_, e) => e.PaintParts &= ~DataGridViewPaintParts.Focus;
    }

    private void DrawCardBorder(object? sender, PaintEventArgs e)
    {
        if (sender is not Control ctrl) return;
        var r = new Rectangle(0, 0, ctrl.Width - 1, ctrl.Height - 1);
        using var pen = new Pen(ColBorder, 1);
        e.Graphics.DrawRectangle(pen, r);
    }

    private void DrawStatCardBorder1(object? sender, PaintEventArgs e) { DrawCardBorder(sender, e); using var bar = new SolidBrush(ColCardAccents[0]); e.Graphics.FillRectangle(bar, 0, 0, 4, ((Control)sender!).Height); }
    private void DrawStatCardBorder2(object? sender, PaintEventArgs e) { DrawCardBorder(sender, e); using var bar = new SolidBrush(ColCardAccents[1]); e.Graphics.FillRectangle(bar, 0, 0, 4, ((Control)sender!).Height); }
    private void DrawStatCardBorder3(object? sender, PaintEventArgs e) { DrawCardBorder(sender, e); using var bar = new SolidBrush(ColCardAccents[2]); e.Graphics.FillRectangle(bar, 0, 0, 4, ((Control)sender!).Height); }
    private void DrawStatCardBorder4(object? sender, PaintEventArgs e) { DrawCardBorder(sender, e); using var bar = new SolidBrush(ColCardAccents[3]); e.Graphics.FillRectangle(bar, 0, 0, 4, ((Control)sender!).Height); }

    public void LoadDashboardData(ApplicationDbContext context)
    {
        RefreshAnalytics(context);
        RefreshDailyTasks(context);
    }

    public void RefreshAnalytics(ApplicationDbContext context)
    {
        int totalAssets   = context.Assets.Count();
        int inStorage     = context.Assets.Count(a => a.Status == AssetStatus.Storage);
        
        var role = ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role;
        var ticketQuery = context.Tickets.Where(t => t.Status == TicketStatus.Open);
        if (role == StaffRole.HardwareSpecialist)
            ticketQuery = ticketQuery.Where(t => t.Category == TicketCategory.Hardware);
        else if (role == StaffRole.NetworkSpecialist)
            ticketQuery = ticketQuery.Where(t => t.Category == TicketCategory.Network);
        else if (role == StaffRole.SoftwareSpecialist)
            ticketQuery = ticketQuery.Where(t => t.Category == TicketCategory.Software);
            
        int openTickets   = ticketQuery.Count();
        int employeeCount = context.Employees.Count();

        lblTotalAssets.Text = totalAssets.ToString("N0");
        lblInStorage.Text   = inStorage.ToString("N0");
        lblOpenTickets.Text = openTickets.ToString("N0");
        lblEmployees.Text   = employeeCount.ToString("N0");

        var urgentTickets = context.Tickets
            .AsNoTracking()
            .Include(t => t.RequesterEmployee)
            .Where(t => t.Status == TicketStatus.Open && (t.Priority == TicketPriority.High || t.Priority == TicketPriority.Critical))
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.CreatedAt)
            .Take(10)
            .ToList();

        if (urgentTickets.Count == 0)
        {
            gridActivity.Visible = false;
            lblNoActivity.Visible = true;
        }
        else
        {
            gridActivity.Visible = true;
            lblNoActivity.Visible = false;
            
            var feedData = urgentTickets.Select(t => new
            {
                Icon = t.Priority == TicketPriority.Critical ? "🔥" : "⚠️",
                Title = $"#{t.Id} {t.Title}",
                Requester = t.RequesterEmployee?.FullName ?? "Unknown"
            }).ToList();

            gridActivity.DataSource = feedData;
            gridActivity.Columns["Icon"]!.FillWeight = 10;
            gridActivity.Columns["Title"]!.FillWeight = 50;
            gridActivity.Columns["Requester"]!.FillWeight = 40;
            gridActivity.ClearSelection();
        }
    }

    public void RefreshDailyTasks(ApplicationDbContext context)
    {
        chkTasks.Items.Clear();

        var role = ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role;
        var ticketQuery = context.Tickets.Where(t => t.Status == TicketStatus.Open);
        if (role == StaffRole.HardwareSpecialist)
            ticketQuery = ticketQuery.Where(t => t.Category == TicketCategory.Hardware);
        else if (role == StaffRole.NetworkSpecialist)
            ticketQuery = ticketQuery.Where(t => t.Category == TicketCategory.Network);
        else if (role == StaffRole.SoftwareSpecialist)
            ticketQuery = ticketQuery.Where(t => t.Category == TicketCategory.Software);
            
        int openTickets = ticketQuery.Count();
        int unassignedStorage = context.Assets.Count(a => a.Status == AssetStatus.Storage && a.AssignedEmployeeId == null);
        int itemsInRepair = context.Assets.Count(a => a.Status == AssetStatus.InRepair);

        if (openTickets > 0)
            chkTasks.Items.Add($"Review {openTickets} open support ticket(s)", false);
        else
            chkTasks.Items.Add("Inbox Zero! No open tickets.", true);

        if (unassignedStorage > 0)
            chkTasks.Items.Add($"Audit {unassignedStorage} unassigned asset(s) in storage", false);

        if (itemsInRepair > 0)
            chkTasks.Items.Add($"Follow up on {itemsInRepair} device(s) currently in repair", false);

        chkTasks.Items.Add("Review upcoming hardware warranty expirations", false);
        chkTasks.Items.Add("Run daily PostgreSQL backup script", false);
    }

    private void btnAddStaff_Click(object? sender, EventArgs e)
    {
        using var ctx = ITAssetTicketingManager.Data.DbContextFactory.Create();
        using var form = new StaffEntryForm(ctx);
        form.ShowDialog();
    }

    private void btnAddStaff_MouseEnter(object? sender, EventArgs e) => btnAddStaff.BackColor = ColAccentHover;
    private void btnAddStaff_MouseLeave(object? sender, EventArgs e) => btnAddStaff.BackColor = ColAccent;

    private void split_HandleCreated(object? sender, EventArgs e)
    {
        split.Panel1MinSize = 200;
        split.Panel2MinSize = 180;
        int dist = (int)(split.Width * 0.70);
        if (dist > split.Panel1MinSize) split.SplitterDistance = dist;
    }
}
