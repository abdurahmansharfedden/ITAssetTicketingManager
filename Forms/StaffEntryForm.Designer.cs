namespace ITAssetTicketingManager.Forms;

partial class StaffEntryForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TextBox txtFullName;
    private System.Windows.Forms.TextBox txtUsername;
    private System.Windows.Forms.ComboBox cmbRole;
    private System.Windows.Forms.TextBox txtPassword;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Label lblTitle;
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
        this.txtFullName = new System.Windows.Forms.TextBox();
        this.txtUsername = new System.Windows.Forms.TextBox();
        this.cmbRole = new System.Windows.Forms.ComboBox();
        this.txtPassword = new System.Windows.Forms.TextBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.lblTitle = new System.Windows.Forms.Label();
        this.pnlBody = new System.Windows.Forms.Panel();
        this.flow = new System.Windows.Forms.FlowLayoutPanel();

        this.pnlBody.SuspendLayout();
        this.flow.SuspendLayout();
        this.SuspendLayout();

        // 
        // lblTitle
        // 
        this.lblTitle.Text = "Create New Staff Account";
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.lblTitle.AutoSize = false;
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblTitle.Height = 60;
        this.lblTitle.Padding = new System.Windows.Forms.Padding(0, 20, 0, 0);

        // 
        // pnlBody
        // 
        this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlBody.Padding = new System.Windows.Forms.Padding(40, 20, 40, 20);
        this.pnlBody.Controls.Add(this.flow);

        // 
        // flow
        // 
        this.flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.flow.WrapContents = false;
        this.flow.Controls.Add(this.txtFullName);
        this.flow.Controls.Add(this.txtUsername);
        this.flow.Controls.Add(this.cmbRole);
        this.flow.Controls.Add(this.txtPassword);
        this.flow.Controls.Add(this.btnSave);
        this.flow.Controls.Add(this.btnCancel);

        // 
        // txtFullName
        // 
        this.txtFullName.PlaceholderText = "Full Name";
        this.txtFullName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtFullName.Width = 300;
        this.txtFullName.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);

        // 
        // txtUsername
        // 
        this.txtUsername.PlaceholderText = "Username";
        this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtUsername.Width = 300;
        this.txtUsername.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);

        // 
        // cmbRole
        // 
        this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbRole.Width = 300;
        this.cmbRole.Margin = new System.Windows.Forms.Padding(0, 0, 0, 15);

        // 
        // txtPassword
        // 
        this.txtPassword.PlaceholderText = "Initial Password";
        this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtPassword.Width = 300;
        this.txtPassword.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);

        // 
        // btnSave
        // 
        this.btnSave.Text = "Create User";
        this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 86, 179);
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSave.FlatAppearance.BorderSize = 0;
        this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSave.Size = new System.Drawing.Size(300, 40);
        this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
        this.btnSave.MouseEnter += new System.EventHandler(this.btnSave_MouseEnter);
        this.btnSave.MouseLeave += new System.EventHandler(this.btnSave_MouseLeave);
        this.btnSave.Click += new System.EventHandler(this.OnSaveClicked);

        // 
        // btnCancel
        // 
        this.btnCancel.Text = "Cancel";
        this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnCancel.BackColor = System.Drawing.Color.White;
        this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCancel.FlatAppearance.BorderSize = 0;
        this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnCancel.Size = new System.Drawing.Size(300, 35);
        this.btnCancel.MouseEnter += new System.EventHandler(this.btnCancel_MouseEnter);
        this.btnCancel.MouseLeave += new System.EventHandler(this.btnCancel_MouseLeave);
        this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

        // 
        // StaffEntryForm
        // 
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.Size = new System.Drawing.Size(400, 450);
        this.BackColor = System.Drawing.Color.White;
        this.Text = "Add IT Staff";
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        
        this.Controls.Add(this.pnlBody);
        this.Controls.Add(this.lblTitle);

        this.pnlBody.ResumeLayout(false);
        this.flow.ResumeLayout(false);
        this.flow.PerformLayout();
        this.ResumeLayout(false);
    }
}
