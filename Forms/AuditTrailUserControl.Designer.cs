namespace ITAssetTicketingManager.Forms;

partial class AuditTrailUserControl
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.TabControl tabAudit;
    private System.Windows.Forms.TabPage tabHardware;
    private System.Windows.Forms.TabPage tabTickets;
    private System.Windows.Forms.DataGridView dgvHardwareLogs;
    private System.Windows.Forms.DataGridView dgvTicketLogs;
    private System.Windows.Forms.Label lblTitle;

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
        this.tabAudit = new System.Windows.Forms.TabControl();
        this.tabHardware = new System.Windows.Forms.TabPage();
        this.dgvHardwareLogs = new System.Windows.Forms.DataGridView();
        this.tabTickets = new System.Windows.Forms.TabPage();
        this.dgvTicketLogs = new System.Windows.Forms.DataGridView();
        this.lblTitle = new System.Windows.Forms.Label();

        this.tabAudit.SuspendLayout();
        this.tabHardware.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvHardwareLogs)).BeginInit();
        this.tabTickets.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvTicketLogs)).BeginInit();
        this.SuspendLayout();

        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(32)))), ((int)(((byte)(56)))));
        this.lblTitle.Location = new System.Drawing.Point(20, 20);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(126, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Audit Trail";

        // 
        // tabAudit
        // 
        this.tabAudit.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
        this.tabAudit.Controls.Add(this.tabHardware);
        this.tabAudit.Controls.Add(this.tabTickets);
        this.tabAudit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.tabAudit.Location = new System.Drawing.Point(20, 70);
        this.tabAudit.Name = "tabAudit";
        this.tabAudit.SelectedIndex = 0;
        this.tabAudit.Size = new System.Drawing.Size(960, 510);
        this.tabAudit.TabIndex = 1;

        // 
        // tabHardware
        // 
        this.tabHardware.Controls.Add(this.dgvHardwareLogs);
        this.tabHardware.Location = new System.Drawing.Point(4, 26);
        this.tabHardware.Name = "tabHardware";
        this.tabHardware.Padding = new System.Windows.Forms.Padding(3);
        this.tabHardware.Size = new System.Drawing.Size(952, 480);
        this.tabHardware.TabIndex = 0;
        this.tabHardware.Text = "Hardware Changes";
        this.tabHardware.UseVisualStyleBackColor = true;

        // 
        // dgvHardwareLogs
        // 
        this.dgvHardwareLogs.AllowUserToAddRows = false;
        this.dgvHardwareLogs.AllowUserToDeleteRows = false;
        this.dgvHardwareLogs.BackgroundColor = System.Drawing.Color.White;
        this.dgvHardwareLogs.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgvHardwareLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvHardwareLogs.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvHardwareLogs.Location = new System.Drawing.Point(3, 3);
        this.dgvHardwareLogs.Name = "dgvHardwareLogs";
        this.dgvHardwareLogs.ReadOnly = true;
        this.dgvHardwareLogs.RowHeadersVisible = false;
        this.dgvHardwareLogs.RowTemplate.Height = 35;
        this.dgvHardwareLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvHardwareLogs.Size = new System.Drawing.Size(946, 474);
        this.dgvHardwareLogs.TabIndex = 0;

        // 
        // tabTickets
        // 
        this.tabTickets.Controls.Add(this.dgvTicketLogs);
        this.tabTickets.Location = new System.Drawing.Point(4, 26);
        this.tabTickets.Name = "tabTickets";
        this.tabTickets.Padding = new System.Windows.Forms.Padding(3);
        this.tabTickets.Size = new System.Drawing.Size(952, 480);
        this.tabTickets.TabIndex = 1;
        this.tabTickets.Text = "Ticket History";
        this.tabTickets.UseVisualStyleBackColor = true;

        // 
        // dgvTicketLogs
        // 
        this.dgvTicketLogs.AllowUserToAddRows = false;
        this.dgvTicketLogs.AllowUserToDeleteRows = false;
        this.dgvTicketLogs.BackgroundColor = System.Drawing.Color.White;
        this.dgvTicketLogs.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgvTicketLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvTicketLogs.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvTicketLogs.Location = new System.Drawing.Point(3, 3);
        this.dgvTicketLogs.Name = "dgvTicketLogs";
        this.dgvTicketLogs.ReadOnly = true;
        this.dgvTicketLogs.RowHeadersVisible = false;
        this.dgvTicketLogs.RowTemplate.Height = 35;
        this.dgvTicketLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvTicketLogs.Size = new System.Drawing.Size(946, 474);
        this.dgvTicketLogs.TabIndex = 0;

        // 
        // AuditTrailUserControl
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(246)))));
        this.Controls.Add(this.tabAudit);
        this.Controls.Add(this.lblTitle);
        this.Name = "AuditTrailUserControl";
        this.Size = new System.Drawing.Size(1000, 600);
        this.tabAudit.ResumeLayout(false);
        this.tabHardware.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvHardwareLogs)).EndInit();
        this.tabTickets.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvTicketLogs)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
