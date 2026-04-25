using ITAssetTicketingManager.Data;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

/// <summary>
/// Phase 7 — Hardware Inventory View.
/// Displays all <see cref="Asset"/> records in a flat, modern <see cref="DataGridView"/>.
/// Injected into <see cref="MainLayoutForm"/> via <c>SwitchView()</c> when the
/// "Hardware Inventory" nav button is clicked.
/// </summary>
public sealed class InventoryUserControl : UserControl
{
    // ── Palette (mirrors the shell theme) ────────────────────────────────────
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
    private readonly DataGridView gridInventory  = new();
    private readonly TextBox      txtSearch      = new();
    private readonly Label        lblRecordCount = new();

    // ── Constructor ──────────────────────────────────────────────────────────
    public InventoryUserControl() => BuildUI();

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
            Text      = "Hardware Inventory",
            Font      = new Font("Segoe UI", 20f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColHeading,
            AutoSize  = false,
            Dock      = DockStyle.Left,
            Width     = 320,
            TextAlign = ContentAlignment.MiddleLeft,
        };

        // ── Right-hand toolbar (flows right-to-left via docking order) ─────
        var btnAdd = BuildHeaderButton("＋  Add New Equipment", ColAccent, ColAccentHover);
        btnAdd.Name   = "BtnAddNewEquipment";
        btnAdd.Width  = 185;
        btnAdd.Dock   = DockStyle.Right;

        var btnFilters = BuildHeaderButton("⚙  Filters", Color.FromArgb(240, 244, 250), ColRowSelect);
        btnFilters.ForeColor = ColAccent;
        btnFilters.Name      = "BtnFilters";
        btnFilters.Width     = 105;
        btnFilters.Dock      = DockStyle.Right;

        // Search box
        txtSearch.Name        = "TxtSearchInventory";
        txtSearch.PlaceholderText = "Search by ID, name...";
        txtSearch.Font        = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        txtSearch.BorderStyle = BorderStyle.FixedSingle;
        txtSearch.BackColor   = Color.FromArgb(248, 249, 251);
        txtSearch.ForeColor   = ColHeading;
        txtSearch.Dock        = DockStyle.Right;
        txtSearch.Width       = 240;

        // Spacer between search box and filters button
        var spacer = new Panel { Width = 8, Dock = DockStyle.Right, BackColor = ColCard };

        // Container to vertically centre right-side controls
        var rightContainer = new Panel
        {
            Dock      = DockStyle.Right,
            Width     = 560,
            BackColor = ColCard,
        };

        // We centre them vertically by wrapping in a FlowLayoutPanel
        var flow = new FlowLayoutPanel
        {
            Dock          = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents  = false,
            BackColor     = Color.Transparent,
            Padding       = new Padding(0, 16, 0, 0),
        };

        // Search field with inline sizing
        var searchPanel = new Panel
        {
            Width     = 240,
            Height    = 36,
            BackColor = Color.FromArgb(248, 249, 251),
            Margin    = new Padding(6, 0, 0, 0),
        };

        // Draw custom rounded border for search
        searchPanel.Paint += (_, e) =>
        {
            using var pen = new Pen(ColBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, searchPanel.Width - 1, searchPanel.Height - 1);
        };

        txtSearch.Dock        = DockStyle.Fill;
        txtSearch.BorderStyle = BorderStyle.None;
        txtSearch.BackColor   = Color.FromArgb(248, 249, 251);
        searchPanel.Controls.Add(txtSearch);

        // Filters button (icon style)
        var btnFilters2 = new Button
        {
            Text      = "⚙  Filters",
            Name      = "BtnFilters",
            Width     = 100,
            Height    = 36,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = ColAccent,
            BackColor = Color.FromArgb(240, 244, 250),
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand,
            Margin    = new Padding(6, 0, 0, 0),
        };
        btnFilters2.FlatAppearance.BorderColor = ColBorder;
        btnFilters2.FlatAppearance.BorderSize  = 1;
        btnFilters2.MouseEnter += (_, _) => btnFilters2.BackColor = ColRowSelect;
        btnFilters2.MouseLeave += (_, _) => btnFilters2.BackColor = Color.FromArgb(240, 244, 250);

        // Add Equipment button
        var btnAdd2 = new Button
        {
            Text      = "＋  Add New Equipment",
            Name      = "BtnAddNewEquipment",
            Width     = 185,
            Height    = 36,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.White,
            BackColor = ColAccent,
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand,
            Margin    = new Padding(6, 0, 0, 0),
        };
        btnAdd2.FlatAppearance.BorderSize = 0;
        btnAdd2.MouseEnter += (_, _) => btnAdd2.BackColor = ColAccentHover;
        btnAdd2.MouseLeave += (_, _) => btnAdd2.BackColor = ColAccent;

        btnAdd2.Click += (_, _) =>
        {
            using var ctx = DbContextFactory.Create();
            using var form = new AddAssetForm(ctx, 1);
            if (form.ShowDialog() == DialogResult.OK)
            {
                using var reloadCtx = DbContextFactory.Create();
                LoadData(reloadCtx);
            }
        };

        // ── NEW: Executive Export Button ───────────────────────────────────
        var btnExport = new Button
        {
            Text = "⬇  Export CSV",
            Name = "BtnExportCSV",
            Width = 130,
            Height = 36,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.White,
            BackColor = Color.FromArgb(40, 167, 69), // Enterprise Green
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Margin = new Padding(6, 0, 0, 0),
        };
        btnExport.FlatAppearance.BorderSize = 0;
        btnExport.Click += OnExportClicked;

        // ── Add to Flow Container ──────────────────────────────────────────
        flow.Controls.Add(btnAdd2);
        flow.Controls.Add(btnExport);   // <--- Drops right next to the Add button
        flow.Controls.Add(btnFilters2);
        flow.Controls.Add(searchPanel);

        rightContainer.Controls.Add(flow);

        flow.Controls.Add(btnAdd2);
        flow.Controls.Add(btnFilters2);
        flow.Controls.Add(searchPanel);

        rightContainer.Controls.Add(flow);

        // Wire up search filter
        txtSearch.TextChanged += (_, _) => ApplySearchFilter();

        pnl.Controls.Add(rightContainer);
        pnl.Controls.Add(lblTitle);

        return pnl;
    }

    private static Button BuildHeaderButton(string text, Color backColor, Color hoverColor)
    {
        var btn = new Button
        {
            Text      = text,
            Height    = 36,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = Color.White,
            BackColor = backColor,
            FlatStyle = FlatStyle.Flat,
            Cursor    = Cursors.Hand,
            Margin    = new Padding(6, 17, 0, 0),
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.MouseEnter += (_, _) => btn.BackColor = hoverColor;
        btn.MouseLeave += (_, _) => btn.BackColor = backColor;
        return btn;
    }

    //Event handler for the Export button click
    private void OnExportClicked(object? sender, EventArgs e)
    {
        try
        {
            // 1. Fetch fresh data directly using your DbContextFactory
            using var ctx = DbContextFactory.Create();
            var allAssets = ctx.Assets
                .Include(a => a.AssignedEmployee)
                .ToList();

            if (allAssets.Count == 0)
            {
                MessageBox.Show("No assets available to export.", "Export Aborted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Build the CSV content
            var csv = new System.Text.StringBuilder();

            // Header Row
            csv.AppendLine("Asset ID,Device Make/Model,Category,Status,Assigned Employee,Export Date");

            // Data Rows
            foreach (var asset in allAssets)
            {
                string employeeName = asset.AssignedEmployee != null ? asset.AssignedEmployee.FullName : "Unassigned";

                // Wrap the model in quotes in case it has commas in the name (e.g., "Apple, Inc. MacBook")
                string model = $"\"{asset.MakeModel}\"";

                csv.AppendLine($"{asset.AssetTag},{model},{asset.Category},{asset.Status},{employeeName},{DateTime.UtcNow:yyyy-MM-dd}");
            }

            // 3. Prompt user for save location
            using var sfd = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"IT_Infrastructure_Audit_{DateTime.Now:yyyyMMdd}.csv",
                Title = "Export Executive Report"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                // 4. Write the file
                System.IO.File.WriteAllText(sfd.FileName, csv.ToString());
                MessageBox.Show($"Executive Report successfully exported to:\n{sfd.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error generating report: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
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

        // White card container for the grid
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

        // ── Toolbar strip above the grid (count + subtle label) ───────────
        var strip = new Panel
        {
            Dock      = DockStyle.Top,
            Height    = 42,
            BackColor = ColCard,
            Padding   = new Padding(16, 0, 16, 0),
        };

        var lblAssets = new Label
        {
            Text      = "ALL ASSETS",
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
        strip.Controls.Add(lblAssets);

        // Strip bottom divider
        strip.Paint += (_, e) =>
        {
            using var pen = new Pen(ColBorder, 1);
            e.Graphics.DrawLine(pen, 0, strip.Height - 1, strip.Width, strip.Height - 1);
        };

        // ── DataGridView ──────────────────────────────────────────────────
        ConfigureGrid();

        card.Controls.Add(gridInventory);   // Fill
        card.Controls.Add(strip);           // Top

        wrapper.Controls.Add(card);
        return wrapper;
    }

    // ── DataGridView configuration ─────────────────────────────────────────────

    private void ConfigureGrid()
    {
        gridInventory.Name = "gridInventory";
        gridInventory.Dock = DockStyle.Fill;

        // ── Visual flattening ──────────────────────────────────────────────
        gridInventory.BackgroundColor          = ColCard;
        gridInventory.BorderStyle              = BorderStyle.None;
        gridInventory.CellBorderStyle          = DataGridViewCellBorderStyle.SingleHorizontal;
        gridInventory.GridColor                = Color.FromArgb(238, 242, 246);

        // ── Row headers (left gutter) — hidden for flat look ──────────────
        gridInventory.RowHeadersVisible        = false;

        // ── Column headers ────────────────────────────────────────────────
        gridInventory.EnableHeadersVisualStyles              = false;
        gridInventory.ColumnHeadersDefaultCellStyle.BackColor = ColHeaderBg;
        gridInventory.ColumnHeadersDefaultCellStyle.ForeColor = ColSubText;
        gridInventory.ColumnHeadersDefaultCellStyle.Font     =
            new Font("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Point);
        gridInventory.ColumnHeadersDefaultCellStyle.Padding  = new Padding(10, 0, 0, 0);
        gridInventory.ColumnHeadersBorderStyle               = DataGridViewHeaderBorderStyle.Single;
        gridInventory.ColumnHeadersHeight                    = 38;
        gridInventory.ColumnHeadersHeightSizeMode            =
            DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        // ── Row style ─────────────────────────────────────────────────────
        gridInventory.RowTemplate.Height       = 45;
        gridInventory.DefaultCellStyle.Font    =
            new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        gridInventory.DefaultCellStyle.ForeColor          = ColHeading;
        gridInventory.DefaultCellStyle.BackColor          = ColCard;
        gridInventory.DefaultCellStyle.Padding            = new Padding(10, 0, 0, 0);
        gridInventory.DefaultCellStyle.SelectionBackColor = ColRowSelect;
        gridInventory.DefaultCellStyle.SelectionForeColor = ColHeading;

        // Alternating row colour — very subtle
        gridInventory.AlternatingRowsDefaultCellStyle.BackColor          = Color.FromArgb(251, 252, 254);
        gridInventory.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColRowSelect;
        gridInventory.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColHeading;

        // ── Behaviour ─────────────────────────────────────────────────────
        gridInventory.AutoSizeColumnsMode      = DataGridViewAutoSizeColumnsMode.Fill;
        gridInventory.SelectionMode            = DataGridViewSelectionMode.FullRowSelect;
        gridInventory.MultiSelect              = false;
        gridInventory.ReadOnly                 = true;
        gridInventory.AllowUserToAddRows       = false;
        gridInventory.AllowUserToDeleteRows    = false;
        gridInventory.AllowUserToResizeRows    = false;
        gridInventory.ScrollBars               = ScrollBars.Both;

        // Status-badge colour coding via row painting
        gridInventory.RowPrePaint += OnGridRowPrePaint;
        gridInventory.CellPainting += OnStatusCellPainting;

        // Asset Details form wiring
        gridInventory.CellDoubleClick += (_, e) =>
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
        };
    }

    // ── Row / cell painters ───────────────────────────────────────────────────

    private static void OnGridRowPrePaint(object? sender, DataGridViewRowPrePaintEventArgs e)
    {
        // Suppress the built-in focus rectangle — keeps the grid looking clean
        e.PaintParts &= ~DataGridViewPaintParts.Focus;
    }

    private void OnStatusCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        // Only style the "Status" column (index 3)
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

        // Draw pill badge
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

    // =========================================================================
    //  DATA BINDING
    // =========================================================================

    /// <summary>
    /// Queries the <see cref="ApplicationDbContext.Assets"/> table (with eager-loaded
    /// <see cref="Asset.AssignedEmployee"/>) and projects the results into a flat
    /// view-model list, which is then bound to <see cref="gridInventory"/>.
    /// </summary>
    /// <param name="context">
    /// A live <see cref="ApplicationDbContext"/> provided by the caller
    /// (ownership / disposal remains with the caller).
    /// </param>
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
                AssignedTo   = a.AssignedEmployee != null
                                   ? a.AssignedEmployee.FullName
                                   : "Unassigned",
            })
            .ToList();

        gridInventory.DataSource = rows;

        // ── Column header display names ────────────────────────────────────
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

    // ── Client-side search filter ─────────────────────────────────────────────

    private void ApplySearchFilter()
    {
        if (gridInventory.DataSource is not System.Collections.IList) return;

        string query = txtSearch.Text.Trim().ToLowerInvariant();

        gridInventory.CurrentCell = null;

        foreach (DataGridViewRow row in gridInventory.Rows)
        {
            bool match = string.IsNullOrEmpty(query)
                || row.Cells.Cast<DataGridViewCell>()
                            .Any(c => c.Value?.ToString()?.ToLowerInvariant()
                                       .Contains(query) == true);
            row.Visible = match;
        }
    }
}
