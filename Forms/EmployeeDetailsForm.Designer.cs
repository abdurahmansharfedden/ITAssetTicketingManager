namespace ITAssetTicketingManager.Forms;

partial class EmployeeDetailsForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TextBox txtFullName;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.ComboBox cmbDepartment;
    private System.Windows.Forms.ComboBox cmbJobTitle;
    private System.Windows.Forms.TextBox txtPhoneNumber;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.Label lblDept;
    private System.Windows.Forms.Label lblJobTitle;
    private System.Windows.Forms.Label lblPhone;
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
        this.txtPhoneNumber = new System.Windows.Forms.TextBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblName = new System.Windows.Forms.Label();
        this.lblEmail = new System.Windows.Forms.Label();
        this.lblDept = new System.Windows.Forms.Label();
        this.lblPhone = new System.Windows.Forms.Label();
        this.pnl = new System.Windows.Forms.Panel();
        
        this.pnl.SuspendLayout();
        this.SuspendLayout();

        // 
        // lblTitle
        // 
        this.lblTitle.Text = "Employee Details";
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
        this.lblEmail.Location = new System.Drawing.Point(32, 150);

        // 
        // txtEmail
        // 
        this.txtEmail.Location = new System.Drawing.Point(32, 174);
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
        this.lblDept.Location = new System.Drawing.Point(32, 220);

        // 
        // cmbDepartment
        // 
        this.cmbDepartment.Location = new System.Drawing.Point(32, 244);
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
        this.lblJobTitle.Location = new System.Drawing.Point(32, 290);

        // 
        // cmbJobTitle
        // 
        this.cmbJobTitle.Location = new System.Drawing.Point(32, 314);
        this.cmbJobTitle.Size = new System.Drawing.Size(320, 31);
        this.cmbJobTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbJobTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.cmbJobTitle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
        this.cmbJobTitle.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.cmbJobTitle.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);

        // 
        // lblPhone
        // 
        this.lblPhone.Text = "Phone Number";
        this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblPhone.AutoSize = true;
        this.lblPhone.Location = new System.Drawing.Point(32, 360);

        // 
        // txtPhoneNumber
        // 
        this.txtPhoneNumber.Location = new System.Drawing.Point(32, 384);
        this.txtPhoneNumber.Size = new System.Drawing.Size(320, 34);
        this.txtPhoneNumber.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtPhoneNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtPhoneNumber.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.txtPhoneNumber.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);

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
        this.btnSave.Size = new System.Drawing.Size(150, 42);
        this.btnSave.Location = new System.Drawing.Point(32, 450);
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
        this.btnDelete.Size = new System.Drawing.Size(100, 42);
        this.btnDelete.Location = new System.Drawing.Point(252, 450);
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
        this.pnl.Controls.Add(this.lblEmail);
        this.pnl.Controls.Add(this.txtEmail);
        this.pnl.Controls.Add(this.lblDept);
        this.pnl.Controls.Add(this.cmbDepartment);
        this.pnl.Controls.Add(this.lblJobTitle);
        this.pnl.Controls.Add(this.cmbJobTitle);
        this.pnl.Controls.Add(this.lblPhone);
        this.pnl.Controls.Add(this.txtPhoneNumber);
        this.pnl.Controls.Add(this.btnSave);
        this.pnl.Controls.Add(this.btnDelete);

        // 
        // EmployeeDetailsForm
        // 
        this.Text = "Employee Details";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = System.Drawing.Color.White;
        this.Size = new System.Drawing.Size(400, 560);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        
        this.Controls.Add(this.pnl);

        this.pnl.ResumeLayout(false);
        this.pnl.PerformLayout();
        this.ResumeLayout(false);
    }
}
