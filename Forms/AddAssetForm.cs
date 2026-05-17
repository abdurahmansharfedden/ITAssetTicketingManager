using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Forms;

public partial class AddAssetForm : Form
{
    // ── Palette ───────────────────────────────────────────────────────────────
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);

    // ── Fields ───────────────────────────────────────────────────────────────
    private readonly ApplicationDbContext _context;
    private readonly int _currentUserId;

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

        InitializeComponent();
        DialogScaler.Scale(this, 1.25f);
        LoadData();
    }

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

        int quantity = (int)numQuantity.Value;

        for (int i = 0; i < quantity; i++)
        {
            var newAsset = new Asset
            {
                AssetTag           = $"TAG-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
                MakeModel          = makeModel,
                Category           = (AssetCategory)cmbCategory.SelectedItem!,
                Status             = (AssetStatus)cmbStatus.SelectedItem!,
                AssignedEmployeeId = (int?)cmbAssignedEmp.SelectedValue
            };

            _context.Assets.Add(newAsset);
        }
        _context.SaveChanges();

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnSave_MouseEnter(object? sender, EventArgs e) => btnSave.BackColor = ColAccentHover;
    private void btnSave_MouseLeave(object? sender, EventArgs e) => btnSave.BackColor = ColAccent;
}

