using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

/// <summary>
/// Phase 9 — Support Tickets View.
/// Displays all <see cref="Ticket"/> records with colour-coded status and
/// category badges in a flat, modern <see cref="DataGridView"/> that mirrors the
/// Hardware Inventory and Employee Roster styling.
/// Injected into <see cref="MainLayoutForm"/> via <c>SwitchView()</c>.
/// </summary>
public sealed class TicketsUserControl : UserControl
{
    // ── Palette ───────────────────────────────────────────────────────────────
    private static readonly Color ColShell       = Color.FromArgb(244, 247, 246);
    private static readonly Color ColCard        = Color.White;
    private static readonly Color ColBorder      = Color.FromArgb(228, 232, 235);
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColHeading     = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText     = Color.FromArgb(120, 130, 148);
    private static readonly Color ColHeaderBg    = Color.FromArgb(248, 249, 251);
    private static readonly Color ColRowSelect   = Color.FromArgb(240, 244, 250);

    // ── Controls ─────────────────────────────────────────────────────────────
    private readonly DataGridView gridTickets    = new();
    private readonly TextBox      txtSearch      = new();
    private readonly Label        lblRecordCount = new();

    // ── Constructor ──────────────────────────────────────────────────────────
    public TicketsUserControl() => BuildUI();

    // =========================================================================
    //  UI CONSTRUCTION
    // =========================================================================

    private void BuildUI()
    {
        Dock      = DockStyle.Fill;
        BackColor = ColShell;
        Font      = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);

        SuspendLayout();

        var header    = BuildHeader();
        var gridPanel = BuildGridPanel();

        Controls.Add(gridPanel);   // Fill — added first
        Controls.Add(header);      // Top  — added second (renders topmost)

        ResumeLayout(performLayout: true);
    }

    // ── Header ────────────────────────────────────────────────────────────────

    private Panel BuildHeader()
    {
        var pnl = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 70,
            BackColor = ColCard,
            Padding   = new Padding(28, 0, 20, 0),
        };

        pnl.Paint += (_, e) =>
        {
            using var pen = new Pen(ColBorder, 1);
            e.Graphics.DrawLine(pen, 0, pnl.Height - 1, pnl.Width, pnl.Height - 1);
        };

        // Title
        var lblTitle = new Label
        {
            Text      = "Support Tickets",
            Font      = new Font("Segoe UI", 20f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColHeading,
            AutoSize  = false,
            Dock      = DockStyle.Left,
            Width     = 320,
            TextAlign = ContentAlignment.MiddleLeft,
        };

        // Right-side toolbar
        var rightContainer = new Panel
        {
            Dock      = DockStyle.Right,
            Width     = 460,
            BackColor = ColCard,
        };

        var flow = new FlowLayoutPanel
        {
            Dock          = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents  = false,
            BackColor     = Color.Transparent,
            Padding       = new Padding(0, 16, 0, 0),
        };

        // Search field
        var searchPanel = new Panel
        {
            Width     = 240,
            Height    = 36,
            BackColor = Color.FromArgb(248, 249, 251),
            Margin    = new Padding(6, 0, 0, 0),
        };
        searchPanel.Paint += (_, e) =>
        {
            using var pen = new Pen(ColBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, searchPanel.Width - 1, searchPanel.Height - 1);
        };

        txtSearch.Name            = "TxtSearchTickets";
        txtSearch.PlaceholderText = "Search by ID, title, requester...";
        txtSearch.Font            = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        txtSearch.BorderStyle     = BorderStyle.None;
        txtSearch.BackColor       = Color.FromArgb(248, 249, 251);
        txtSearch.ForeColor       = ColHeading;
        txtSearch.Dock            = DockStyle.Fill;
        searchPanel.Controls.Add(txtSearch);

        // "+ Create Ticket" button
        var btnCreate = new Button
        {
            Text      = "＋  Create Ticket",
            Name      = "BtnCreateTicket",
            Width     = 160,
            Height    = 36,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.White,
            BackColor = ColAccent,
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand,
            Margin    = new Padding(6, 0, 0, 0),
        };
        btnCreate.FlatAppearance.BorderSize = 0;
        btnCreate.MouseEnter += (_, _) => btnCreate.BackColor = ColAccentHover;
        btnCreate.MouseLeave += (_, _) => btnCreate.BackColor = ColAccent;

        if (ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Role == StaffRole.Auditor)
        {
            btnCreate.Enabled = false;
            btnCreate.Text = "Read-Only Mode";
        }

        btnCreate.Click += (_, _) =>
        {
            if (FindForm() is MainLayoutForm mainForm)
            {
                var entryView = new TicketEntryUserControl();
                var ctx = DbContextFactory.Create();
                entryView.Initialize(ctx);
                mainForm.SwitchView(entryView);
            }
        };

        flow.Controls.Add(btnCreate);
        flow.Controls.Add(searchPanel);

        rightContainer.Controls.Add(flow);

        txtSearch.TextChanged += (_, _) => ApplySearchFilter();

        pnl.Controls.Add(rightContainer);
        pnl.Controls.Add(lblTitle);

        return pnl;
    }

    // ── Grid panel ────────────────────────────────────────────────────────────

    private Panel BuildGridPanel()
    {
        var wrapper = new Panel
        {
            Dock      = DockStyle.Fill,
            BackColor = ColShell,
            Padding   = new Padding(24, 16, 24, 24),
        };

        var card = new Panel
        {
            Dock      = DockStyle.Fill,
            BackColor = ColCard,
        };
        card.Paint += (_, e) =>
        {
            using var pen = new Pen(ColBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
        };

        // Strip above grid
        var strip = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 42,
            BackColor = ColCard,
            Padding   = new Padding(16, 0, 16, 0),
        };

        var lblSection = new Label
        {
            Text      = "ALL TICKETS",
            Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColSubText,
            AutoSize  = false,
            Dock      = DockStyle.Left,
            Width     = 120,
            TextAlign = ContentAlignment.MiddleLeft,
        };

        lblRecordCount.Text      = "0 records";
        lblRecordCount.Font      = new Font("Segoe UI", 8.5f, FontStyle.Regular, GraphicsUnit.Point);
        lblRecordCount.ForeColor = ColSubText;
        lblRecordCount.AutoSize  = false;
        lblRecordCount.Dock      = DockStyle.Right;
        lblRecordCount.Width     = 100;
        lblRecordCount.TextAlign = ContentAlignment.MiddleRight;

        strip.Controls.Add(lblRecordCount);
        strip.Controls.Add(lblSection);
        strip.Paint += (_, e) =>
        {
            using var pen = new Pen(ColBorder, 1);
            e.Graphics.DrawLine(pen, 0, strip.Height - 1, strip.Width, strip.Height - 1);
        };

        ConfigureGrid();

        card.Controls.Add(gridTickets);   // Fill
        card.Controls.Add(strip);         // Top

        wrapper.Controls.Add(card);
        return wrapper;
    }

    // ── DataGridView configuration ─────────────────────────────────────────────

    private void ConfigureGrid()
    {
        gridTickets.Name = "gridTickets";
        gridTickets.Dock = DockStyle.Fill;

        // Visual flattening
        gridTickets.BackgroundColor = ColCard;
        gridTickets.BorderStyle     = BorderStyle.None;
        gridTickets.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridTickets.GridColor       = Color.FromArgb(238, 242, 246);

        // Hide row headers
        gridTickets.RowHeadersVisible = false;

        // Column headers
        gridTickets.EnableHeadersVisualStyles                       = false;
        gridTickets.ColumnHeadersDefaultCellStyle.BackColor         = ColHeaderBg;
        gridTickets.ColumnHeadersDefaultCellStyle.ForeColor         = ColSubText;
        gridTickets.ColumnHeadersDefaultCellStyle.Font              =
            new Font("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Point);
        gridTickets.ColumnHeadersDefaultCellStyle.Padding           = new Padding(10, 0, 0, 0);
        gridTickets.ColumnHeadersBorderStyle                        = DataGridViewHeaderBorderStyle.Single;
        gridTickets.ColumnHeadersHeight                             = 38;
        gridTickets.ColumnHeadersHeightSizeMode                     =
            DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        // Row style
        gridTickets.RowTemplate.Height                  = 45;
        gridTickets.DefaultCellStyle.Font               =
            new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        gridTickets.DefaultCellStyle.ForeColor          = ColHeading;
        gridTickets.DefaultCellStyle.BackColor          = ColCard;
        gridTickets.DefaultCellStyle.Padding            = new Padding(10, 0, 0, 0);
        gridTickets.DefaultCellStyle.SelectionBackColor = ColRowSelect;
        gridTickets.DefaultCellStyle.SelectionForeColor = ColHeading;

        // Alternating rows
        gridTickets.AlternatingRowsDefaultCellStyle.BackColor          = Color.FromArgb(251, 252, 254);
        gridTickets.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColRowSelect;
        gridTickets.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColHeading;

        // Behaviour
        gridTickets.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        gridTickets.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        gridTickets.MultiSelect           = false;
        gridTickets.ReadOnly              = true;
        gridTickets.AllowUserToAddRows    = false;
        gridTickets.AllowUserToDeleteRows = false;
        gridTickets.AllowUserToResizeRows = false;
        gridTickets.ScrollBars            = ScrollBars.Both;

        // Suppress focus rectangle
        gridTickets.RowPrePaint += (_, e) =>
            e.PaintParts &= ~DataGridViewPaintParts.Focus;

        // Custom badge painters
        gridTickets.CellPainting += OnCellPainting;


        // Assuming your grid is named gridTickets
        gridTickets.CellDoubleClick += (s, e) =>
        {
            // Ignore clicks on the header row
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

            // Grab the ID from the first column
            int ticketId = (int)gridTickets.Rows[e.RowIndex].Cells["ID"].Value;

            // 1. Create a fresh context for the modal
            using var ctx = DbContextFactory.Create();
            using (var form = new TicketResolutionForm(ctx, ticketId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // 2. Create another fresh context to reload the grid data
                    using var reloadCtx = DbContextFactory.Create();
                    LoadData(reloadCtx);
                }
            }
        };
    }

    // ── Cell badge painter ────────────────────────────────────────────────────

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
    }

    private static void PaintStatusBadge(DataGridViewCellPaintingEventArgs e)
    {
        e.PaintBackground(e.ClipBounds, true);

        var status = e.Value?.ToString() ?? string.Empty;
        var (fg, bg) = status switch
        {
            "Open"       => (Color.FromArgb(161,  98,   7), Color.FromArgb(254, 243, 199)),   // amber
            "InProgress" => (Color.FromArgb(29,  78,  216), Color.FromArgb(219, 234, 254)),   // blue
            "Resolved"   => (Color.FromArgb(21, 128,  61),  Color.FromArgb(220, 252, 231)),   // green
            _            => (Color.FromArgb(107, 114, 128), Color.FromArgb(243, 244, 246)),   // gray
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
            "Hardware" => (Color.FromArgb(124,  58, 237), Color.FromArgb(237, 233, 254)),   // purple
            "Network"  => (Color.FromArgb(239,  68,  68), Color.FromArgb(254, 226, 226)),   // red
            "General"  => (Color.FromArgb(107, 114, 128), Color.FromArgb(243, 244, 246)),   // gray
            _          => (Color.FromArgb(107, 114, 128), Color.FromArgb(243, 244, 246)),
        };

        DrawBadge(e, cat, fg, bg, width: 84);
        e.Handled = true;
    }

    private static void DrawBadge(
        DataGridViewCellPaintingEventArgs e,
        string text, Color fg, Color bg, int width)
    {
        const int pH = 22;
        int cx = e.CellBounds.Left + e.CellBounds.Width / 2;
        int cy = e.CellBounds.Top  + e.CellBounds.Height / 2;
        var pill = new Rectangle(cx - width / 2, cy - pH / 2, width, pH);

        using var bgBrush = new SolidBrush(bg);
        e.Graphics!.FillRectangle(bgBrush, pill);

        using var fgBrush = new SolidBrush(fg);
        using var font    = new Font("Segoe UI", 8f, FontStyle.Bold);
        var sf = new StringFormat
        {
            Alignment     = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
        };
        e.Graphics!.DrawString(text, font, fgBrush, pill, sf);
    }

    // =========================================================================
    //  DATA BINDING
    // =========================================================================

    /// <summary>
    /// Queries <see cref="ApplicationDbContext.Tickets"/> (including
    /// <see cref="Ticket.RequesterEmployee"/> and <see cref="Ticket.RelatedAsset"/>)
    /// and projects a flat view-model list bound to <see cref="gridTickets"/>.
    /// </summary>
    /// <param name="context">
    /// A live <see cref="ApplicationDbContext"/> provided by the caller;
    /// ownership / disposal remains with the caller.
    /// </param>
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
                Status    = t.Status.ToString(),
                Requester = t.RequesterEmployee.FullName,
                Created   = t.CreatedAt.ToLocalTime().ToString("MMM dd, yyyy"),
            })
            .ToList();

        gridTickets.DataSource = rows;

        // Column display names & weights
        if (gridTickets.Columns.Count > 0)
        {
            gridTickets.Columns["ID"]!.HeaderText        = "#";
            gridTickets.Columns["ID"]!.FillWeight        = 6;

            gridTickets.Columns["Title"]!.HeaderText     = "Title";
            gridTickets.Columns["Title"]!.FillWeight     = 35;

            gridTickets.Columns["Category"]!.HeaderText  = "Category";
            gridTickets.Columns["Category"]!.FillWeight  = 14;

            gridTickets.Columns["Status"]!.HeaderText    = "Status";
            gridTickets.Columns["Status"]!.FillWeight    = 14;

            gridTickets.Columns["Requester"]!.HeaderText = "Requested By";
            gridTickets.Columns["Requester"]!.FillWeight = 20;

            gridTickets.Columns["Created"]!.HeaderText   = "Date Created";
            gridTickets.Columns["Created"]!.FillWeight   = 11;
            gridTickets.Columns["Created"]!.DefaultCellStyle.ForeColor = ColSubText;
        }

        lblRecordCount.Text = $"{rows.Count:N0} record{(rows.Count == 1 ? "" : "s")}";
    }

    // ── Client-side search filter ─────────────────────────────────────────────

    private void ApplySearchFilter()
    {
        if (gridTickets.DataSource is not System.Collections.IList) return;

        // Detach the current cell to prevent the CurrencyManager exception when
        // the currently selected row is among those being hidden.
        gridTickets.CurrentCell = null;

        string query = txtSearch.Text.Trim().ToLowerInvariant();

        foreach (DataGridViewRow row in gridTickets.Rows)
        {
            if (string.IsNullOrEmpty(query))
            {
                row.Visible = true;
                continue;
            }

            // Search against Ticket ID, Title, and Requester Name
            bool match =
                row.Cells["ID"]?.Value?.ToString()?.ToLowerInvariant().Contains(query)        == true ||
                row.Cells["Title"]?.Value?.ToString()?.ToLowerInvariant().Contains(query)     == true ||
                row.Cells["Requester"]?.Value?.ToString()?.ToLowerInvariant().Contains(query) == true;

            row.Visible = match;
        }
    }
}
