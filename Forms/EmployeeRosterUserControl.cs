using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

/// <summary>
/// Phase 8 — Employee Roster View.
/// Displays all <see cref="Employee"/> records with aggregate asset/ticket counts
/// in a flat, modern <see cref="DataGridView"/> that mirrors the Hardware Inventory
/// styling exactly.
/// Injected into <see cref="MainLayoutForm"/> via <c>SwitchView()</c>.
/// </summary>
public sealed class EmployeeRosterUserControl : UserControl
{
    // ── Palette (identical to shell / inventory theme) ────────────────────────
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
    private readonly DataGridView gridEmployees  = new();
    private readonly TextBox      txtSearch      = new();
    private readonly Label        lblRecordCount = new();

    // ── Constructor ──────────────────────────────────────────────────────────
    public EmployeeRosterUserControl() => BuildUI();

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

        // Bottom border line
        pnl.Paint += (_, e) =>
        {
            using var pen = new Pen(ColBorder, 1);
            e.Graphics.DrawLine(pen, 0, pnl.Height - 1, pnl.Width, pnl.Height - 1);
        };

        // ── Title ──────────────────────────────────────────────────────────
        var lblTitle = new Label
        {
            Text      = "Employee Roster",
            Font      = new Font("Segoe UI", 20f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColHeading,
            AutoSize  = false,
            Dock      = DockStyle.Left,
            Width     = 320,
            TextAlign = ContentAlignment.MiddleLeft,
        };

        // ── Right-hand toolbar ─────────────────────────────────────────────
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

        txtSearch.Name            = "TxtSearchRoster";
        txtSearch.PlaceholderText = "Search by name, dept, email...";
        txtSearch.Font            = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        txtSearch.BorderStyle     = BorderStyle.None;
        txtSearch.BackColor       = Color.FromArgb(248, 249, 251);
        txtSearch.ForeColor       = ColHeading;
        txtSearch.Dock            = DockStyle.Fill;
        searchPanel.Controls.Add(txtSearch);

        // "+ Add Employee" button
        var btnAdd = new Button
        {
            Text      = "＋  Add Employee",
            Name      = "BtnAddEmployee",
            Width     = 160,
            Height    = 36,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.White,
            BackColor = ColAccent,
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand,
            Margin    = new Padding(6, 0, 0, 0),
        };
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.MouseEnter += (_, _) => btnAdd.BackColor = ColAccentHover;
        btnAdd.MouseLeave += (_, _) => btnAdd.BackColor = ColAccent;

        btnAdd.Click += (_, _) =>
        {
            using var ctx = DbContextFactory.Create();
            using var form = new AddEmployeeForm(ctx);
            if (form.ShowDialog() == DialogResult.OK)
            {
                using var reloadCtx = DbContextFactory.Create();
                LoadData(reloadCtx);
            }
        };

        flow.Controls.Add(btnAdd);
        flow.Controls.Add(searchPanel);

        rightContainer.Controls.Add(flow);

        // Wire real-time search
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

        // ── Strip above grid ──────────────────────────────────────────────
        var strip = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 42,
            BackColor = ColCard,
            Padding   = new Padding(16, 0, 16, 0),
        };

        var lblSection = new Label
        {
            Text      = "ALL EMPLOYEES",
            Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColSubText,
            AutoSize  = false,
            Dock      = DockStyle.Left,
            Width     = 140,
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

        // ── DataGridView ──────────────────────────────────────────────────
        ConfigureGrid();

        card.Controls.Add(gridEmployees);   // Fill
        card.Controls.Add(strip);           // Top

        wrapper.Controls.Add(card);
        return wrapper;
    }

    // ── DataGridView configuration ─────────────────────────────────────────────

    private void ConfigureGrid()
    {
        gridEmployees.Name = "gridEmployees";
        gridEmployees.Dock = DockStyle.Fill;

        // Visual flattening
        gridEmployees.BackgroundColor = ColCard;
        gridEmployees.BorderStyle     = BorderStyle.None;
        gridEmployees.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridEmployees.GridColor       = Color.FromArgb(238, 242, 246);

        // Hide row headers
        gridEmployees.RowHeadersVisible = false;

        // Column headers
        gridEmployees.EnableHeadersVisualStyles                       = false;
        gridEmployees.ColumnHeadersDefaultCellStyle.BackColor         = ColHeaderBg;
        gridEmployees.ColumnHeadersDefaultCellStyle.ForeColor         = ColSubText;
        gridEmployees.ColumnHeadersDefaultCellStyle.Font              =
            new Font("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Point);
        gridEmployees.ColumnHeadersDefaultCellStyle.Padding           = new Padding(10, 0, 0, 0);
        gridEmployees.ColumnHeadersBorderStyle                        = DataGridViewHeaderBorderStyle.Single;
        gridEmployees.ColumnHeadersHeight                             = 38;
        gridEmployees.ColumnHeadersHeightSizeMode                     =
            DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        // Row style
        gridEmployees.RowTemplate.Height                     = 45;
        gridEmployees.DefaultCellStyle.Font                  =
            new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        gridEmployees.DefaultCellStyle.ForeColor             = ColHeading;
        gridEmployees.DefaultCellStyle.BackColor             = ColCard;
        gridEmployees.DefaultCellStyle.Padding               = new Padding(10, 0, 0, 0);
        gridEmployees.DefaultCellStyle.SelectionBackColor    = ColRowSelect;
        gridEmployees.DefaultCellStyle.SelectionForeColor    = ColHeading;

        // Alternating rows
        gridEmployees.AlternatingRowsDefaultCellStyle.BackColor          = Color.FromArgb(251, 252, 254);
        gridEmployees.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColRowSelect;
        gridEmployees.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColHeading;

        // Behaviour
        gridEmployees.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        gridEmployees.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        gridEmployees.MultiSelect           = false;
        gridEmployees.ReadOnly              = true;
        gridEmployees.AllowUserToAddRows    = false;
        gridEmployees.AllowUserToDeleteRows = false;
        gridEmployees.AllowUserToResizeRows = false;
        gridEmployees.ScrollBars            = ScrollBars.Both;

        // Suppress focus rectangle for clean look
        gridEmployees.RowPrePaint += (_, e) =>
            e.PaintParts &= ~DataGridViewPaintParts.Focus;

        // Department badge painter
        gridEmployees.CellPainting += OnDepartmentCellPainting;
    }

    // ── Department badge painter ──────────────────────────────────────────────

    private void OnDepartmentCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (gridEmployees.Columns[e.ColumnIndex].Name != "Department") return;

        e.PaintBackground(e.ClipBounds, true);

        var dept = e.Value?.ToString() ?? string.Empty;

        // Map common department names to a consistent hue
        var (fg, bg) = dept switch
        {
            var d when d.Contains("IT",      StringComparison.OrdinalIgnoreCase)
                    => (Color.FromArgb(29, 78, 216),   Color.FromArgb(219, 234, 254)),
            var d when d.Contains("Finance", StringComparison.OrdinalIgnoreCase)
                    => (Color.FromArgb(21, 128, 61),   Color.FromArgb(220, 252, 231)),
            var d when d.Contains("HR",      StringComparison.OrdinalIgnoreCase)
                    => (Color.FromArgb(124, 58, 237),  Color.FromArgb(237, 233, 254)),
            var d when d.Contains("Market",  StringComparison.OrdinalIgnoreCase)
                    => (Color.FromArgb(161, 98, 7),    Color.FromArgb(254, 243, 199)),
            var d when d.Contains("Ops",     StringComparison.OrdinalIgnoreCase)
                    => (Color.FromArgb(239, 68, 68),   Color.FromArgb(254, 226, 226)),
            _       => (ColSubText,                    Color.FromArgb(243, 244, 246)),
        };

        const int pH = 22;
        int pW = Math.Min(e.CellBounds.Width - 20, 140);
        int cx = e.CellBounds.Left + 10 + pW / 2;
        int cy = e.CellBounds.Top  + e.CellBounds.Height / 2;
        var pill = new Rectangle(cx - pW / 2, cy - pH / 2, pW, pH);

        using var bgBrush = new SolidBrush(bg);
        e.Graphics!.FillRectangle(bgBrush, pill);

        using var fgBrush = new SolidBrush(fg);
        using var font    = new Font("Segoe UI", 8f, FontStyle.Bold);
        var sf = new StringFormat
        {
            Alignment     = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            Trimming      = StringTrimming.EllipsisCharacter,
        };
        e.Graphics!.DrawString(dept, font, fgBrush, pill, sf);

        e.Handled = true;
    }

    // =========================================================================
    //  DATA BINDING
    // =========================================================================

    /// <summary>
    /// Queries <see cref="ApplicationDbContext.Employees"/> (including
    /// <see cref="Employee.AssignedAssets"/> and <see cref="Employee.SubmittedTickets"/>)
    /// and projects a flat view-model list bound to <see cref="gridEmployees"/>.
    /// </summary>
    /// <param name="context">
    /// A live <see cref="ApplicationDbContext"/> provided by the caller;
    /// ownership / disposal remains with the caller.
    /// </param>
    public void LoadData(ApplicationDbContext context)
    {
        var rows = context.Employees
            .AsNoTracking()
            .Include(e => e.AssignedAssets)
            .Include(e => e.SubmittedTickets)
            .OrderBy(e => e.FullName)
            .Select(e => new
            {
                ID             = e.Id,
                Name           = e.FullName,
                Department     = e.Department,
                Email          = e.Email,
                Devices        = e.AssignedAssets.Count,
                ActiveTickets  = e.SubmittedTickets
                                  .Count(t => t.Status != TicketStatus.Resolved),
            })
            .ToList();

        gridEmployees.DataSource = rows;

        // ── Column display names & widths ─────────────────────────────────
        if (gridEmployees.Columns.Count > 0)
        {
            gridEmployees.Columns["ID"]!.HeaderText           = "#";
            gridEmployees.Columns["ID"]!.FillWeight           = 6;

            gridEmployees.Columns["Name"]!.HeaderText         = "Full Name";
            gridEmployees.Columns["Name"]!.FillWeight         = 24;

            gridEmployees.Columns["Department"]!.HeaderText   = "Department";
            gridEmployees.Columns["Department"]!.FillWeight   = 20;

            gridEmployees.Columns["Email"]!.HeaderText        = "Email Address";
            gridEmployees.Columns["Email"]!.FillWeight        = 28;

            gridEmployees.Columns["Devices"]!.HeaderText      = "Devices";
            gridEmployees.Columns["Devices"]!.FillWeight      = 11;
            gridEmployees.Columns["Devices"]!.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            gridEmployees.Columns["Devices"]!.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point);

            gridEmployees.Columns["ActiveTickets"]!.HeaderText    = "Active Tickets";
            gridEmployees.Columns["ActiveTickets"]!.FillWeight    = 11;
            gridEmployees.Columns["ActiveTickets"]!.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            gridEmployees.Columns["ActiveTickets"]!.DefaultCellStyle.Font =
                new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point);
        }

        lblRecordCount.Text = $"{rows.Count:N0} record{(rows.Count == 1 ? "" : "s")}";
    }

    // ── Client-side search filter ─────────────────────────────────────────────

    private void ApplySearchFilter()
    {
        if (gridEmployees.DataSource is not System.Collections.IList) return;

        // Detach the current cell first to prevent the WinForms CurrencyManager
        // from throwing a "Row associated with the currency manager's position
        // cannot be made invisible" exception when hiding the selected row.
        gridEmployees.CurrentCell = null;

        string query = txtSearch.Text.Trim().ToLowerInvariant();

        foreach (DataGridViewRow row in gridEmployees.Rows)
        {
            bool match = string.IsNullOrEmpty(query)
                || row.Cells.Cast<DataGridViewCell>()
                            .Any(c => c.Value?.ToString()?.ToLowerInvariant()
                                       .Contains(query) == true);
            row.Visible = match;
        }
    }
}
