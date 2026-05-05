namespace ITAssetTicketingManager.Forms;

partial class AssetDetailsForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TextBox cmbDeviceName;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.ComboBox cmbStatus;
    private System.Windows.Forms.ComboBox cmbAssignedEmp;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.DataGridView gridHistory;
    private System.Windows.Forms.Panel pnlTop;
    private System.Windows.Forms.Panel pnlBottom;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Label lblEmp;
    private System.Windows.Forms.Label lblHistory;
    private System.Windows.Forms.Panel spacer;
    private System.Windows.Forms.Panel gridWrapper;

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
        cmbDeviceName = new TextBox();
        cmbCategory = new ComboBox();
        cmbStatus = new ComboBox();
        cmbAssignedEmp = new ComboBox();
        btnSave = new Button();
        gridHistory = new DataGridView();
        pnlTop = new Panel();
        lblEmp = new Label();
        lblStatus = new Label();
        lblCategory = new Label();
        lblName = new Label();
        lblTitle = new Label();
        pnlBottom = new Panel();
        gridWrapper = new Panel();
        spacer = new Panel();
        lblHistory = new Label();
        ((System.ComponentModel.ISupportInitialize)gridHistory).BeginInit();
        pnlTop.SuspendLayout();
        pnlBottom.SuspendLayout();
        gridWrapper.SuspendLayout();
        SuspendLayout();
        // 
        // cmbDeviceName
        // 
        cmbDeviceName.BorderStyle = BorderStyle.FixedSingle;
        cmbDeviceName.Location = new Point(32, 100);
        cmbDeviceName.Name = "cmbDeviceName";
        cmbDeviceName.Size = new Size(250, 29);
        cmbDeviceName.TabIndex = 7;
        // 
        // cmbCategory
        // 
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Location = new Point(300, 100);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(250, 29);
        cmbCategory.TabIndex = 5;
        // 
        // cmbStatus
        // 
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.Location = new Point(32, 170);
        cmbStatus.Name = "cmbStatus";
        cmbStatus.Size = new Size(250, 29);
        cmbStatus.TabIndex = 3;
        // 
        // cmbAssignedEmp
        // 
        cmbAssignedEmp.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAssignedEmp.Location = new Point(300, 170);
        cmbAssignedEmp.Name = "cmbAssignedEmp";
        cmbAssignedEmp.Size = new Size(250, 29);
        cmbAssignedEmp.TabIndex = 1;
        // 
        // btnSave
        // 
        btnSave.BackColor = Color.FromArgb(0, 86, 179);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(32, 230);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(150, 40);
        btnSave.TabIndex = 0;
        btnSave.Text = "Save Changes";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += OnSaveClicked;
        btnSave.MouseEnter += btnSave_MouseEnter;
        btnSave.MouseLeave += btnSave_MouseLeave;
        // 
        // gridHistory
        // 
        gridHistory.ColumnHeadersHeight = 29;
        gridHistory.Dock = DockStyle.Fill;
        gridHistory.Location = new Point(0, 0);
        gridHistory.Name = "gridHistory";
        gridHistory.RowHeadersWidth = 51;
        gridHistory.Size = new Size(668, 277);
        gridHistory.TabIndex = 0;
        // 
        // pnlTop
        // 
        pnlTop.Controls.Add(btnSave);
        pnlTop.Controls.Add(cmbAssignedEmp);
        pnlTop.Controls.Add(lblEmp);
        pnlTop.Controls.Add(cmbStatus);
        pnlTop.Controls.Add(lblStatus);
        pnlTop.Controls.Add(cmbCategory);
        pnlTop.Controls.Add(lblCategory);
        pnlTop.Controls.Add(cmbDeviceName);
        pnlTop.Controls.Add(lblName);
        pnlTop.Controls.Add(lblTitle);
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Location = new Point(0, 0);
        pnlTop.Name = "pnlTop";
        pnlTop.Padding = new Padding(32);
        pnlTop.Size = new Size(732, 300);
        pnlTop.TabIndex = 1;
        // 
        // lblEmp
        // 
        lblEmp.AutoSize = true;
        lblEmp.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblEmp.ForeColor = Color.FromArgb(120, 130, 148);
        lblEmp.Location = new Point(300, 150);
        lblEmp.Name = "lblEmp";
        lblEmp.Size = new Size(145, 20);
        lblEmp.TabIndex = 2;
        lblEmp.Text = "Assigned Employee";
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblStatus.ForeColor = Color.FromArgb(120, 130, 148);
        lblStatus.Location = new Point(32, 150);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(53, 20);
        lblStatus.TabIndex = 4;
        lblStatus.Text = "Status";
        // 
        // lblCategory
        // 
        lblCategory.AutoSize = true;
        lblCategory.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblCategory.ForeColor = Color.FromArgb(120, 130, 148);
        lblCategory.Location = new Point(300, 80);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(73, 20);
        lblCategory.TabIndex = 6;
        lblCategory.Text = "Category";
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblName.ForeColor = Color.FromArgb(120, 130, 148);
        lblName.Location = new Point(32, 80);
        lblName.Name = "lblName";
        lblName.Size = new Size(148, 20);
        lblName.TabIndex = 8;
        lblName.Text = "Device Make/Model";
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(22, 32, 56);
        lblTitle.Location = new Point(32, 24);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(248, 37);
        lblTitle.TabIndex = 9;
        lblTitle.Text = "Asset Information";
        // 
        // pnlBottom
        // 
        pnlBottom.Controls.Add(gridWrapper);
        pnlBottom.Controls.Add(spacer);
        pnlBottom.Controls.Add(lblHistory);
        pnlBottom.Dock = DockStyle.Fill;
        pnlBottom.Location = new Point(0, 300);
        pnlBottom.Name = "pnlBottom";
        pnlBottom.Padding = new Padding(32, 0, 32, 32);
        pnlBottom.Size = new Size(732, 353);
        pnlBottom.TabIndex = 0;
        // 
        // gridWrapper
        // 
        gridWrapper.Controls.Add(gridHistory);
        gridWrapper.Dock = DockStyle.Fill;
        gridWrapper.Location = new Point(32, 44);
        gridWrapper.Name = "gridWrapper";
        gridWrapper.Size = new Size(668, 277);
        gridWrapper.TabIndex = 0;
        // 
        // spacer
        // 
        spacer.Dock = DockStyle.Top;
        spacer.Location = new Point(32, 28);
        spacer.Name = "spacer";
        spacer.Size = new Size(668, 16);
        spacer.TabIndex = 1;
        // 
        // lblHistory
        // 
        lblHistory.AutoSize = true;
        lblHistory.Dock = DockStyle.Top;
        lblHistory.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblHistory.ForeColor = Color.FromArgb(22, 32, 56);
        lblHistory.Location = new Point(32, 0);
        lblHistory.Name = "lblHistory";
        lblHistory.Size = new Size(171, 28);
        lblHistory.TabIndex = 2;
        lblHistory.Text = "Lifecycle History";
        // 
        // AssetDetailsForm
        // 
        BackColor = Color.White;
        ClientSize = new Size(732, 653);
        Controls.Add(pnlBottom);
        Controls.Add(pnlTop);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Name = "AssetDetailsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Asset Details";
        ((System.ComponentModel.ISupportInitialize)gridHistory).EndInit();
        pnlTop.ResumeLayout(false);
        pnlTop.PerformLayout();
        pnlBottom.ResumeLayout(false);
        pnlBottom.PerformLayout();
        gridWrapper.ResumeLayout(false);
        ResumeLayout(false);
    }
}
