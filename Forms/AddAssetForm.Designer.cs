namespace ITAssetTicketingManager.Forms;

partial class AddAssetForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TextBox cmbDeviceName;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.ComboBox cmbStatus;
    private System.Windows.Forms.ComboBox cmbAssignedEmp;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Label lblQuantity;
    private System.Windows.Forms.NumericUpDown numQuantity;
    private System.Windows.Forms.Label lblEmp;
    private System.Windows.Forms.Panel pnl;
    private System.Windows.Forms.Panel pnlDynamicFields;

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
        this.cmbDeviceName = new System.Windows.Forms.TextBox();
        this.cmbCategory = new System.Windows.Forms.ComboBox();
        this.cmbStatus = new System.Windows.Forms.ComboBox();
        this.cmbAssignedEmp = new System.Windows.Forms.ComboBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblName = new System.Windows.Forms.Label();
        this.lblCategory = new System.Windows.Forms.Label();
        this.lblStatus = new System.Windows.Forms.Label();
        this.lblQuantity = new System.Windows.Forms.Label();
        this.numQuantity = new System.Windows.Forms.NumericUpDown();
        this.lblEmp = new System.Windows.Forms.Label();
        this.pnl = new System.Windows.Forms.Panel();
        this.pnlDynamicFields = new System.Windows.Forms.Panel();
        
        this.pnl.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
        this.SuspendLayout();

        // 
        // lblTitle
        // 
        this.lblTitle.Text = "Add New Hardware";
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.lblTitle.AutoSize = true;
        this.lblTitle.Location = new System.Drawing.Point(32, 24);

        // 
        // lblName
        // 
        this.lblName.Text = "Device Make/Model";
        this.lblName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblName.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblName.AutoSize = true;
        this.lblName.Location = new System.Drawing.Point(32, 80);

        // 
        // cmbDeviceName
        // 
        this.cmbDeviceName.Location = new System.Drawing.Point(32, 100);
        this.cmbDeviceName.Size = new System.Drawing.Size(520, 30);
        this.cmbDeviceName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

        // 
        // lblCategory
        // 
        this.lblCategory.Text = "Category";
        this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblCategory.AutoSize = true;
        this.lblCategory.Location = new System.Drawing.Point(32, 150);

        // 
        // cmbCategory
        // 
        this.cmbCategory.Location = new System.Drawing.Point(32, 170);
        this.cmbCategory.Size = new System.Drawing.Size(250, 30);
        this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        // 
        // lblStatus
        // 
        this.lblStatus.Text = "Status";
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblStatus.AutoSize = true;
        this.lblStatus.Location = new System.Drawing.Point(300, 150);

        // 
        // cmbStatus
        // 
        this.cmbStatus.Location = new System.Drawing.Point(300, 170);
        this.cmbStatus.Size = new System.Drawing.Size(250, 30);
        this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        // 
        // lblQuantity
        // 
        this.lblQuantity.Text = "Quantity";
        this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblQuantity.AutoSize = true;
        this.lblQuantity.Location = new System.Drawing.Point(32, 220);

        // 
        // numQuantity
        // 
        this.numQuantity.Location = new System.Drawing.Point(32, 240);
        this.numQuantity.Size = new System.Drawing.Size(250, 30);
        this.numQuantity.Minimum = 1;
        this.numQuantity.Maximum = 999;
        this.numQuantity.Value = 1;

        // 
        // lblEmp
        // 
        this.lblEmp.Text = "Assigned Employee";
        this.lblEmp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblEmp.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblEmp.AutoSize = true;
        this.lblEmp.Location = new System.Drawing.Point(32, 290);

        // 
        // cmbAssignedEmp
        // 
        this.cmbAssignedEmp.Location = new System.Drawing.Point(32, 310);
        this.cmbAssignedEmp.Size = new System.Drawing.Size(520, 30);
        this.cmbAssignedEmp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        // 
        // btnSave
        // 
        this.btnSave.Text = "Save Asset";
        this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 86, 179);
        this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSave.FlatAppearance.BorderSize = 0;
        this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSave.Size = new System.Drawing.Size(150, 40);
        this.btnSave.Location = new System.Drawing.Point(32, 380);
        this.btnSave.Click += new System.EventHandler(this.OnSaveClicked);
        this.btnSave.MouseEnter += new System.EventHandler(this.btnSave_MouseEnter);
        this.btnSave.MouseLeave += new System.EventHandler(this.btnSave_MouseLeave);

        // 
        // pnlDynamicFields
        // 
        this.pnlDynamicFields.Location = new System.Drawing.Point(32, 210);
        this.pnlDynamicFields.Size = new System.Drawing.Size(520, 10);

        // 
        // pnl
        // 
        this.pnl.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnl.Padding = new System.Windows.Forms.Padding(32);
        this.pnl.Controls.Add(this.lblTitle);
        this.pnl.Controls.Add(this.lblName);
        this.pnl.Controls.Add(this.cmbDeviceName);
        this.pnl.Controls.Add(this.lblCategory);
        this.pnl.Controls.Add(this.cmbCategory);
        this.pnl.Controls.Add(this.lblStatus);
        this.pnl.Controls.Add(this.cmbStatus);
        this.pnl.Controls.Add(this.pnlDynamicFields);
        this.pnl.Controls.Add(this.lblQuantity);
        this.pnl.Controls.Add(this.numQuantity);
        this.pnl.Controls.Add(this.lblEmp);
        this.pnl.Controls.Add(this.cmbAssignedEmp);
        this.pnl.Controls.Add(this.btnSave);

        // 
        // AddAssetForm
        // 
        this.Text = "Add Asset";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(600, 500);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        
        this.Controls.Add(this.pnl);

        this.pnl.ResumeLayout(false);
        this.pnl.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
        this.ResumeLayout(false);
    }
}
