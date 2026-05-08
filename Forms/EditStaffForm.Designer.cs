namespace ITAssetTicketingManager.Forms;

partial class EditStaffForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TextBox txtFullName;
    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.ComboBox cmbRole;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.Label lblUsername;
    private System.Windows.Forms.Label lblPassword;
    private System.Windows.Forms.Label lblPasswordHint;
    private System.Windows.Forms.Label lblRole;
    private System.Windows.Forms.Panel pnl;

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
        this.txtFullName = new System.Windows.Forms.TextBox();
        this.txtUsername = new System.Windows.Forms.TextBox();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.cmbRole = new System.Windows.Forms.ComboBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblName = new System.Windows.Forms.Label();
        this.lblUsername = new System.Windows.Forms.Label();
        this.lblPassword = new System.Windows.Forms.Label();
        this.lblPasswordHint = new System.Windows.Forms.Label();
        this.lblRole = new System.Windows.Forms.Label();
        this.pnl = new System.Windows.Forms.Panel();
        
        this.pnl.SuspendLayout();
        this.SuspendLayout();

        // 
        // lblTitle
        // 
        this.lblTitle.Text = "Edit Staff Member";
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.lblTitle.AutoSize = true;
        this.lblTitle.Location = new System.Drawing.Point(32, 24);

        // 
        // lblName
        // 
        this.lblName.Text = "Full Name";
        this.lblName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblName.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(32, 80);

        // 
        // txtFullName
        // 
        this.txtFullName.Location = new System.Drawing.Point(32, 104);
        this.txtFullName.Size = new System.Drawing.Size(320, 34);
        this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtFullName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtFullName.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.txtFullName.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);

        // 
        // lblUsername
        // 
        this.lblUsername.Text = "Username";
        this.lblUsername.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblUsername.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblUsername.AutoSize = true;
        this.lblUsername.Location = new System.Drawing.Point(32, 160);

        // 
        // txtUsername
        // 
        this.txtUsername.Location = new System.Drawing.Point(32, 184);
        this.txtUsername.Size = new System.Drawing.Size(320, 34);
        this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtUsername.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);

        // 
        // lblPassword
        // 
        this.lblPassword.Text = "New Password";
        this.lblPassword.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblPassword.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblPassword.AutoSize = true;
        this.lblPassword.Location = new System.Drawing.Point(32, 240);

        // 
        // txtPassword
        // 
        this.txtPassword.Location = new System.Drawing.Point(32, 264);
        this.txtPassword.Size = new System.Drawing.Size(320, 34);
        this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtPassword.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.txtPassword.UseSystemPasswordChar = true;

        // 
        // lblPasswordHint
        // 
        this.lblPasswordHint.Text = "Leave blank to keep current password";
        this.lblPasswordHint.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point);
        this.lblPasswordHint.ForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
        this.lblPasswordHint.AutoSize = true;
        this.lblPasswordHint.Location = new System.Drawing.Point(32, 300);

        // 
        // lblRole
        // 
        this.lblRole.Text = "System Role";
        this.lblRole.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblRole.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblRole.AutoSize = true;
        this.lblRole.Location = new System.Drawing.Point(32, 330);

        // 
        // cmbRole
        // 
        this.cmbRole.Location = new System.Drawing.Point(32, 354);
        this.cmbRole.Size = new System.Drawing.Size(320, 34);
        this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbRole.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.cmbRole.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        // 
        // btnSave
        // 
        this.btnSave.Text = "Save Changes";
        this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 86, 179);
        this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSave.FlatAppearance.BorderSize = 0;
        this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSave.Size = new System.Drawing.Size(155, 42);
        this.btnSave.Location = new System.Drawing.Point(32, 420);
        this.btnSave.Click += new System.EventHandler(this.OnSaveClicked);
        this.btnSave.MouseEnter += new System.EventHandler(this.btnSave_MouseEnter);
        this.btnSave.MouseLeave += new System.EventHandler(this.btnSave_MouseLeave);

        // 
        // btnDelete
        // 
        this.btnDelete.Text = "Delete";
        this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnDelete.ForeColor = System.Drawing.Color.White;
        this.btnDelete.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
        this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelete.FlatAppearance.BorderSize = 0;
        this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDelete.Size = new System.Drawing.Size(155, 42);
        this.btnDelete.Location = new System.Drawing.Point(197, 420);
        this.btnDelete.Click += new System.EventHandler(this.OnDeleteClicked);
        this.btnDelete.MouseEnter += new System.EventHandler(this.btnDelete_MouseEnter);
        this.btnDelete.MouseLeave += new System.EventHandler(this.btnDelete_MouseLeave);

        // 
        // pnl
        // 
        this.pnl.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnl.Padding = new System.Windows.Forms.Padding(32);
        this.pnl.Controls.Add(this.lblTitle);
        this.pnl.Controls.Add(this.lblName);
        this.pnl.Controls.Add(this.txtFullName);
        this.pnl.Controls.Add(this.lblUsername);
        this.pnl.Controls.Add(this.txtUsername);
        this.pnl.Controls.Add(this.lblPassword);
        this.pnl.Controls.Add(this.txtPassword);
        this.pnl.Controls.Add(this.lblPasswordHint);
        this.pnl.Controls.Add(this.lblRole);
        this.pnl.Controls.Add(this.cmbRole);
        this.pnl.Controls.Add(this.btnSave);
        this.pnl.Controls.Add(this.btnDelete);

        // 
        // EditStaffForm
        // 
        this.Text = "Edit IT Staff";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = System.Drawing.Color.White;
        this.Size = new System.Drawing.Size(400, 530);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        
        this.Controls.Add(this.pnl);

        this.pnl.ResumeLayout(false);
        this.pnl.PerformLayout();
        this.ResumeLayout(false);
    }
}
