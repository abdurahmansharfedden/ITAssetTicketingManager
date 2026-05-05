namespace ITAssetTicketingManager.Forms;

partial class MainLayoutForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlSidebar;
    private System.Windows.Forms.Panel pnlMainContent;
    private System.Windows.Forms.FlowLayoutPanel flpNavButtons;
    private System.Windows.Forms.Panel pnlLogoArea;
    private System.Windows.Forms.Label lblLogo;
    private System.Windows.Forms.Label lblLogoSub;
    private System.Windows.Forms.Panel pnlDot;
    private System.Windows.Forms.Button btnCreateTicket;
    private System.Windows.Forms.Panel pnlCreateWrapper;
    private System.Windows.Forms.Panel pnlDivider;
    private System.Windows.Forms.Label lblNavSection;
    private System.Windows.Forms.Button btnNavDashboard;
    private System.Windows.Forms.Button btnNavInventory;
    private System.Windows.Forms.Button btnNavRoster;
    private System.Windows.Forms.Button btnNavTickets;
    private System.Windows.Forms.Button btnNavSettings;
    private System.Windows.Forms.Button btnNavAuditTrail;
    private System.Windows.Forms.Button btnNavLogout;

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
        this.pnlSidebar = new System.Windows.Forms.Panel();
        this.pnlMainContent = new System.Windows.Forms.Panel();
        this.flpNavButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.pnlLogoArea = new System.Windows.Forms.Panel();
        this.lblLogo = new System.Windows.Forms.Label();
        this.lblLogoSub = new System.Windows.Forms.Label();
        this.pnlDot = new System.Windows.Forms.Panel();
        this.btnCreateTicket = new System.Windows.Forms.Button();
        this.pnlCreateWrapper = new System.Windows.Forms.Panel();
        this.pnlDivider = new System.Windows.Forms.Panel();
        this.lblNavSection = new System.Windows.Forms.Label();
        this.btnNavDashboard = new System.Windows.Forms.Button();
        this.btnNavInventory = new System.Windows.Forms.Button();
        this.btnNavRoster = new System.Windows.Forms.Button();
        this.btnNavTickets = new System.Windows.Forms.Button();
        this.btnNavSettings = new System.Windows.Forms.Button();
        this.btnNavAuditTrail = new System.Windows.Forms.Button();
        this.btnNavLogout = new System.Windows.Forms.Button();

        this.pnlSidebar.SuspendLayout();
        this.flpNavButtons.SuspendLayout();
        this.pnlLogoArea.SuspendLayout();
        this.pnlCreateWrapper.SuspendLayout();
        this.SuspendLayout();

        // 
        // pnlMainContent
        // 
        this.pnlMainContent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlMainContent.BackColor = System.Drawing.Color.FromArgb(244, 247, 246);

        // 
        // pnlSidebar
        // 
        this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
        this.pnlSidebar.Width = 250;
        this.pnlSidebar.BackColor = System.Drawing.Color.White;
        this.pnlSidebar.Controls.Add(this.flpNavButtons);
        this.pnlSidebar.Controls.Add(this.pnlCreateWrapper);
        this.pnlSidebar.Controls.Add(this.pnlDivider);
        this.pnlSidebar.Controls.Add(this.pnlLogoArea);

        // 
        // pnlLogoArea
        // 
        this.pnlLogoArea.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlLogoArea.Height = 80;
        this.pnlLogoArea.BackColor = System.Drawing.Color.White;
        this.pnlLogoArea.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
        this.pnlLogoArea.Controls.Add(this.lblLogo);
        this.pnlLogoArea.Controls.Add(this.lblLogoSub);
        this.pnlLogoArea.Controls.Add(this.pnlDot);

        // 
        // lblLogo
        // 
        this.lblLogo.Text = "AssetCore";
        this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.lblLogo.Location = new System.Drawing.Point(20, 24);
        this.lblLogo.Size = new System.Drawing.Size(190, 30);

        // 
        // lblLogoSub
        // 
        this.lblLogoSub.Text = "IT Asset Management";
        this.lblLogoSub.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblLogoSub.ForeColor = System.Drawing.Color.FromArgb(140, 150, 165);
        this.lblLogoSub.Location = new System.Drawing.Point(20, 54);
        this.lblLogoSub.Size = new System.Drawing.Size(190, 18);

        // 
        // pnlDot
        // 
        this.pnlDot.BackColor = System.Drawing.Color.FromArgb(0, 86, 179);
        this.pnlDot.Location = new System.Drawing.Point(20, 32);
        this.pnlDot.Size = new System.Drawing.Size(10, 10);

        // 
        // pnlDivider
        // 
        this.pnlDivider.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlDivider.Height = 1;
        this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(228, 232, 235);

        // 
        // pnlCreateWrapper
        // 
        this.pnlCreateWrapper.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlCreateWrapper.Height = 62;
        this.pnlCreateWrapper.BackColor = System.Drawing.Color.White;
        this.pnlCreateWrapper.Padding = new System.Windows.Forms.Padding(18, 8, 18, 8);
        this.pnlCreateWrapper.Controls.Add(this.btnCreateTicket);

        // 
        // btnCreateTicket
        // 
        this.btnCreateTicket.Text = "+ Create New Ticket";
        this.btnCreateTicket.Dock = System.Windows.Forms.DockStyle.Fill;
        this.btnCreateTicket.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnCreateTicket.BackColor = System.Drawing.Color.FromArgb(0, 86, 179);
        this.btnCreateTicket.ForeColor = System.Drawing.Color.White;
        this.btnCreateTicket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCreateTicket.FlatAppearance.BorderSize = 0;
        this.btnCreateTicket.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnCreateTicket.MouseEnter += new System.EventHandler(this.btnCreateTicket_MouseEnter);
        this.btnCreateTicket.MouseLeave += new System.EventHandler(this.btnCreateTicket_MouseLeave);

        // 
        // flpNavButtons
        // 
        this.flpNavButtons.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpNavButtons.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.flpNavButtons.WrapContents = false;
        this.flpNavButtons.AutoScroll = true;
        this.flpNavButtons.BackColor = System.Drawing.Color.White;
        this.flpNavButtons.Padding = new System.Windows.Forms.Padding(0, 10, 0, 10);
        this.flpNavButtons.Controls.Add(this.lblNavSection);
        this.flpNavButtons.Controls.Add(this.btnNavDashboard);
        this.flpNavButtons.Controls.Add(this.btnNavInventory);
        this.flpNavButtons.Controls.Add(this.btnNavRoster);
        this.flpNavButtons.Controls.Add(this.btnNavTickets);
        this.flpNavButtons.Controls.Add(this.btnNavSettings);
        this.flpNavButtons.Controls.Add(this.btnNavAuditTrail);
        this.flpNavButtons.Controls.Add(this.btnNavLogout);

        // 
        // lblNavSection
        // 
        this.lblNavSection.Text = "NAVIGATION";
        this.lblNavSection.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblNavSection.ForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
        this.lblNavSection.Size = new System.Drawing.Size(230, 22);
        this.lblNavSection.Padding = new System.Windows.Forms.Padding(22, 0, 0, 0);
        this.lblNavSection.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.lblNavSection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // btnNavDashboard
        // 
        this.btnNavDashboard.Text = "  Dashboard";
        this.btnNavDashboard.Size = new System.Drawing.Size(234, 55);
        this.btnNavDashboard.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnNavDashboard.ForeColor = System.Drawing.Color.FromArgb(70, 80, 95);
        this.btnNavDashboard.BackColor = System.Drawing.Color.White;
        this.btnNavDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavDashboard.FlatAppearance.BorderSize = 0;
        this.btnNavDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavDashboard.Margin = new System.Windows.Forms.Padding(8, 2, 8, 2);
        this.btnNavDashboard.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
        this.btnNavDashboard.Tag = "Dashboard";

        // 
        // btnNavInventory
        // 
        this.btnNavInventory.Text = "  Hardware Inventory";
        this.btnNavInventory.Size = new System.Drawing.Size(234, 55);
        this.btnNavInventory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnNavInventory.ForeColor = System.Drawing.Color.FromArgb(70, 80, 95);
        this.btnNavInventory.BackColor = System.Drawing.Color.White;
        this.btnNavInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavInventory.FlatAppearance.BorderSize = 0;
        this.btnNavInventory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavInventory.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavInventory.Margin = new System.Windows.Forms.Padding(8, 2, 8, 2);
        this.btnNavInventory.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
        this.btnNavInventory.Tag = "Hardware Inventory";

        // 
        // btnNavRoster
        // 
        this.btnNavRoster.Text = "  Employee Roster";
        this.btnNavRoster.Size = new System.Drawing.Size(234, 55);
        this.btnNavRoster.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnNavRoster.ForeColor = System.Drawing.Color.FromArgb(70, 80, 95);
        this.btnNavRoster.BackColor = System.Drawing.Color.White;
        this.btnNavRoster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavRoster.FlatAppearance.BorderSize = 0;
        this.btnNavRoster.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavRoster.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavRoster.Margin = new System.Windows.Forms.Padding(8, 2, 8, 2);
        this.btnNavRoster.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
        this.btnNavRoster.Tag = "Employee Roster";

        // 
        // btnNavTickets
        // 
        this.btnNavTickets.Text = "  Support Tickets";
        this.btnNavTickets.Size = new System.Drawing.Size(234, 55);
        this.btnNavTickets.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnNavTickets.ForeColor = System.Drawing.Color.FromArgb(70, 80, 95);
        this.btnNavTickets.BackColor = System.Drawing.Color.White;
        this.btnNavTickets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavTickets.FlatAppearance.BorderSize = 0;
        this.btnNavTickets.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavTickets.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavTickets.Margin = new System.Windows.Forms.Padding(8, 2, 8, 2);
        this.btnNavTickets.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
        this.btnNavTickets.Tag = "Support Tickets";

        // 
        // btnNavSettings
        // 
        this.btnNavSettings.Text = "  Admin Settings";
        this.btnNavSettings.Size = new System.Drawing.Size(234, 55);
        this.btnNavSettings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnNavSettings.ForeColor = System.Drawing.Color.FromArgb(70, 80, 95);
        this.btnNavSettings.BackColor = System.Drawing.Color.White;
        this.btnNavSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavSettings.FlatAppearance.BorderSize = 0;
        this.btnNavSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavSettings.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavSettings.Margin = new System.Windows.Forms.Padding(8, 2, 8, 2);
        this.btnNavSettings.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
        this.btnNavSettings.Tag = "Admin Settings";

        // 
        // btnNavAuditTrail
        // 
        this.btnNavAuditTrail.Text = "  Audit Trail";
        this.btnNavAuditTrail.Size = new System.Drawing.Size(234, 55);
        this.btnNavAuditTrail.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnNavAuditTrail.ForeColor = System.Drawing.Color.FromArgb(70, 80, 95);
        this.btnNavAuditTrail.BackColor = System.Drawing.Color.White;
        this.btnNavAuditTrail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavAuditTrail.FlatAppearance.BorderSize = 0;
        this.btnNavAuditTrail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavAuditTrail.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavAuditTrail.Margin = new System.Windows.Forms.Padding(8, 2, 8, 2);
        this.btnNavAuditTrail.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
        this.btnNavAuditTrail.Tag = "Audit Trail";

        // 
        // btnNavLogout
        // 
        this.btnNavLogout.Text = "  Log Out";
        this.btnNavLogout.Size = new System.Drawing.Size(234, 55);
        this.btnNavLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnNavLogout.ForeColor = System.Drawing.Color.FromArgb(220, 53, 69);
        this.btnNavLogout.BackColor = System.Drawing.Color.White;
        this.btnNavLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnNavLogout.FlatAppearance.BorderSize = 0;
        this.btnNavLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this.btnNavLogout.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnNavLogout.Margin = new System.Windows.Forms.Padding(8, 40, 8, 2);
        this.btnNavLogout.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
        this.btnNavLogout.Tag = "Log Out";

        // 
        // MainLayoutForm
        // 
        this.Text = "AssetCore - IT Management";
        this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
        this.MinimumSize = new System.Drawing.Size(1100, 660);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.BackColor = System.Drawing.Color.FromArgb(244, 247, 246);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.Controls.Add(this.pnlMainContent);
        this.Controls.Add(this.pnlSidebar);

        this.pnlLogoArea.ResumeLayout(false);
        this.pnlCreateWrapper.ResumeLayout(false);
        this.flpNavButtons.ResumeLayout(false);
        this.pnlSidebar.ResumeLayout(false);
        this.ResumeLayout(false);
    }
}
