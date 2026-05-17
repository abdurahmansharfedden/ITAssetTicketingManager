using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

public partial class TicketsUserControl : UserControl
{
    private static readonly Color ColShell       = Color.FromArgb(244, 247, 246);
    private static readonly Color ColCard        = Color.White;
    private static readonly Color ColBorder      = Color.FromArgb(228, 232, 235);
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColHeading     = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText     = Color.FromArgb(120, 130, 148);
    private static readonly Color ColHeaderBg    = Color.FromArgb(248, 249, 251);
    private static readonly Color ColRowSelect   = Color.FromArgb(240, 244, 250);

    public TicketsUserControl()
    {
        InitializeComponent();
        ConfigureGrid();
        
        if (ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role == StaffRole.Auditor)
        {
            btnCreate.Enabled = false;
            btnCreate.Text = "Read-Only Mode";
        }
    }

    private void ConfigureGrid()
    {
        gridTickets.BackgroundColor = ColCard;
        gridTickets.BorderStyle     = BorderStyle.None;
        gridTickets.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridTickets.GridColor       = Color.FromArgb(238, 242, 246);

        gridTickets.RowHeadersVisible = false;

        gridTickets.EnableHeadersVisualStyles                       = false;
        gridTickets.ColumnHeadersDefaultCellStyle.BackColor         = ColHeaderBg;
        gridTickets.ColumnHeadersDefaultCellStyle.ForeColor         = ColSubText;
        gridTickets.ColumnHeadersDefaultCellStyle.Font              = new Font("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Point);
        gridTickets.ColumnHeadersDefaultCellStyle.Padding           = new Padding(10, 0, 0, 0);
        gridTickets.ColumnHeadersBorderStyle                        = DataGridViewHeaderBorderStyle.Single;
        gridTickets.ColumnHeadersHeight                             = 38;
        gridTickets.ColumnHeadersHeightSizeMode                     = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        gridTickets.RowTemplate.Height                  = 45;
        gridTickets.DefaultCellStyle.Font               = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        gridTickets.DefaultCellStyle.ForeColor          = ColHeading;
        gridTickets.DefaultCellStyle.BackColor          = ColCard;
        gridTickets.DefaultCellStyle.Padding            = new Padding(10, 0, 0, 0);
        gridTickets.DefaultCellStyle.SelectionBackColor = ColRowSelect;
        gridTickets.DefaultCellStyle.SelectionForeColor = ColHeading;

        gridTickets.AlternatingRowsDefaultCellStyle.BackColor          = Color.FromArgb(251, 252, 254);
        gridTickets.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColRowSelect;
        gridTickets.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColHeading;

        gridTickets.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        gridTickets.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        gridTickets.MultiSelect           = false;
        gridTickets.ReadOnly              = true;
        gridTickets.AllowUserToAddRows    = false;
        gridTickets.AllowUserToDeleteRows = false;
        gridTickets.AllowUserToResizeRows = false;
        gridTickets.ScrollBars            = ScrollBars.Both;

        gridTickets.RowPrePaint += (_, e) => e.PaintParts &= ~DataGridViewPaintParts.Focus;
        gridTickets.CellPainting += OnCellPainting;
        gridTickets.CellDoubleClick += GridTickets_CellDoubleClick;
    }

    private void GridTickets_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;

        var role = ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role;
        var clickedCategoryStr = gridTickets.Rows[e.RowIndex].Cells["Category"].Value?.ToString();

        if ((role == StaffRole.HardwareSpecialist && clickedCategoryStr != "Hardware") ||
            (role == StaffRole.NetworkSpecialist && clickedCategoryStr != "Network") ||
            (role == StaffRole.SoftwareSpecialist && clickedCategoryStr != "Software"))
        {
            MessageBox.Show("Access Denied: You are not authorized to resolve tickets in this category.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        int ticketId = (int)gridTickets.Rows[e.RowIndex].Cells["ID"].Value;

        using var ctx = DbContextFactory.Create();
        using (var form = new TicketResolutionForm(ctx, ticketId))
        {
            if (form.ShowDialog() == DialogResult.OK)
            {
                using var reloadCtx = DbContextFactory.Create();
                LoadData(reloadCtx);
            }
        }
    }

    private void OnCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

        string colName = gridTickets.Columns[e.ColumnIndex].Name;

        if (colName == "Status")
        {
            PaintStatusBadge(e);
        }
        else if (colName == "Category")
        {
            PaintCategoryBadge(e);
        }
        else if (colName == "Priority")
        {
            PaintPriorityBadge(e);
        }
    }

    private static void PaintStatusBadge(DataGridViewCellPaintingEventArgs e)
    {
        e.PaintBackground(e.ClipBounds, true);

        var status = e.Value?.ToString() ?? string.Empty;
        var (fg, bg) = status switch
        {
            "Open"       => (Color.FromArgb(161,  98,   7), Color.FromArgb(254, 243, 199)),
            "InProgress" => (Color.FromArgb(29,  78,  216), Color.FromArgb(219, 234, 254)),
            "Resolved"   => (Color.FromArgb(21, 128,  61),  Color.FromArgb(220, 252, 231)),
            _            => (Color.FromArgb(107, 114, 128), Color.FromArgb(243, 244, 246)),
        };

        DrawBadge(e, status, fg, bg, width: 100);
        e.Handled = true;
    }

    private static void PaintCategoryBadge(DataGridViewCellPaintingEventArgs e)
    {
        e.PaintBackground(e.ClipBounds, true);

        var cat = e.Value?.ToString() ?? string.Empty;
        var (fg, bg) = cat switch
        {
            "Hardware" => (Color.FromArgb(124,  58, 237), Color.FromArgb(237, 233, 254)),
            "Network"  => (Color.FromArgb(239,  68,  68), Color.FromArgb(254, 226, 226)),
            "General"  => (Color.FromArgb(107, 114, 128), Color.FromArgb(243, 244, 246)),
            _          => (Color.FromArgb(107, 114, 128), Color.FromArgb(243, 244, 246)),
        };

        DrawBadge(e, cat, fg, bg, width: 84);
        e.Handled = true;
    }

    private static void PaintPriorityBadge(DataGridViewCellPaintingEventArgs e)
    {
        e.PaintBackground(e.ClipBounds, true);

        var priority = e.Value?.ToString() ?? string.Empty;
        var (fg, bg) = priority switch
        {
            "🔥 Critical" => (Color.FromArgb(220, 38, 38), Color.FromArgb(254, 226, 226)),
            "⚠️ High"     => (Color.FromArgb(234, 88, 12), Color.FromArgb(255, 237, 213)),
            "Medium"      => (Color.FromArgb(202, 138, 4), Color.FromArgb(254, 252, 232)),
            "Low"         => (Color.FromArgb(22, 163, 74), Color.FromArgb(220, 252, 231)),
            _             => (Color.FromArgb(107, 114, 128), Color.FromArgb(243, 244, 246)),
        };

        DrawBadge(e, priority, fg, bg, width: 90);
        e.Handled = true;
    }

    private static void DrawBadge(DataGridViewCellPaintingEventArgs e, string text, Color fg, Color bg, int width)
    {
        const int pH = 22;
        int cx = e.CellBounds.Left + e.CellBounds.Width / 2;
        int cy = e.CellBounds.Top  + e.CellBounds.Height / 2;
        var pill = new Rectangle(cx - width / 2, cy - pH / 2, width, pH);

        using var bgBrush = new SolidBrush(bg);
        e.Graphics!.FillRectangle(bgBrush, pill);

        using var fgBrush = new SolidBrush(fg);
        using var font    = new Font("Segoe UI", 8f, FontStyle.Bold);
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        e.Graphics!.DrawString(text, font, fgBrush, pill, sf);
    }

    public void LoadData(ApplicationDbContext context)
    {
        var role = ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role;
        
        var query = context.Tickets
            .AsNoTracking()
            .Include(t => t.RequesterEmployee)
            .Include(t => t.RelatedAsset)
            .AsQueryable();

        if (role == StaffRole.HardwareSpecialist)
            query = query.Where(t => t.Category == TicketCategory.Hardware);
        else if (role == StaffRole.NetworkSpecialist)
            query = query.Where(t => t.Category == TicketCategory.Network);
        else if (role == StaffRole.SoftwareSpecialist)
            query = query.Where(t => t.Category == TicketCategory.Software);

        var rows = query
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new
            {
                ID        = t.Id,
                Title     = t.Title,
                Category  = t.Category.ToString(),
                Priority  = t.Priority == TicketPriority.Critical ? "🔥 Critical" : (t.Priority == TicketPriority.High ? "⚠️ High" : t.Priority.ToString()),
                Status    = t.Status.ToString(),
                Requester = t.RequesterEmployee.FullName,
                Created   = t.CreatedAt.ToLocalTime().ToString("MMM dd, yyyy"),
            })
            .ToList();

        gridTickets.DataSource = rows;

        if (gridTickets.Columns.Count > 0)
        {
            gridTickets.Columns["ID"]!.HeaderText        = "#";
            gridTickets.Columns["ID"]!.FillWeight        = 6;

            gridTickets.Columns["Title"]!.HeaderText     = "Title";
            gridTickets.Columns["Title"]!.FillWeight     = 30;

            gridTickets.Columns["Category"]!.HeaderText  = "Category";
            gridTickets.Columns["Category"]!.FillWeight  = 12;

            gridTickets.Columns["Priority"]!.HeaderText  = "Priority";
            gridTickets.Columns["Priority"]!.FillWeight  = 12;

            gridTickets.Columns["Status"]!.HeaderText    = "Status";
            gridTickets.Columns["Status"]!.FillWeight    = 12;

            gridTickets.Columns["Requester"]!.HeaderText = "Requested By";
            gridTickets.Columns["Requester"]!.FillWeight = 18;

            gridTickets.Columns["Created"]!.HeaderText   = "Date Created";
            gridTickets.Columns["Created"]!.FillWeight   = 11;
            gridTickets.Columns["Created"]!.DefaultCellStyle.ForeColor = ColSubText;
        }

        lblRecordCount.Text = $"{rows.Count:N0} record{(rows.Count == 1 ? "" : "s")}";
    }

    private void ApplySearchFilter()
    {
        if (gridTickets.DataSource is not System.Collections.IList) return;

        gridTickets.CurrentCell = null;
        string query = txtSearch.Text.Trim().ToLowerInvariant();

        foreach (DataGridViewRow row in gridTickets.Rows)
        {
            if (string.IsNullOrEmpty(query))
            {
                row.Visible = true;
                continue;
            }

            bool match =
                row.Cells["ID"]?.Value?.ToString()?.ToLowerInvariant().Contains(query)        == true ||
                row.Cells["Title"]?.Value?.ToString()?.ToLowerInvariant().Contains(query)     == true ||
                row.Cells["Requester"]?.Value?.ToString()?.ToLowerInvariant().Contains(query) == true;

            row.Visible = match;
        }
    }

    private void btnCreate_Click(object? sender, EventArgs e)
    {
        if (FindForm() is MainLayoutForm mainForm)
        {
            var entryView = new TicketEntryUserControl();
            var ctx = DbContextFactory.Create();
            entryView.Initialize(ctx);
            mainForm.SwitchView(entryView);
        }
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e) => ApplySearchFilter();

    private void btnCreate_MouseEnter(object? sender, EventArgs e) => btnCreate.BackColor = ColAccentHover;
    private void btnCreate_MouseLeave(object? sender, EventArgs e) => btnCreate.BackColor = ColAccent;

    private void pnlHeader_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(ColBorder, 1);
        e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
    }

    private void searchPanel_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(ColBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, searchPanel.Width - 1, searchPanel.Height - 1);
    }

    private void card_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(ColBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
    }

    private void strip_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(ColBorder, 1);
        e.Graphics.DrawLine(pen, 0, strip.Height - 1, strip.Width, strip.Height - 1);
    }
}
