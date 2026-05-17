using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Forms;

public partial class EditStaffForm : Form
{
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColDanger      = Color.FromArgb(220, 53, 69);
    private static readonly Color ColDangerHover = Color.FromArgb(200, 35, 51);

    private readonly ApplicationDbContext _context;
    private readonly int _staffId;

    public EditStaffForm(ApplicationDbContext context, int staffId)
    {
        _context = context;
        _staffId = staffId;

        InitializeComponent();
        DialogScaler.Scale(this, 1.25f);

        cmbRole.DataSource = Enum.GetValues(typeof(StaffRole));

        LoadStaffData();
    }

    private void LoadStaffData()
    {
        var staff = _context.Staff.Find(_staffId);
        if (staff == null)
        {
            MessageBox.Show("Staff member not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }

        txtFullName.Text = staff.FullName;
        txtUsername.Text = staff.Username;
        cmbRole.SelectedItem = staff.Role;

        // Disable delete for self
        if (staff.Id == ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Id)
        {
            btnDelete.Enabled = false;
            btnDelete.BackColor = Color.FromArgb(180, 180, 180);
        }
    }

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
            string.IsNullOrWhiteSpace(txtUsername.Text))
        {
            MessageBox.Show("Full Name and Username are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var staff = _context.Staff.Find(_staffId);
        if (staff == null) return;

        // Check for duplicate username (excluding self)
        string newUsername = txtUsername.Text.Trim().ToLower();
        if (_context.Staff.Any(s => s.Id != _staffId && s.Username.ToLower() == newUsername))
        {
            MessageBox.Show("Username already taken by another staff member.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        staff.FullName = txtFullName.Text.Trim();
        staff.Username = txtUsername.Text.Trim();
        staff.Role = (StaffRole)cmbRole.SelectedItem!;

        // Only update password if a new one was entered
        if (!string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            staff.PasswordHash = BCrypt.Net.BCrypt.HashPassword(txtPassword.Text);
        }

        _context.SaveChanges();

        DialogResult = DialogResult.OK;
        Close();
    }

    private void OnDeleteClicked(object? sender, EventArgs e)
    {
        var staff = _context.Staff.Find(_staffId);
        if (staff == null) return;

        if (staff.Id == ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Id)
        {
            MessageBox.Show("You cannot delete your own account.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        bool hasTickets = _context.Tickets.Any(t => t.AssignedStaffId == _staffId);
        if (hasTickets)
        {
            MessageBox.Show("Cannot delete staff member. They have tickets assigned to them.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var result = MessageBox.Show(
            $"Are you sure you want to permanently delete \"{staff.FullName}\"?",
            "Confirm Deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result == DialogResult.Yes)
        {
            _context.Staff.Remove(staff);
            _context.SaveChanges();

            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void btnSave_MouseEnter(object? sender, EventArgs e) => btnSave.BackColor = ColAccentHover;
    private void btnSave_MouseLeave(object? sender, EventArgs e) => btnSave.BackColor = ColAccent;
    private void btnDelete_MouseEnter(object? sender, EventArgs e) { if (btnDelete.Enabled) btnDelete.BackColor = ColDangerHover; }
    private void btnDelete_MouseLeave(object? sender, EventArgs e) { if (btnDelete.Enabled) btnDelete.BackColor = ColDanger; }
}

