namespace ITAssetTicketingManager.Forms;

partial class TicketResolutionForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.ComboBox cmbStatus;
    private System.Windows.Forms.ComboBox cmbPriority;
    private System.Windows.Forms.RichTextBox rtbResolution;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Label lblHeader;
    private System.Windows.Forms.Label lblInfo;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Label lblPriority;
    private System.Windows.Forms.Label lblNotes;
    private System.Windows.Forms.Panel rtbWrapper;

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
        this.cmbStatus = new System.Windows.Forms.ComboBox();
        this.cmbPriority = new System.Windows.Forms.ComboBox();
        this.rtbResolution = new System.Windows.Forms.RichTextBox();
        this.btnSave = new System.Windows.Forms.Button();
        this.lblHeader = new System.Windows.Forms.Label();
        this.lblInfo = new System.Windows.Forms.Label();
        this.lblStatus = new System.Windows.Forms.Label();
        this.lblPriority = new System.Windows.Forms.Label();
        this.lblNotes = new System.Windows.Forms.Label();
        this.rtbWrapper = new System.Windows.Forms.Panel();
        
        this.rtbWrapper.SuspendLayout();
        this.SuspendLayout();

        // 
        // lblHeader
        // 
        this.lblHeader.Text = "Ticket Resolution";
        this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.lblHeader.Location = new System.Drawing.Point(30, 20);
        this.lblHeader.AutoSize = true;
        this.lblHeader.MaximumSize = new System.Drawing.Size(440, 0);

        // 
        // lblInfo
        // 
        this.lblInfo.Location = new System.Drawing.Point(30, 60);
        this.lblInfo.Size = new System.Drawing.Size(420, 80);
        this.lblInfo.ForeColor = System.Drawing.Color.Gray;

        // 
        // lblStatus
        // 
        this.lblStatus.Text = "Update Status";
        this.lblStatus.Location = new System.Drawing.Point(30, 150);
        this.lblStatus.AutoSize = true;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

        // 
        // cmbStatus
        // 
        this.cmbStatus.Location = new System.Drawing.Point(30, 170);
        this.cmbStatus.Size = new System.Drawing.Size(200, 30);
        this.cmbStatus.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        // 
        // lblPriority
        // 
        this.lblPriority.Text = "Update Priority";
        this.lblPriority.Location = new System.Drawing.Point(250, 150);
        this.lblPriority.AutoSize = true;
        this.lblPriority.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

        // 
        // cmbPriority
        // 
        this.cmbPriority.Location = new System.Drawing.Point(250, 170);
        this.cmbPriority.Size = new System.Drawing.Size(200, 30);
        this.cmbPriority.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        // 
        // lblNotes
        // 
        this.lblNotes.Text = "Resolution Notes / Comments";
        this.lblNotes.Location = new System.Drawing.Point(30, 240);
        this.lblNotes.AutoSize = true;
        this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);

        // 
        // rtbWrapper
        // 
        this.rtbWrapper.Location = new System.Drawing.Point(30, 260);
        this.rtbWrapper.Size = new System.Drawing.Size(420, 120);
        this.rtbWrapper.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.rtbWrapper.Padding = new System.Windows.Forms.Padding(5);
        this.rtbWrapper.Controls.Add(this.rtbResolution);

        // 
        // rtbResolution
        // 
        this.rtbResolution.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rtbResolution.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.rtbResolution.BorderStyle = System.Windows.Forms.BorderStyle.None;

        // 
        // btnSave
        // 
        this.btnSave.Text = "Update Ticket";
        this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 86, 179);
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSave.FlatAppearance.BorderSize = 0;
        this.btnSave.Size = new System.Drawing.Size(140, 40);
        this.btnSave.Location = new System.Drawing.Point(30, 420);
        this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSave.Click += new System.EventHandler(this.OnSaveClicked);

        // 
        // TicketResolutionForm
        // 
        this.Size = new System.Drawing.Size(500, 550);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = System.Drawing.Color.White;
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.rtbWrapper);
        this.Controls.Add(this.lblNotes);
        this.Controls.Add(this.cmbPriority);
        this.Controls.Add(this.lblPriority);
        this.Controls.Add(this.cmbStatus);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.lblInfo);
        this.Controls.Add(this.lblHeader);
        
        this.rtbWrapper.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
