using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Forms;

/// <summary>
/// Phase 13 — Add New Hardware Form.
/// A modal dialog that allows staff to enter a new <see cref="Asset"/> into the system.
/// </summary>
public sealed class AddAssetForm : Form
{
    // ── Palette ───────────────────────────────────────────────────────────────
    private static readonly Color ColShell       = Color.FromArgb(244, 247, 246);
    private static readonly Color ColCard        = Color.White;
    private static readonly Color ColBorder      = Color.FromArgb(228, 232, 235);
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColHeading     = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText     = Color.FromArgb(120, 130, 148);

    // ── Fields ───────────────────────────────────────────────────────────────
    private readonly ApplicationDbContext _context;
    private readonly int _currentUserId;

    // ── Controls ─────────────────────────────────────────────────────────────
    private readonly TextBox cmbDeviceName       = new();
    private readonly ComboBox cmbCategory        = new();
    private readonly ComboBox cmbStatus          = new();
    private readonly ComboBox cmbAssignedEmp     = new();
    private readonly Button btnSave              = new();

    // ── Helper class for Employee Dropdown ───────────────────────────────────
    private class EmployeeItem
    {
        public int? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public override string ToString() => Name;
    }

    public AddAssetForm(ApplicationDbContext context, int currentUserId)
    {
        _context = context;
        _currentUserId = currentUserId;

        BuildUI();
        LoadData();
    }

    // =========================================================================
    //  UI CONSTRUCTION
    // =========================================================================

    private void BuildUI()
    {
        Text            = "Add Asset";
        StartPosition   = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox     = false;
        BackColor       = ColCard;
        Size            = new Size(600, 450);
        Font            = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);

        var pnl = new Panel
        {
            Dock    = DockStyle.Fill,
            Padding = new Padding(32),
        };

        var lblTitle = new Label
        {
            Text      = "Add New Hardware",
            Font      = new Font("Segoe UI", 16f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColHeading,
            AutoSize  = true,
            Location  = new Point(32, 24),
        };

        // Device Make/Model
        var lblName = CreateLabel("Device Make/Model", 80);
        cmbDeviceName.Location = new Point(32, 100);
        cmbDeviceName.Size = new Size(520, 30);
        cmbDeviceName.BorderStyle = BorderStyle.FixedSingle;

        // Category
        var lblCategory = CreateLabel("Category", 150);
        cmbCategory.Location = new Point(32, 170);
        cmbCategory.Size = new Size(250, 30);
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

        // Status
        var lblStatus = CreateLabel("Status", 150, 300);
        cmbStatus.Location = new Point(300, 170);
        cmbStatus.Size = new Size(250, 30);
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;

        // Assigned Employee
        var lblEmp = CreateLabel("Assigned Employee", 240);
        cmbAssignedEmp.Location = new Point(32, 260);
        cmbAssignedEmp.Size = new Size(520, 30);
        cmbAssignedEmp.DropDownStyle = ComboBoxStyle.DropDownList;

        // Save Button
        btnSave.Text = "Save Asset";
        btnSave.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        btnSave.ForeColor = Color.White;
        btnSave.BackColor = ColAccent;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Cursor = Cursors.Hand;
        btnSave.Size = new Size(150, 40);
        btnSave.Location = new Point(32, 330);
        btnSave.Click += OnSaveClicked;

        btnSave.MouseEnter += (_, _) => btnSave.BackColor = ColAccentHover;
        btnSave.MouseLeave += (_, _) => btnSave.BackColor = ColAccent;

        pnl.Controls.AddRange([
            lblTitle, lblName, cmbDeviceName, lblCategory, cmbCategory,
            lblStatus, cmbStatus, lblEmp, cmbAssignedEmp, btnSave
        ]);

        Controls.Add(pnl);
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
        cmbStatus.SelectedItem = AssetStatus.Storage; // Default to Storage

        var employees = _context.Employees
            .OrderBy(e => e.FullName)
            .Select(e => new EmployeeItem { Id = e.Id, Name = e.FullName })
            .ToList();
        
        employees.Insert(0, new EmployeeItem { Id = null, Name = "-- Unassigned --" });
        cmbAssignedEmp.DataSource = employees;
        cmbAssignedEmp.DisplayMember = "Name";
        cmbAssignedEmp.ValueMember = "Id";
        cmbAssignedEmp.SelectedIndex = 0; // Default to Unassigned
    }

    // =========================================================================
    //  SAVE LOGIC
    // =========================================================================

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        string makeModel = cmbDeviceName.Text.Trim();

        if (string.IsNullOrEmpty(makeModel))
        {
            MessageBox.Show("Please enter the Device Make/Model.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Set staff ID for the audit interceptor
        _context.CurrentStaffId = _currentUserId;

        var newAsset = new Asset
        {
            AssetTag           = $"TAG-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
            MakeModel          = makeModel,
            Category           = (AssetCategory)cmbCategory.SelectedItem!,
            Status             = (AssetStatus)cmbStatus.SelectedItem!,
            AssignedEmployeeId = (int?)cmbAssignedEmp.SelectedValue
        };

        _context.Assets.Add(newAsset);
        _context.SaveChanges();

        DialogResult = DialogResult.OK;
        Close();
    }
}
