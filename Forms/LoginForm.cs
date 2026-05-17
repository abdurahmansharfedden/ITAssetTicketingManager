using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using ITAssetTicketingManager.Security;

namespace ITAssetTicketingManager.Forms;

public partial class LoginForm : Form
{
    private readonly ApplicationDbContext _context;

    // Palette
    private static readonly Color ColAccent = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColText = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText = Color.FromArgb(120, 130, 148);

    public LoginForm(ApplicationDbContext context)
    {
        _context = context;
        InitializeComponent();
        try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { /* Ignore if it fails */ }
        ApplyCustomRendering();
    }

    private void ApplyCustomRendering()
    {
        // Subtle border effect (1px gray border)
        Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(228, 232, 235), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        };
    }



    private void OnLoginClicked(object? sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        var selectedStaff = _context.Staff.FirstOrDefault(s => s.Username == username);

        if (selectedStaff != null)
        {
            bool isValid = BCrypt.Net.BCrypt.Verify(txtPassword.Text, selectedStaff.PasswordHash);
            if (isValid)
            {
                SessionManager.Login(selectedStaff);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Invalid Credentials", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
        else
        {
            MessageBox.Show("Invalid Credentials", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            txtPassword.Clear();
            txtUsername.Focus();
        }
    }

    private void btnLogin_MouseEnter(object? sender, EventArgs e)
    {
        btnLogin.BackColor = ColAccentHover;
    }

    private void btnLogin_MouseLeave(object? sender, EventArgs e)
    {
        btnLogin.BackColor = ColAccent;
    }

    private void btnExit_MouseEnter(object? sender, EventArgs e)
    {
        btnExit.ForeColor = ColText;
    }

    private void btnExit_MouseLeave(object? sender, EventArgs e)
    {
        btnExit.ForeColor = ColSubText;
    }

    private void btnExit_Click(object? sender, EventArgs e)
    {
        Application.Exit();
    }
}
