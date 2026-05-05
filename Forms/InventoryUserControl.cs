using ITAssetTicketingManager.Data;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

public partial class InventoryUserControl : UserControl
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

    public InventoryUserControl()
    {
        InitializeComponent();
        ConfigureGrid();
    }

    private void ConfigureGrid()
    {
        gridInventory.BackgroundColor          = ColCard;
        gridInventory.BorderStyle              = BorderStyle.None;
        gridInventory.CellBorderStyle          = DataGridViewCellBorderStyle.SingleHorizontal;
        gridInventory.GridColor                = Color.FromArgb(238, 242, 246);

        gridInventory.RowHeadersVisible        = false;

        gridInventory.EnableHeadersVisualStyles              = false;
        gridInventory.ColumnHeadersDefaultCellStyle.BackColor = ColHeaderBg;
        gridInventory.ColumnHeadersDefaultCellStyle.ForeColor = ColSubText;
        gridInventory.ColumnHeadersDefaultCellStyle.Font     = new Font("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Point);
        gridInventory.ColumnHeadersDefaultCellStyle.Padding  = new Padding(10, 0, 0, 0);
        gridInventory.ColumnHeadersBorderStyle               = DataGridViewHeaderBorderStyle.Single;
        gridInventory.ColumnHeadersHeight                    = 38;
        gridInventory.ColumnHeadersHeightSizeMode            = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        gridInventory.RowTemplate.Height       = 45;
        gridInventory.DefaultCellStyle.Font    = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        gridInventory.DefaultCellStyle.ForeColor          = ColHeading;
        gridInventory.DefaultCellStyle.BackColor          = ColCard;
        gridInventory.DefaultCellStyle.Padding            = new Padding(10, 0, 0, 0);
        gridInventory.DefaultCellStyle.SelectionBackColor = ColRowSelect;
        gridInventory.DefaultCellStyle.SelectionForeColor = ColHeading;

        gridInventory.AlternatingRowsDefaultCellStyle.BackColor          = Color.FromArgb(251, 252, 254);
        gridInventory.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColRowSelect;
        gridInventory.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColHeading;

        gridInventory.AutoSizeColumnsMode      = DataGridViewAutoSizeColumnsMode.Fill;
        gridInventory.SelectionMode            = DataGridViewSelectionMode.FullRowSelect;
        gridInventory.MultiSelect              = false;
        gridInventory.ReadOnly                 = true;
        gridInventory.AllowUserToAddRows       = false;
        gridInventory.AllowUserToDeleteRows    = false;
        gridInventory.AllowUserToResizeRows    = false;
        gridInventory.ScrollBars               = ScrollBars.Both;

        gridInventory.RowPrePaint += OnGridRowPrePaint;
        gridInventory.CellPainting += OnStatusCellPainting;
        gridInventory.CellDoubleClick += GridInventory_CellDoubleClick;
    }

    private void GridInventory_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var cellValue = gridInventory.Rows[e.RowIndex].Cells["DbId"]?.Value;
        if (cellValue is int assetId)
        {
            using var ctx = DbContextFactory.Create();
            using var form = new AssetDetailsForm(ctx, assetId, 1);
            if (form.ShowDialog() == DialogResult.OK)
            {
                using var reloadCtx = DbContextFactory.Create();
                LoadData(reloadCtx);
            }
        }
    }

    private static void OnGridRowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
    {
        e.PaintParts &= ~DataGridViewPaintParts.Focus;
    }

    private void OnStatusCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (gridInventory.Columns[e.ColumnIndex].Name != "Status") return;

        e.PaintBackground(e.ClipBounds, true);

        var status = e.Value?.ToString() ?? string.Empty;
        var (badgeFg, badgeBg) = status switch
        {
            "Deployed"  => (Color.FromArgb(21, 128,  61), Color.FromArgb(220, 252, 231)),
            "InRepair"  => (Color.FromArgb(161,  98,   7), Color.FromArgb(254, 243, 199)),
            "Storage"   => (Color.FromArgb(29, 78,  216), Color.FromArgb(219, 234, 254)),
            "Retired"   => (Color.FromArgb(107, 114, 128), Color.FromArgb(243, 244, 246)),
            _           => (ColSubText, Color.FromArgb(248, 249, 251)),
        };

        const int pH = 22; const int pW = 90;
        int cx = e.CellBounds.Left + e.CellBounds.Width / 2;
        int cy = e.CellBounds.Top  + e.CellBounds.Height / 2;
        var pillRect = new Rectangle(cx - pW / 2, cy - pH / 2, pW, pH);

        using var bgBrush = new SolidBrush(badgeBg);
        e.Graphics!.FillRectangle(bgBrush, pillRect);

        using var fgBrush = new SolidBrush(badgeFg);
        var sf = new StringFormat
        {
            Alignment     = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
        };
        using var badgeFont = new Font("Segoe UI", 8f, FontStyle.Bold);
        e.Graphics!.DrawString(status, badgeFont, fgBrush, pillRect, sf);

        e.Handled = true;
    }

    public void LoadData(ApplicationDbContext context)
    {
        var rows = context.Assets
            .AsNoTracking()
            .Include(a => a.AssignedEmployee)
            .OrderBy(a => a.Id)
            .Select(a => new
            {
                DbId         = a.Id,
                ID           = a.AssetTag,
                Device       = a.MakeModel,
                Category     = a.Category.ToString(),
                Status       = a.Status.ToString(),
                AssignedTo   = a.AssignedEmployee != null ? a.AssignedEmployee.FullName : "Unassigned",
            })
            .ToList();

        gridInventory.DataSource = rows;

        if (gridInventory.Columns.Count > 0)
        {
            gridInventory.Columns["ID"]!.HeaderText         = "Asset Tag";
            gridInventory.Columns["ID"]!.FillWeight         = 10;
            gridInventory.Columns["Device"]!.HeaderText     = "Device (Make / Model)";
            gridInventory.Columns["Device"]!.FillWeight     = 28;
            gridInventory.Columns["Category"]!.HeaderText   = "Category";
            gridInventory.Columns["Category"]!.FillWeight   = 15;
            gridInventory.Columns["Status"]!.HeaderText     = "Status";
            gridInventory.Columns["Status"]!.FillWeight     = 15;
            gridInventory.Columns["AssignedTo"]!.HeaderText = "Assigned To";
            gridInventory.Columns["AssignedTo"]!.FillWeight = 32;

            if (gridInventory.Columns["DbId"] != null)
                gridInventory.Columns["DbId"]!.Visible = false;
        }

        lblRecordCount.Text = $"{rows.Count:N0} record{(rows.Count == 1 ? "" : "s")}";
    }

    private void ApplySearchFilter()
    {
        if (gridInventory.DataSource is not System.Collections.IList) return;
        string query = txtSearch.Text.Trim().ToLowerInvariant();
        gridInventory.CurrentCell = null;

        foreach (DataGridViewRow row in gridInventory.Rows)
        {
            bool match = string.IsNullOrEmpty(query) || row.Cells.Cast<DataGridViewCell>().Any(c => c.Value?.ToString()?.ToLowerInvariant().Contains(query) == true);
            row.Visible = match;
        }
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e) => ApplySearchFilter();

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        using var ctx = DbContextFactory.Create();
        using var form = new AddAssetForm(ctx, 1);
        if (form.ShowDialog() == DialogResult.OK)
        {
            using var reloadCtx = DbContextFactory.Create();
            LoadData(reloadCtx);
        }
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        try
        {
            using var ctx = DbContextFactory.Create();
            var allAssets = ctx.Assets.Include(a => a.AssignedEmployee).ToList();

            if (allAssets.Count == 0)
            {
                MessageBox.Show("No assets available to export.", "Export Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var csv = new System.Text.StringBuilder();
            csv.AppendLine("Asset ID,Device Make/Model,Category,Status,Assigned Employee,Export Date");

            foreach (var asset in allAssets)
            {
                string employeeName = asset.AssignedEmployee != null ? asset.AssignedEmployee.FullName : "Unassigned";
                string model = $"\"{asset.MakeModel}\"";
                csv.AppendLine($"{asset.AssetTag},{model},{asset.Category},{asset.Status},{employeeName},{DateTime.UtcNow:yyyy-MM-dd}");
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"IT_Infrastructure_Audit_{DateTime.Now:yyyyMMdd}.csv",
                Title = "Export Executive Report"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                System.IO.File.WriteAllText(sfd.FileName, csv.ToString());
                MessageBox.Show($"Executive Report successfully exported to:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error generating report: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnAdd_MouseEnter(object? sender, EventArgs e) => btnAdd.BackColor = ColAccentHover;
    private void btnAdd_MouseLeave(object? sender, EventArgs e) => btnAdd.BackColor = ColAccent;
    private void btnFilters_MouseEnter(object? sender, EventArgs e) => btnFilters.BackColor = ColRowSelect;
    private void btnFilters_MouseLeave(object? sender, EventArgs e) => btnFilters.BackColor = Color.FromArgb(240, 244, 250);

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
