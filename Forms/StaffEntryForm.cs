using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Forms;

public partial class StaffEntryForm : Form
{
    private readonly ApplicationDbContext _context;

    // Palette
    private static readonly Color ColAccent = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColText = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText = Color.FromArgb(120, 130, 148);

    public StaffEntryForm(ApplicationDbContext context)
    {
        _context = context;
        InitializeComponent();
        DialogScaler.Scale(this, 1.25f);
        LoadRoles();
    }

    private void LoadRoles()
    {
        cmbRole.DataSource = Enum.GetValues(typeof(StaffRole));
    }

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
            string.IsNullOrWhiteSpace(txtUsername.Text) ||
            string.IsNullOrWhiteSpace(txtPassword.Text) ||
            cmbRole.SelectedItem == null)
        {
            MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string hashedPw = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text);

        var newStaff = new Staff
        {
            FullName = txtFullName.Text.Trim(),
            Username = txtUsername.Text.Trim(),
            Role = (StaffRole)cmbRole.SelectedItem,
            PasswordHash = hashedPw
        };

        _context.Staff.Add(newStaff);
        _context.SaveChanges();

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnSave_MouseEnter(object? sender, EventArgs e) => btnSave.BackColor = ColAccentHover;
    private void btnSave_MouseLeave(object? sender, EventArgs e) => btnSave.BackColor = ColAccent;

    private void btnCancel_MouseEnter(object? sender, EventArgs e) => btnCancel.ForeColor = ColText;
    private void btnCancel_MouseLeave(object? sender, EventArgs e) => btnCancel.ForeColor = ColSubText;
    
    private void btnCancel_Click(object? sender, EventArgs e) => Close();
}

