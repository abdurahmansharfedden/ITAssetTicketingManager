using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Forms;

/// <summary>
/// Phase 14 — Employee Roster Creation Flow.
/// A modal dialog that allows staff to register a new <see cref="Employee"/> into the system.
/// </summary>
public sealed class AddEmployeeForm : Form
{
    // ── Palette ───────────────────────────────────────────────────────────────
    private static readonly Color ColCard        = Color.White;
    private static readonly Color ColBorder      = Color.FromArgb(228, 232, 235);
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColHeading     = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText     = Color.FromArgb(120, 130, 148);
    private static readonly Color ColInputBg     = Color.FromArgb(248, 249, 251);

    // ── Fields ───────────────────────────────────────────────────────────────
    private readonly ApplicationDbContext _context;

    // ── Controls ─────────────────────────────────────────────────────────────
    private readonly TextBox txtFullName   = new();
    private readonly TextBox txtEmail      = new();
    private readonly TextBox txtDepartment = new();
    private readonly Button  btnSave       = new();

    public AddEmployeeForm(ApplicationDbContext context)
    {
        _context = context;
        BuildUI();
    }

    // =========================================================================
    //  UI CONSTRUCTION
    // =========================================================================

    private void BuildUI()
    {
        Text            = "Add Employee";
        StartPosition   = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox     = false;
        BackColor       = ColCard;
        Size            = new Size(400, 500);
        Font            = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);

        var pnl = new Panel
        {
            Dock    = DockStyle.Fill,
            Padding = new Padding(32),
        };

        var lblTitle = new Label
        {
            Text      = "Register New Employee",
            Font      = new Font("Segoe UI", 16f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColHeading,
            AutoSize  = true,
            Location  = new Point(32, 24),
        };

        int yPos = 80;
        int inputWidth = 320;

        // Full Name
        var lblName = CreateLabel("Full Name", yPos);
        txtFullName.Location = new Point(32, yPos + 24);
        txtFullName.Size = new Size(inputWidth, 34);
        StyleInputBox(txtFullName);
        yPos += 80;

        // Corporate Email
        var lblEmail = CreateLabel("Corporate Email", yPos);
        txtEmail.Location = new Point(32, yPos + 24);
        txtEmail.Size = new Size(inputWidth, 34);
        StyleInputBox(txtEmail);
        yPos += 80;

        // Department
        var lblDept = CreateLabel("Department", yPos);
        txtDepartment.Location = new Point(32, yPos + 24);
        txtDepartment.Size = new Size(inputWidth, 34);
        StyleInputBox(txtDepartment);
        yPos += 80;

        // Save Button
        btnSave.Text = "Save Employee";
        btnSave.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        btnSave.ForeColor = Color.White;
        btnSave.BackColor = ColAccent;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Cursor = Cursors.Hand;
        btnSave.Size = new Size(150, 42);
        btnSave.Location = new Point(32, yPos + 10);
        btnSave.Click += OnSaveClicked;

        btnSave.MouseEnter += (_, _) => btnSave.BackColor = ColAccentHover;
        btnSave.MouseLeave += (_, _) => btnSave.BackColor = ColAccent;

        pnl.Controls.AddRange([
            lblTitle, 
            lblName, txtFullName, 
            lblEmail, txtEmail, 
            lblDept, txtDepartment, 
            btnSave
        ]);

        Controls.Add(pnl);
    }

    private static Label CreateLabel(string text, int y) => new()
    {
        Text      = text,
        Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold, GraphicsUnit.Point),
        ForeColor = ColSubText,
        Location  = new Point(32, y),
        AutoSize  = true,
    };

    private static void StyleInputBox(TextBoxBase box)
    {
        box.Font        = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        box.BorderStyle = BorderStyle.FixedSingle;
        box.BackColor   = ColInputBg;
        box.ForeColor   = ColHeading;
    }

    // =========================================================================
    //  SAVE LOGIC
    // =========================================================================

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        string fullName   = txtFullName.Text.Trim();
        string email      = txtEmail.Text.Trim();
        string department = txtDepartment.Text.Trim();

        if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email))
        {
            MessageBox.Show("Please enter both Full Name and Corporate Email.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var newEmployee = new Employee
        {
            FullName   = fullName,
            Email      = email,
            Department = department,
        };

        _context.Employees.Add(newEmployee);
        _context.SaveChanges();

        DialogResult = DialogResult.OK;
        Close();
    }
}
