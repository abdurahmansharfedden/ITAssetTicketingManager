using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

public partial class EmployeeRosterUserControl : UserControl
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

    public EmployeeRosterUserControl()
    {
        InitializeComponent();
        ConfigureGrid();
    }

    private void ConfigureGrid()
    {
        gridEmployees.BackgroundColor = ColCard;
        gridEmployees.BorderStyle     = BorderStyle.None;
        gridEmployees.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridEmployees.GridColor       = Color.FromArgb(238, 242, 246);
        gridEmployees.RowHeadersVisible = false;

        gridEmployees.EnableHeadersVisualStyles                       = false;
        gridEmployees.ColumnHeadersDefaultCellStyle.BackColor         = ColHeaderBg;
        gridEmployees.ColumnHeadersDefaultCellStyle.ForeColor         = ColSubText;
        gridEmployees.ColumnHeadersDefaultCellStyle.Font              = new Font("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Point);
        gridEmployees.ColumnHeadersDefaultCellStyle.Padding           = new Padding(10, 0, 0, 0);
        gridEmployees.ColumnHeadersBorderStyle                        = DataGridViewHeaderBorderStyle.Single;
        gridEmployees.ColumnHeadersHeight                             = 38;
        gridEmployees.ColumnHeadersHeightSizeMode                     = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        gridEmployees.RowTemplate.Height                     = 45;
        gridEmployees.DefaultCellStyle.Font                  = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        gridEmployees.DefaultCellStyle.ForeColor             = ColHeading;
        gridEmployees.DefaultCellStyle.BackColor             = ColCard;
        gridEmployees.DefaultCellStyle.Padding               = new Padding(10, 0, 0, 0);
        gridEmployees.DefaultCellStyle.SelectionBackColor    = ColRowSelect;
        gridEmployees.DefaultCellStyle.SelectionForeColor    = ColHeading;

        gridEmployees.AlternatingRowsDefaultCellStyle.BackColor          = Color.FromArgb(251, 252, 254);
        gridEmployees.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColRowSelect;
        gridEmployees.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColHeading;

        gridEmployees.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        gridEmployees.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        gridEmployees.MultiSelect           = false;
        gridEmployees.ReadOnly              = true;
        gridEmployees.AllowUserToAddRows    = false;
        gridEmployees.AllowUserToDeleteRows = false;
        gridEmployees.AllowUserToResizeRows = false;
        gridEmployees.ScrollBars            = ScrollBars.Both;

        gridEmployees.RowPrePaint += (_, e) => e.PaintParts &= ~DataGridViewPaintParts.Focus;
        gridEmployees.CellPainting += OnDepartmentCellPainting;
        gridEmployees.CellDoubleClick += GridEmployees_CellDoubleClick;
    }

    private void GridEmployees_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var cellValue = gridEmployees.Rows[e.RowIndex].Cells["ID"]?.Value;
        if (cellValue is int employeeId)
        {
            using var ctx = DbContextFactory.Create();
            using var form = new EmployeeDetailsForm(ctx, employeeId);
            if (form.ShowDialog() == DialogResult.OK)
            {
                using var reloadCtx = DbContextFactory.Create();
                LoadData(reloadCtx);
            }
        }
    }

    private void OnDepartmentCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (gridEmployees.Columns[e.ColumnIndex].Name != "Department") return;

        e.PaintBackground(e.ClipBounds, true);

        var dept = e.Value?.ToString() ?? string.Empty;

        var (fg, bg) = dept switch
        {
            var d when d.Contains("IT",      StringComparison.OrdinalIgnoreCase) => (Color.FromArgb(29, 78, 216),   Color.FromArgb(219, 234, 254)),
            var d when d.Contains("Finance", StringComparison.OrdinalIgnoreCase) => (Color.FromArgb(21, 128, 61),   Color.FromArgb(220, 252, 231)),
            var d when d.Contains("HR",      StringComparison.OrdinalIgnoreCase) => (Color.FromArgb(124, 58, 237),  Color.FromArgb(237, 233, 254)),
            var d when d.Contains("Market",  StringComparison.OrdinalIgnoreCase) => (Color.FromArgb(161, 98, 7),    Color.FromArgb(254, 243, 199)),
            var d when d.Contains("Ops",     StringComparison.OrdinalIgnoreCase) => (Color.FromArgb(239, 68, 68),   Color.FromArgb(254, 226, 226)),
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
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        e.Graphics!.DrawString(dept, font, fgBrush, pill, sf);

        e.Handled = true;
    }

    public void LoadData(ApplicationDbContext context)
    {
        // Build lookup dictionaries (Include is a no-op in the in-memory layer)
        var deviceCounts = context.Assets
            .Where(a => a.AssignedEmployeeId.HasValue)
            .GroupBy(a => a.AssignedEmployeeId!.Value)
            .ToDictionary(g => g.Key, g => g.Count());

        var activeTicketCounts = context.Tickets
            .Where(t => t.Status != TicketStatus.Resolved)
            .GroupBy(t => t.RequesterEmployeeId)
            .ToDictionary(g => g.Key, g => g.Count());

        var rows = context.Employees
            .OrderBy(e => e.FullName)
            .Select(e => new
            {
                ID             = e.Id,
                Name           = e.FullName,
                Department     = e.Department,
                Email          = e.Email,
                Devices        = deviceCounts.TryGetValue(e.Id, out var dc) ? dc : 0,
                ActiveTickets  = activeTicketCounts.TryGetValue(e.Id, out var tc) ? tc : 0,
            })
            .ToList();

        gridEmployees.DataSource = rows;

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
            gridEmployees.Columns["Devices"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridEmployees.Columns["Devices"]!.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point);

            gridEmployees.Columns["ActiveTickets"]!.HeaderText    = "Active Tickets";
            gridEmployees.Columns["ActiveTickets"]!.FillWeight    = 11;
            gridEmployees.Columns["ActiveTickets"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            gridEmployees.Columns["ActiveTickets"]!.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point);
        }

        lblRecordCount.Text = $"{rows.Count:N0} record{(rows.Count == 1 ? "" : "s")}";
    }

    private void ApplySearchFilter()
    {
        if (gridEmployees.DataSource is not System.Collections.IList) return;

        gridEmployees.CurrentCell = null;
        string query = txtSearch.Text.Trim().ToLowerInvariant();

        foreach (DataGridViewRow row in gridEmployees.Rows)
        {
            bool match = string.IsNullOrEmpty(query) || row.Cells.Cast<DataGridViewCell>().Any(c => c.Value?.ToString()?.ToLowerInvariant().Contains(query) == true);
            row.Visible = match;
        }
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        using var ctx = DbContextFactory.Create();
        using var form = new AddEmployeeForm(ctx);
        if (form.ShowDialog() == DialogResult.OK)
        {
            using var reloadCtx = DbContextFactory.Create();
            LoadData(reloadCtx);
        }
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e) => ApplySearchFilter();

    private void btnAdd_MouseEnter(object? sender, EventArgs e) => btnAdd.BackColor = ColAccentHover;
    private void btnAdd_MouseLeave(object? sender, EventArgs e) => btnAdd.BackColor = ColAccent;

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
