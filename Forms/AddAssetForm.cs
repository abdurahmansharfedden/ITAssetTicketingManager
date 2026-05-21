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
        cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
        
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

        cmbCategory_SelectedIndexChanged(null, EventArgs.Empty);
    }

    private void cmbCategory_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Clear previous dynamic fields
        pnlDynamicFields.Controls.Clear();

        if (cmbCategory.SelectedItem == null) return;
        var category = (AssetCategory)cmbCategory.SelectedItem;

        int currentY = 0;
        
        void AddField(string labelText, string controlName, bool isCombobox = false, string[]? options = null)
        {
            var lbl = new Label
            {
                Text = labelText,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(120, 130, 148),
                Location = new Point(0, currentY),
                AutoSize = true
            };
            pnlDynamicFields.Controls.Add(lbl);

            Control input;
            if (isCombobox && options != null)
            {
                var cmb = new ComboBox
                {
                    Name = controlName,
                    Location = new Point(0, currentY + 20),
                    Size = new Size(250, 30),
                    DropDownStyle = ComboBoxStyle.DropDown,
                    Tag = labelText
                };
                cmb.Items.AddRange(options);
                input = cmb;
            }
            else
            {
                input = new TextBox
                {
                    Name = controlName,
                    Location = new Point(0, currentY + 20),
                    Size = new Size(520, 30),
                    BorderStyle = BorderStyle.FixedSingle,
                    Tag = labelText
                };
            }
            
            pnlDynamicFields.Controls.Add(input);
            currentY += 60;
        }

        switch (category)
        {
            case AssetCategory.Desktop:
                AddField("CPU Model", "txtCPU");
                AddField("RAM Capacity", "txtRAM");
                AddField("Storage Capacity & Type", "txtStorage");
                break;
            case AssetCategory.Laptop:
                AddField("CPU Model", "txtCPU");
                AddField("RAM Capacity", "txtRAM");
                AddField("Storage Capacity & Type", "txtStorage");
                AddField("Screen Size", "txtScreen");
                break;
            case AssetCategory.Server:
                AddField("CPU Details", "txtCPU");
                AddField("RAM Capacity", "txtRAM");
                AddField("Storage Array / RAID Setup", "txtStorage");
                break;
            case AssetCategory.StorageDevice:
                AddField("Total Capacity", "txtCapacity");
                AddField("Type", "txtType");
                break;
            case AssetCategory.Printer:
                AddField("Print Technology", "cmbPrintTech", true, new[] { "Laser", "Inkjet", "Thermal" });
                AddField("Output Type", "cmbOutput", true, new[] { "Color", "Monochrome" });
                AddField("Printer Type", "txtType");
                break;
            case AssetCategory.Displays:
                AddField("Resolution", "txtRes");
                AddField("Panel Size", "txtSize");
                break;
            case AssetCategory.Peripheral:
                AddField("Connection Type", "cmbConn", true, new[] { "Wired", "Wireless USB", "Bluetooth" });
                AddField("Power Source", "txtPower");
                break;
            case AssetCategory.SoftwareLicense:
                AddField("Software", "txtSoftware");
                AddField("License Key", "txtKey");
                AddField("Seat Count", "txtSeats");
                AddField("Expiration/Renewal Date", "txtExp");
                break;
        }

        pnlDynamicFields.Height = currentY;

        // Reposition everything below
        int startY = pnlDynamicFields.Bottom + 10;
        lblQuantity.Top = startY;
        numQuantity.Top = startY + 20;
        
        lblEmp.Top = startY + 70;
        cmbAssignedEmp.Top = startY + 90;
        
        btnSave.Top = startY + 160;
        
        // Update Form Height
        this.ClientSize = new Size(this.ClientSize.Width, btnSave.Bottom + 32);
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

        // Serialize dynamic fields
        var detailsDict = new Dictionary<string, string>();
        foreach (Control c in pnlDynamicFields.Controls)
        {
            if (c is TextBox txt && txt.Tag != null)
                detailsDict[txt.Tag.ToString()!] = txt.Text;
            else if (c is ComboBox cmb && cmb.Tag != null)
                detailsDict[cmb.Tag.ToString()!] = cmb.Text;
        }
        string detailsJson = System.Text.Json.JsonSerializer.Serialize(detailsDict);

        int quantity = (int)numQuantity.Value;

        for (int i = 0; i < quantity; i++)
        {
            var newAsset = new Asset
            {
                AssetTag           = $"TAG-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
                MakeModel          = makeModel,
                Category           = (AssetCategory)cmbCategory.SelectedItem!,
                Status             = (AssetStatus)cmbStatus.SelectedItem!,
                AssignedEmployeeId = (int?)cmbAssignedEmp.SelectedValue,
                AdditionalDetails  = detailsJson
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

