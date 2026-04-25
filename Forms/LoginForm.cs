using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using ITAssetTicketingManager.Security;

namespace ITAssetTicketingManager.Forms;

public sealed class LoginForm : Form
{
    private readonly ApplicationDbContext _context;

    // Palette
    private static readonly Color ColAccent = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColText = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText = Color.FromArgb(120, 130, 148);

    // Controls
    private readonly ComboBox _cmbStaff = new();
    private readonly TextBox _txtPassword = new();
    private readonly Button _btnLogin = new();
    private readonly Button _btnExit = new();

    public LoginForm(ApplicationDbContext context)
    {
        _context = context;
        BuildUI();
        LoadStaff();
    }

    private void BuildUI()
    {
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.None;
        Size = new Size(400, 500);
        BackColor = Color.White;

        // Subtle border effect (1px gray border)
        Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(228, 232, 235), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        };

        var lblTitle = new Label
        {
            Text = "AssetCore ITSM",
            Font = new Font("Segoe UI", 24f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColText,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 120,
            Padding = new Padding(0, 40, 0, 0)
        };

        var lblSubtitle = new Label
        {
            Text = "Sign in to continue",
            Font = new Font("Segoe UI", 11f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = ColSubText,
            AutoSize = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 40
        };

        var pnlBody = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(40)
        };

        _cmbStaff.Name = "cmbStaff";
        _cmbStaff.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbStaff.Font = new Font("Segoe UI", 12f, FontStyle.Regular, GraphicsUnit.Point);
        _cmbStaff.Width = 320;
        _cmbStaff.DisplayMember = "FullName";
        _cmbStaff.Margin = new Padding(0, 0, 0, 15);
        _cmbStaff.SelectedIndexChanged += (_, _) => _txtPassword.Focus();

        var lblPassword = new Label
        {
            Text = "Password",
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = ColSubText,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 5)
        };

        _txtPassword.Name = "txtPassword";
        _txtPassword.UseSystemPasswordChar = true;
        _txtPassword.PlaceholderText = "Enter your password";
        _txtPassword.Font = new Font("Segoe UI", 12f, FontStyle.Regular, GraphicsUnit.Point);
        _txtPassword.Width = 320;
        _txtPassword.Margin = new Padding(0, 0, 0, 20);

        _btnLogin.Name = "btnLogin";
        _btnLogin.Text = "Secure Login";
        _btnLogin.Font = new Font("Segoe UI", 11f, FontStyle.Bold, GraphicsUnit.Point);
        _btnLogin.BackColor = ColAccent;
        _btnLogin.ForeColor = Color.White;
        _btnLogin.FlatStyle = FlatStyle.Flat;
        _btnLogin.FlatAppearance.BorderSize = 0;
        _btnLogin.Cursor = Cursors.Hand;
        _btnLogin.Size = new Size(320, 45);
        _btnLogin.Margin = new Padding(0, 20, 0, 10);
        
        _btnLogin.MouseEnter += (_, _) => _btnLogin.BackColor = ColAccentHover;
        _btnLogin.MouseLeave += (_, _) => _btnLogin.BackColor = ColAccent;
        _btnLogin.Click += OnLoginClicked;

        _btnExit.Name = "btnExit";
        _btnExit.Text = "Exit Application";
        _btnExit.Font = new Font("Segoe UI", 10f, FontStyle.Regular, GraphicsUnit.Point);
        _btnExit.BackColor = Color.White;
        _btnExit.ForeColor = ColSubText;
        _btnExit.FlatStyle = FlatStyle.Flat;
        _btnExit.FlatAppearance.BorderSize = 0;
        _btnExit.Cursor = Cursors.Hand;
        _btnExit.Size = new Size(320, 40);
        
        _btnExit.MouseEnter += (_, _) => _btnExit.ForeColor = ColText;
        _btnExit.MouseLeave += (_, _) => _btnExit.ForeColor = ColSubText;
        _btnExit.Click += (_, _) => Application.Exit();

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(0, 40, 0, 0)
        };

        flow.Controls.Add(_cmbStaff);
        flow.Controls.Add(lblPassword);
        flow.Controls.Add(_txtPassword);
        flow.Controls.Add(_btnLogin);
        flow.Controls.Add(_btnExit);

        pnlBody.Controls.Add(flow);

        Controls.Add(pnlBody);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
    }

    private void LoadStaff()
    {
        var staffList = _context.Staff.OrderBy(s => s.FullName).ToList();
        _cmbStaff.DataSource = staffList;
    }

    private void OnLoginClicked(object? sender, EventArgs e)
    {
        if (_cmbStaff.SelectedItem is Staff selectedStaff)
        {
            bool isValid = BCrypt.Net.BCrypt.Verify(_txtPassword.Text, selectedStaff.PasswordHash);
            if (isValid)
            {
                SessionManager.Login(selectedStaff);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Invalid Credentials", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _txtPassword.Clear();
                _txtPassword.Focus();
            }
        }
    }
}
