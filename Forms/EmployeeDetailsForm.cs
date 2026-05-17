using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

public partial class EmployeeDetailsForm : Form
{
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColDanger      = Color.FromArgb(220, 53, 69);
    private static readonly Color ColDangerHover = Color.FromArgb(200, 35, 51);

    private readonly ApplicationDbContext _context;
    private readonly int _employeeId;
    private Employee? _employee;

    public EmployeeDetailsForm(ApplicationDbContext context, int employeeId)
    {
        _context = context;
        _employeeId = employeeId;
        
        InitializeComponent();
        DialogScaler.Scale(this, 1.25f);
        LoadData();
    }

    private void LoadData()
    {
        _employee = _context.Employees
            .FirstOrDefault(e => e.Id == _employeeId);

        if (_employee != null)
        {
            txtFullName.Text = _employee.FullName;
            txtEmail.Text = _employee.Email;
            txtDepartment.Text = _employee.Department;
            txtPhoneNumber.Text = _employee.PhoneNumber;
        }
    }

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        if (_employee == null) return;

        if (string.IsNullOrWhiteSpace(txtFullName.Text) || 
            string.IsNullOrWhiteSpace(txtEmail.Text) || 
            string.IsNullOrWhiteSpace(txtDepartment.Text))
        {
            MessageBox.Show("Name, Email, and Department are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _employee.FullName = txtFullName.Text.Trim();
        _employee.Email = txtEmail.Text.Trim();
        _employee.Department = txtDepartment.Text.Trim();
        _employee.PhoneNumber = string.IsNullOrWhiteSpace(txtPhoneNumber.Text) ? null : txtPhoneNumber.Text.Trim();

        if (_context.ChangeTracker.HasChanges())
        {
            _context.SaveChanges();
            DialogResult = DialogResult.OK;
        }
        
        Close();
    }

    private void OnDeleteClicked(object? sender, EventArgs e)
    {
        if (_employee == null) return;

        var result = MessageBox.Show(
            $"Are you sure you want to delete {_employee.FullName}?\nThis action cannot be undone.",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (result == DialogResult.Yes)
        {
            // Verify if employee is assigned to assets
            bool hasAssets = _context.Assets.Any(a => a.AssignedEmployeeId == _employeeId);
            if (hasAssets)
            {
                MessageBox.Show("Cannot delete employee because they currently have assets assigned to them. Unassign the assets first.", "Delete Blocked", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _context.Employees.Remove(_employee);
            _context.SaveChanges();
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void btnSave_MouseEnter(object? sender, EventArgs e) => btnSave.BackColor = ColAccentHover;
    private void btnSave_MouseLeave(object? sender, EventArgs e) => btnSave.BackColor = ColAccent;

    private void btnDelete_MouseEnter(object? sender, EventArgs e) => btnDelete.BackColor = ColDangerHover;
    private void btnDelete_MouseLeave(object? sender, EventArgs e) => btnDelete.BackColor = ColDanger;
}

