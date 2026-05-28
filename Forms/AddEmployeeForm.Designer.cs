namespace ITAssetTicketingManager.Forms;

partial class AddEmployeeForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TextBox txtFullName;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.ComboBox cmbDepartment;
    private System.Windows.Forms.ComboBox cmbJobTitle;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.Label lblDept;
    private System.Windows.Forms.Label lblJobTitle;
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
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.cmbDepartment = new System.Windows.Forms.ComboBox();
        this.cmbJobTitle = new System.Windows.Forms.ComboBox();
        this.lblJobTitle = new System.Windows.Forms.Label();
        this.btnSave = new System.Windows.Forms.Button();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblName = new System.Windows.Forms.Label();
        this.lblEmail = new System.Windows.Forms.Label();
        this.lblDept = new System.Windows.Forms.Label();
        this.pnl = new System.Windows.Forms.Panel();
        
        this.pnl.SuspendLayout();
        this.SuspendLayout();

        // 
        // lblTitle
        // 
        this.lblTitle.Text = "Register New Employee";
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
        // lblEmail
        // 
        this.lblEmail.Text = "Corporate Email";
        this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblEmail.AutoSize = true;
        this.lblEmail.Location = new System.Drawing.Point(32, 160);

        // 
        // txtEmail
        // 
        this.txtEmail.Location = new System.Drawing.Point(32, 184);
        this.txtEmail.Size = new System.Drawing.Size(320, 34);
        this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtEmail.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);

        // 
        // lblDept
        // 
        this.lblDept.Text = "Department";
        this.lblDept.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblDept.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblDept.AutoSize = true;
        this.lblDept.Location = new System.Drawing.Point(32, 240);

        // 
        // cmbDepartment
        // 
        this.cmbDepartment.Location = new System.Drawing.Point(32, 264);
        this.cmbDepartment.Size = new System.Drawing.Size(320, 31);
        this.cmbDepartment.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbDepartment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
        this.cmbDepartment.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.cmbDepartment.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);

        // 
        // lblJobTitle
        // 
        this.lblJobTitle.Text = "Job Title";
        this.lblJobTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblJobTitle.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblJobTitle.AutoSize = true;
        this.lblJobTitle.Location = new System.Drawing.Point(32, 320);

        // 
        // cmbJobTitle
        // 
        this.cmbJobTitle.Location = new System.Drawing.Point(32, 344);
        this.cmbJobTitle.Size = new System.Drawing.Size(320, 31);
        this.cmbJobTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbJobTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbJobTitle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
        this.cmbJobTitle.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.cmbJobTitle.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);

        // 
        // btnSave
        // 
        this.btnSave.Text = "Save Employee";
        this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 86, 179);
        this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSave.FlatAppearance.BorderSize = 0;
        this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSave.Size = new System.Drawing.Size(150, 42);
        this.btnSave.Location = new System.Drawing.Point(32, 410);
        this.btnSave.Click += new System.EventHandler(this.OnSaveClicked);
        this.btnSave.MouseEnter += new System.EventHandler(this.btnSave_MouseEnter);
        this.btnSave.MouseLeave += new System.EventHandler(this.btnSave_MouseLeave);

        // 
        // pnl
        // 
        this.pnl.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnl.Padding = new System.Windows.Forms.Padding(32);
        this.pnl.Controls.Add(this.lblTitle);
        this.pnl.Controls.Add(this.lblName);
        this.pnl.Controls.Add(this.txtFullName);
        this.pnl.Controls.Add(this.lblEmail);
        this.pnl.Controls.Add(this.txtEmail);
        this.pnl.Controls.Add(this.lblDept);
        this.pnl.Controls.Add(this.cmbDepartment);
        this.pnl.Controls.Add(this.lblJobTitle);
        this.pnl.Controls.Add(this.cmbJobTitle);
        this.pnl.Controls.Add(this.btnSave);

        // 
        // AddEmployeeForm
        // 
        this.Text = "Add Employee";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = System.Drawing.Color.White;
        this.Size = new System.Drawing.Size(400, 580);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        
        this.Controls.Add(this.pnl);

        this.pnl.ResumeLayout(false);
        this.pnl.PerformLayout();
        this.ResumeLayout(false);
    }
}
