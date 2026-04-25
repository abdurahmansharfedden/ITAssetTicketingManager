using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Forms;

public sealed class StaffEntryForm : Form
{
    private readonly ApplicationDbContext _context;

    // Palette
    private static readonly Color ColAccent = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColText = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText = Color.FromArgb(120, 130, 148);

    private readonly TextBox _txtFullName = new();
    private readonly TextBox _txtUsername = new();
    private readonly ComboBox _cmbRole = new();
    private readonly TextBox _txtPassword = new();
    private readonly Button _btnSave = new();
    private readonly Button _btnCancel = new();

    public StaffEntryForm(ApplicationDbContext context)
    {
        _context = context;
        BuildUI();
        LoadRoles();
    }

    private void BuildUI()
    {
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Size = new Size(400, 450);
        BackColor = Color.White;
        Text = "Add IT Staff";
        MaximizeBox = false;
        MinimizeBox = false;

        var lblTitle = new Label
        {
            Text = "Create New Staff Account",
            Font = new Font("Segoe UI", 16f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColText,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 60,
            Padding = new Padding(0, 20, 0, 0)
        };

        var pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(40, 20, 40, 20)
        };

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false
        };

        _txtFullName.PlaceholderText = "Full Name";
        _txtFullName.Font = new Font("Segoe UI", 11f);
        _txtFullName.Width = 300;
        _txtFullName.Margin = new Padding(0, 0, 0, 15);

        _txtUsername.PlaceholderText = "Username";
        _txtUsername.Font = new Font("Segoe UI", 11f);
        _txtUsername.Width = 300;
        _txtUsername.Margin = new Padding(0, 0, 0, 15);

        _cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbRole.Font = new Font("Segoe UI", 11f);
        _cmbRole.Width = 300;
        _cmbRole.Margin = new Padding(0, 0, 0, 15);

        _txtPassword.PlaceholderText = "Initial Password";
        _txtPassword.Font = new Font("Segoe UI", 11f);
        _txtPassword.Width = 300;
        _txtPassword.Margin = new Padding(0, 0, 0, 20);

        _btnSave.Text = "Create User";
        _btnSave.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        _btnSave.BackColor = ColAccent;
        _btnSave.ForeColor = Color.White;
        _btnSave.FlatStyle = FlatStyle.Flat;
        _btnSave.FlatAppearance.BorderSize = 0;
        _btnSave.Cursor = Cursors.Hand;
        _btnSave.Size = new Size(300, 40);
        _btnSave.Margin = new Padding(0, 0, 0, 10);
        _btnSave.MouseEnter += (_, _) => _btnSave.BackColor = ColAccentHover;
        _btnSave.MouseLeave += (_, _) => _btnSave.BackColor = ColAccent;
        _btnSave.Click += OnSaveClicked;

        _btnCancel.Text = "Cancel";
        _btnCancel.Font = new Font("Segoe UI", 10f);
        _btnCancel.BackColor = Color.White;
        _btnCancel.ForeColor = ColSubText;
        _btnCancel.FlatStyle = FlatStyle.Flat;
        _btnCancel.FlatAppearance.BorderSize = 0;
        _btnCancel.Cursor = Cursors.Hand;
        _btnCancel.Size = new Size(300, 35);
        _btnCancel.MouseEnter += (_, _) => _btnCancel.ForeColor = ColText;
        _btnCancel.MouseLeave += (_, _) => _btnCancel.ForeColor = ColSubText;
        _btnCancel.Click += (_, _) => Close();

        flow.Controls.AddRange(new Control[]
        {
            _txtFullName,
            _txtUsername,
            _cmbRole,
            _txtPassword,
            _btnSave,
            _btnCancel
        });

        pnlBody.Controls.Add(flow);
        Controls.Add(pnlBody);
        Controls.Add(lblTitle);
    }

    private void LoadRoles()
    {
        _cmbRole.DataSource = Enum.GetValues(typeof(StaffRole));
    }

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtFullName.Text) ||
            string.IsNullOrWhiteSpace(_txtUsername.Text) ||
            string.IsNullOrWhiteSpace(_txtPassword.Text) ||
            _cmbRole.SelectedItem == null)
        {
            MessageBox.Show("All fields are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string hashedPw = BCrypt.Net.BCrypt.HashPassword(_txtPassword.Text);

        var newStaff = new Staff
        {
            FullName = _txtFullName.Text.Trim(),
            Username = _txtUsername.Text.Trim(),
            Role = (StaffRole)_cmbRole.SelectedItem,
            PasswordHash = hashedPw
        };

        _context.Staff.Add(newStaff);
        _context.SaveChanges();

        DialogResult = DialogResult.OK;
        Close();
    }
}
