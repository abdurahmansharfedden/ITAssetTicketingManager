using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Forms;

public partial class AddStaffForm : Form
{
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);

    private readonly ApplicationDbContext _context;

    public AddStaffForm(ApplicationDbContext context)
    {
        _context = context;
        InitializeComponent();
        DialogScaler.Scale(this, 1.25f);
        
        cmbRole.DataSource = Enum.GetValues(typeof(StaffRole));
    }

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text) || 
            string.IsNullOrWhiteSpace(txtUsername.Text) || 
            string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_context.Staff.Any(s => s.Username.ToLower() == txtUsername.Text.Trim().ToLower()))
        {
            MessageBox.Show("Username already exists.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var newStaff = new Staff
        {
            FullName = txtFullName.Text.Trim(),
            Username = txtUsername.Text.Trim(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text),
            Role = (StaffRole)cmbRole.SelectedItem!
        };

        _context.Staff.Add(newStaff);
        _context.SaveChanges();

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnSave_MouseEnter(object? sender, EventArgs e) => btnSave.BackColor = ColAccentHover;
    private void btnSave_MouseLeave(object? sender, EventArgs e) => btnSave.BackColor = ColAccent;
}

