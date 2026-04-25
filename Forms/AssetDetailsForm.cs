using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

/// <summary>
/// Phase 12 — Asset Details Modal and Audit Logging.
/// Displays an editable view of a single <see cref="Asset"/> and a read-only
/// history grid showing its lifecycle events (from <see cref="AssetHistoryLog"/>).
/// </summary>
public sealed class AssetDetailsForm : Form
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

    // ── Fields ───────────────────────────────────────────────────────────────
    private readonly ApplicationDbContext _context;
    private readonly int _assetId;
    private readonly int _currentUserId;
    private Asset? _asset;

    // ── Controls ─────────────────────────────────────────────────────────────
    private readonly TextBox cmbDeviceName       = new();
    private readonly ComboBox cmbCategory        = new();
    private readonly ComboBox cmbStatus          = new();
    private readonly ComboBox cmbAssignedEmp     = new();
    private readonly Button btnSave              = new();
    private readonly DataGridView gridHistory    = new();

    // ── Helper class for Employee Dropdown ───────────────────────────────────
    private class EmployeeItem
    {
        public int? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public override string ToString() => Name;
    }

    public AssetDetailsForm(ApplicationDbContext context, int assetId, int currentUserId)
    {
        _context = context;
        _assetId = assetId;
        _currentUserId = currentUserId;

        BuildUI();
        LoadData();
    }

    // =========================================================================
    //  UI CONSTRUCTION
    // =========================================================================

    private void BuildUI()
    {
        Text            = "Asset Details";
        StartPosition   = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox     = false;
        BackColor       = ColCard;
        Size            = new Size(750, 700);
        Font            = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);

        var pnlTop = BuildTopSection();
        var pnlBottom = BuildBottomSection();

        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
    }

    private Panel BuildTopSection()
    {
        var pnl = new Panel
        {
            Dock    = DockStyle.Top,
            Height  = 300,
            Padding = new Padding(32),
        };

        var lblTitle = new Label
        {
            Text      = "Asset Information",
            Font      = new Font("Segoe UI", 16f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColHeading,
            AutoSize  = true,
            Location  = new Point(32, 24),
        };

        // Device Name (Read-only for now, but editable if required)
        var lblName = CreateLabel("Device Make/Model", 80);
        cmbDeviceName.Location = new Point(32, 100);
        cmbDeviceName.Size = new Size(250, 30);
        cmbDeviceName.BorderStyle = BorderStyle.FixedSingle;

        // Category
        var lblCategory = CreateLabel("Category", 80, 300);
        cmbCategory.Location = new Point(300, 100);
        cmbCategory.Size = new Size(250, 30);
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

        // Status
        var lblStatus = CreateLabel("Status", 150);
        cmbStatus.Location = new Point(32, 170);
        cmbStatus.Size = new Size(250, 30);
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

        // Assigned Employee
        var lblEmp = CreateLabel("Assigned Employee", 150, 300);
        cmbAssignedEmp.Location = new Point(300, 170);
        cmbAssignedEmp.Size = new Size(250, 30);
        cmbAssignedEmp.DropDownStyle = ComboBoxStyle.DropDownList;

        // Save Button
        btnSave.Text = "Save Changes";
        btnSave.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        btnSave.ForeColor = Color.White;
        btnSave.BackColor = ColAccent;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Cursor = Cursors.Hand;
        btnSave.Size = new Size(150, 40);
        btnSave.Location = new Point(32, 230);
        btnSave.Click += OnSaveClicked;

        btnSave.MouseEnter += (_, _) => btnSave.BackColor = ColAccentHover;
        btnSave.MouseLeave += (_, _) => btnSave.BackColor = ColAccent;

        pnl.Controls.AddRange([
            lblTitle, lblName, cmbDeviceName, lblCategory, cmbCategory,
            lblStatus, cmbStatus, lblEmp, cmbAssignedEmp, btnSave
        ]);

        return pnl;
    }

    private Panel BuildBottomSection()
    {
        var pnl = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(32, 0, 32, 32),
        };

        var lblHistory = new Label
        {
            Text = "Lifecycle History",
            Font = new Font("Segoe UI", 12f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColHeading,
            AutoSize = true,
            Dock = DockStyle.Top // Lock to the top edge of the panel
        };

        // An invisible spacer to give 16px of breathing room below the label
        var spacer = new Panel { Dock = DockStyle.Top, Height = 16 };

        ConfigureGrid();

        var gridWrapper = new Panel
        {
            // By using Fill instead of fixed sizes, it will aggressively eat 
            // 100% of the remaining horizontal and vertical space!
            Dock = DockStyle.Fill
        };
        gridHistory.Dock = DockStyle.Fill;
        gridWrapper.Controls.Add(gridHistory);

        // Add them to the panel
        pnl.Controls.Add(lblHistory);
        pnl.Controls.Add(spacer);
        pnl.Controls.Add(gridWrapper);

        // 1. Tell the grid to take a backseat and fill whatever space is left
        gridWrapper.BringToFront();

        // 2. Tell the spacer to claim the top edge
        spacer.SendToBack();

        // 3. Tell the label to claim the very, VERY top edge
        lblHistory.SendToBack();

        return pnl;
    }

    private void ConfigureGrid()
    {
        gridHistory.BackgroundColor = ColCard;
        gridHistory.BorderStyle     = BorderStyle.None;
        gridHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridHistory.RowHeadersVisible = false;
        gridHistory.ReadOnly        = true;
        gridHistory.AllowUserToAddRows = false;
        
        gridHistory.EnableHeadersVisualStyles               = false;
        gridHistory.ColumnHeadersDefaultCellStyle.BackColor = ColHeaderBg;
        gridHistory.ColumnHeadersDefaultCellStyle.ForeColor = ColSubText;
        gridHistory.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 8f, FontStyle.Bold);
        gridHistory.ColumnHeadersBorderStyle                = DataGridViewHeaderBorderStyle.None;
        gridHistory.ColumnHeadersHeight                     = 35;
        
        gridHistory.RowTemplate.Height                  = 40;
        gridHistory.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 244, 250);
        gridHistory.DefaultCellStyle.SelectionForeColor = ColHeading;
        gridHistory.AutoSizeColumnsMode                 = DataGridViewAutoSizeColumnsMode.Fill;
        
        gridHistory.RowPrePaint += (_, e) => e.PaintParts &= ~DataGridViewPaintParts.Focus;
    }

    private Label CreateLabel(string text, int y, int x = 32) => new()
    {
        Text      = text,
        Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold, GraphicsUnit.Point),
        ForeColor = ColSubText,
        Location  = new Point(x, y),
        AutoSize  = true,
    };

    // =========================================================================
    //  DATA LOADING
    // =========================================================================

    private void LoadData()
    {
        // Setup dropdowns
        cmbCategory.DataSource = Enum.GetValues(typeof(AssetCategory));
        cmbStatus.DataSource   = Enum.GetValues(typeof(AssetStatus));

        var employees = _context.Employees
            .OrderBy(e => e.FullName)
            .Select(e => new EmployeeItem { Id = e.Id, Name = e.FullName })
            .ToList();
        
        employees.Insert(0, new EmployeeItem { Id = null, Name = "-- Unassigned --" });
        cmbAssignedEmp.DataSource = employees;
        cmbAssignedEmp.DisplayMember = "Name";
        cmbAssignedEmp.ValueMember = "Id";

        // Load asset
        _asset = _context.Assets
            .Include(a => a.AssignedEmployee)
            .FirstOrDefault(a => a.Id == _assetId);

        if (_asset != null)
        {
            cmbDeviceName.Text = _asset.MakeModel;
            cmbCategory.SelectedItem = _asset.Category;
            cmbStatus.SelectedItem = _asset.Status;

            if (_asset.AssignedEmployeeId.HasValue)
                cmbAssignedEmp.SelectedValue = _asset.AssignedEmployeeId.Value;
            else
                cmbAssignedEmp.SelectedIndex = 0;
        }

        LoadHistory();
    }

    private void LoadHistory()
    {
        var logs = _context.AssetLogs
            .AsNoTracking()
            .Include(l => l.PerformedByStaff)
            .Where(l => l.AssetId == _assetId)
            .OrderByDescending(l => l.Timestamp)
            .Select(l => new
            {
                Date          = l.Timestamp.ToLocalTime().ToString("MMM dd, yyyy HH:mm"),
                ActionType    = l.ActionType,
                PreviousState = l.PreviousState ?? "-",
                NewState      = l.NewState ?? "-",
                PerformedBy   = l.PerformedByStaff.FullName
            })
            .ToList();

        gridHistory.DataSource = logs;

        gridHistory.Columns["Date"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        gridHistory.Columns["ActionType"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        gridHistory.Columns["PreviousState"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
    }

    // =========================================================================
    //  SAVE LOGIC (AUDIT LOGGING)
    // =========================================================================

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        if (_asset == null) return;

        bool hasChanges = false;

        // The ApplicationDbContext has an InterceptAssetStatusChanges() method
        // which automatically records AssetStatus changes if CurrentStaffId is set.
        _context.CurrentStaffId = _currentUserId;

        // 1. Update MakeModel/Category
        _asset.MakeModel = cmbDeviceName.Text;
        _asset.Category = (AssetCategory)cmbCategory.SelectedItem!;

        // 2. Check Status
        var newStatus = (AssetStatus)cmbStatus.SelectedItem!;
        if (_asset.Status != newStatus)
        {
            _asset.Status = newStatus;
            hasChanges = true;
            // We intentionally DO NOT manually create a log for Status here, 
            // because our ApplicationDbContext.SaveChanges() interceptor 
            // from Phase 10 natively handles Status changes.
        }

        // 3. Check AssignedEmployeeId
        int? newEmpId = (int?)cmbAssignedEmp.SelectedValue;
        if (_asset.AssignedEmployeeId != newEmpId)
        {
            string prevName = _asset.AssignedEmployee?.FullName ?? "Unassigned";
            
            _asset.AssignedEmployeeId = newEmpId;
            hasChanges = true;

            // Resolve new employee name for the log
            string newName = "Unassigned";
            if (newEmpId.HasValue)
            {
                var emp = _context.Employees.Find(newEmpId.Value);
                if (emp != null) newName = emp.FullName;
            }

            // Create manual audit log for Assignment Change
            var log = new AssetHistoryLog
            {
                AssetId            = _asset.Id,
                PerformedByStaffId = _currentUserId,
                Timestamp          = DateTime.UtcNow,
                ActionType         = "Assignment Change",
                PreviousState      = prevName,
                NewState           = newName,
                SystemNote         = "Asset assignment was modified manually."
            };
            _context.AssetLogs.Add(log);
        }

        if (hasChanges || _context.ChangeTracker.HasChanges())
        {
            _context.SaveChanges();
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            Close();
        }
    }
}
