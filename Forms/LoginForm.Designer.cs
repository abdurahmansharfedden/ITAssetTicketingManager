namespace ITAssetTicketingManager.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;

    // Controls
    private System.Windows.Forms.ComboBox cmbStaff;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Button btnLogin;
    private System.Windows.Forms.Button btnExit;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSubtitle;
    private System.Windows.Forms.Panel pnlBody;
    private System.Windows.Forms.FlowLayoutPanel flow;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        cmbStaff = new ComboBox();
        txtPassword = new TextBox();
        btnLogin = new Button();
        btnExit = new Button();
        lblTitle = new Label();
        lblSubtitle = new Label();
        pnlBody = new Panel();
        flow = new FlowLayoutPanel();
        pnlBody.SuspendLayout();
        flow.SuspendLayout();
        SuspendLayout();
        // 
        // cmbStaff
        // 
        cmbStaff.DisplayMember = "FullName";
        cmbStaff.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStaff.Font = new Font("Segoe UI", 12F);
        cmbStaff.Location = new Point(0, 40);
        cmbStaff.Margin = new Padding(0, 0, 0, 15);
        cmbStaff.Name = "cmbStaff";
        cmbStaff.Size = new Size(320, 36);
        cmbStaff.TabIndex = 0;
        cmbStaff.SelectedIndexChanged += cmbStaff_SelectedIndexChanged;
        // 
        // txtPassword
        // 
        txtPassword.Font = new Font("Segoe UI", 12F);
        txtPassword.Location = new Point(0, 91);
        txtPassword.Margin = new Padding(0, 0, 0, 20);
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "Enter your password";
        txtPassword.Size = new Size(320, 34);
        txtPassword.TabIndex = 2;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.FromArgb(0, 86, 179);
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.Location = new Point(0, 165);
        btnLogin.Margin = new Padding(0, 20, 0, 10);
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(320, 45);
        btnLogin.TabIndex = 3;
        btnLogin.Text = "Secure Login";
        btnLogin.UseVisualStyleBackColor = false;
        btnLogin.Click += OnLoginClicked;
        btnLogin.MouseEnter += btnLogin_MouseEnter;
        btnLogin.MouseLeave += btnLogin_MouseLeave;
        // 
        // btnExit
        // 
        btnExit.BackColor = Color.White;
        btnExit.Cursor = Cursors.Hand;
        btnExit.FlatAppearance.BorderSize = 0;
        btnExit.FlatStyle = FlatStyle.Flat;
        btnExit.Font = new Font("Segoe UI", 10F);
        btnExit.ForeColor = Color.FromArgb(120, 130, 148);
        btnExit.Location = new Point(3, 223);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(320, 40);
        btnExit.TabIndex = 4;
        btnExit.Text = "Exit Application";
        btnExit.UseVisualStyleBackColor = false;
        btnExit.Click += btnExit_Click;
        btnExit.MouseEnter += btnExit_MouseEnter;
        btnExit.MouseLeave += btnExit_MouseLeave;
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(22, 32, 56);
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Padding = new Padding(0, 40, 0, 0);
        lblTitle.Size = new Size(400, 120);
        lblTitle.TabIndex = 2;
        lblTitle.Text = "AssetCore ITSM";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblSubtitle
        // 
        lblSubtitle.Dock = DockStyle.Top;
        lblSubtitle.Font = new Font("Segoe UI", 11F);
        lblSubtitle.ForeColor = Color.FromArgb(120, 130, 148);
        lblSubtitle.Location = new Point(0, 120);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(400, 40);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Sign in to continue";
        lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlBody
        // 
        pnlBody.Controls.Add(flow);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Location = new Point(0, 160);
        pnlBody.Name = "pnlBody";
        pnlBody.Padding = new Padding(40);
        pnlBody.Size = new Size(400, 340);
        pnlBody.TabIndex = 0;
        // 
        // flow
        // 
        flow.Controls.Add(cmbStaff);
        flow.Controls.Add(txtPassword);
        flow.Controls.Add(btnLogin);
        flow.Controls.Add(btnExit);
        flow.Dock = DockStyle.Fill;
        flow.FlowDirection = FlowDirection.TopDown;
        flow.Location = new Point(40, 40);
        flow.Name = "flow";
        flow.Padding = new Padding(0, 40, 0, 0);
        flow.Size = new Size(320, 260);
        flow.TabIndex = 0;
        flow.WrapContents = false;
        // 
        // LoginForm
        // 
        BackColor = Color.White;
        ClientSize = new Size(400, 500);
        Controls.Add(pnlBody);
        Controls.Add(lblSubtitle);
        Controls.Add(lblTitle);
        FormBorderStyle = FormBorderStyle.None;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        pnlBody.ResumeLayout(false);
        flow.ResumeLayout(false);
        flow.PerformLayout();
        ResumeLayout(false);
    }
}
