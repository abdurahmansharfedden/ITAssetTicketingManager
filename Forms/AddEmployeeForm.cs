using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Forms;

public partial class AddEmployeeForm : Form
{
    // ── Palette ───────────────────────────────────────────────────────────────
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);

    // ── Fields ───────────────────────────────────────────────────────────────
    private readonly ApplicationDbContext _context;

    public AddEmployeeForm(ApplicationDbContext context)
    {
        _context = context;
        InitializeComponent();
        DialogScaler.Scale(this, 1.25f);
    }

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

    private void btnSave_MouseEnter(object? sender, EventArgs e) => btnSave.BackColor = ColAccentHover;
    private void btnSave_MouseLeave(object? sender, EventArgs e) => btnSave.BackColor = ColAccent;
}

