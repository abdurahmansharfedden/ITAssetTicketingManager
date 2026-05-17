using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

public partial class AssetDetailsForm : Form
{
    // ── Palette ───────────────────────────────────────────────────────────────
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColHeading     = Color.FromArgb(22, 32, 56);
    private static readonly Color ColHeaderBg    = Color.FromArgb(248, 249, 251);
    private static readonly Color ColSubText     = Color.FromArgb(120, 130, 148);
    private static readonly Color ColCard        = Color.White;

    // ── Fields ───────────────────────────────────────────────────────────────
    private readonly ApplicationDbContext _context;
    private readonly int _assetId;
    private readonly int _currentUserId;
    private Asset? _asset;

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

        InitializeComponent();
        DialogScaler.Scale(this, 1.25f);
        ConfigureGrid();
        LoadData();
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
        // Build a staffId → name lookup (Include is a no-op in the in-memory layer)
        var staffLookup = _context.Staff.ToDictionary(s => s.Id, s => s.FullName);

        var logs = _context.AssetLogs
            .Where(l => l.AssetId == _assetId)
            .OrderByDescending(l => l.Timestamp)
            .Select(l => new
            {
                Date          = l.Timestamp.ToLocalTime().ToString("MMM dd, yyyy HH:mm"),
                ActionType    = l.ActionType,
                PreviousState = l.PreviousState ?? "-",
                NewState      = l.NewState ?? "-",
                PerformedBy   = staffLookup.TryGetValue(l.PerformedByStaffId, out var name) ? name : "System"
            })
            .ToList();

        gridHistory.DataSource = logs;

        gridHistory.Columns["Date"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        gridHistory.Columns["ActionType"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        gridHistory.Columns["PreviousState"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
    }

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        if (_asset == null) return;

        bool hasChanges = false;

        _context.CurrentStaffId = _currentUserId;

        _asset.MakeModel = cmbDeviceName.Text;
        _asset.Category = (AssetCategory)cmbCategory.SelectedItem!;

        var newStatus = (AssetStatus)cmbStatus.SelectedItem!;
        if (_asset.Status != newStatus)
        {
            _asset.Status = newStatus;
            hasChanges = true;
        }

        int? newEmpId = (int?)cmbAssignedEmp.SelectedValue;
        if (_asset.AssignedEmployeeId != newEmpId)
        {
            string prevName = _asset.AssignedEmployee?.FullName ?? "Unassigned";
            
            hasChanges = true;

            string newName = "Unassigned";
            Employee? newEmp = null;
            if (newEmpId.HasValue)
            {
                newEmp = _context.Employees.Find(newEmpId.Value);
                if (newEmp != null) newName = newEmp.FullName;
            }

            // Update both the FK and the navigation property so the
            // in-memory object graph stays consistent for grid reloads.
            _asset.AssignedEmployeeId = newEmpId;
            _asset.AssignedEmployee   = newEmp;

            var log = new AssetHistoryLog
            {
                Id                 = _context.AssetLogs.Count + 1,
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

    private void btnSave_MouseEnter(object? sender, EventArgs e) => btnSave.BackColor = ColAccentHover;
    private void btnSave_MouseLeave(object? sender, EventArgs e) => btnSave.BackColor = ColAccent;
}

