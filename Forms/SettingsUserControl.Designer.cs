namespace ITAssetTicketingManager.Forms;

partial class SettingsUserControl
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel pnlRightContainer;
    private System.Windows.Forms.FlowLayoutPanel flow;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnManageKB;
    private System.Windows.Forms.Panel pnlGridWrapper;
    private System.Windows.Forms.Panel card;
    private System.Windows.Forms.Panel strip;
    private System.Windows.Forms.Label lblSection;
    private System.Windows.Forms.Label lblRecordCount;
    private System.Windows.Forms.DataGridView gridStaff;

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
        pnlHeader = new Panel();
        pnlRightContainer = new Panel();
        flow = new FlowLayoutPanel();
        btnAdd = new Button();
        btnManageKB = new Button();
        lblTitle = new Label();
        pnlGridWrapper = new Panel();
        card = new Panel();
        gridStaff = new DataGridView();
        strip = new Panel();
        lblRecordCount = new Label();
        lblSection = new Label();
        pnlHeader.SuspendLayout();
        pnlRightContainer.SuspendLayout();
        flow.SuspendLayout();
        pnlGridWrapper.SuspendLayout();
        card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridStaff).BeginInit();
        strip.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.White;
        pnlHeader.Controls.Add(pnlRightContainer);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(28, 0, 20, 0);
        pnlHeader.Size = new Size(1331, 70);
        pnlHeader.TabIndex = 1;
        pnlHeader.Paint += pnlHeader_Paint;
        // 
        // pnlRightContainer
        // 
        pnlRightContainer.BackColor = Color.White;
        pnlRightContainer.Controls.Add(flow);
        pnlRightContainer.Dock = DockStyle.Right;
        pnlRightContainer.Location = new Point(1111, 0);
        pnlRightContainer.Name = "pnlRightContainer";
        pnlRightContainer.Size = new Size(380, 70);
        pnlRightContainer.TabIndex = 0;
        pnlRightContainer.AutoSize = true;
        pnlRightContainer.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        // 
        // flow
        // 
        flow.BackColor = Color.Transparent;
        flow.Controls.Add(btnAdd);
        flow.Controls.Add(btnManageKB);
        flow.Dock = DockStyle.Fill;
        flow.FlowDirection = FlowDirection.RightToLeft;
        flow.Location = new Point(0, 0);
        flow.Name = "flow";
        flow.Padding = new Padding(0, 16, 0, 0);
        flow.Size = new Size(380, 70);
        flow.TabIndex = 0;
        flow.WrapContents = false;
        flow.AutoSize = true;
        flow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(0, 86, 179);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(60, 16);
        btnAdd.Margin = new Padding(6, 0, 0, 0);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(140, 36);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "＋  Add Staff";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        btnAdd.MouseEnter += btnAdd_MouseEnter;
        btnAdd.MouseLeave += btnAdd_MouseLeave;
        // 
        // btnManageKB
        // 
        btnManageKB.BackColor = Color.FromArgb(34, 197, 120);
        btnManageKB.Cursor = Cursors.Hand;
        btnManageKB.FlatAppearance.BorderSize = 0;
        btnManageKB.FlatStyle = FlatStyle.Flat;
        btnManageKB.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnManageKB.ForeColor = Color.White;
        btnManageKB.Margin = new Padding(6, 0, 0, 0);
        btnManageKB.Name = "btnManageKB";
        btnManageKB.Size = new Size(155, 36);
        btnManageKB.TabIndex = 2;
        btnManageKB.Text = "Add KB Article";
        btnManageKB.UseVisualStyleBackColor = false;
        btnManageKB.Click += btnManageKB_Click;
        btnManageKB.MouseEnter += btnManageKB_MouseEnter;
        btnManageKB.MouseLeave += btnManageKB_MouseLeave;
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Left;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(22, 32, 56);
        lblTitle.Location = new Point(28, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(380, 70);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "System Administration";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlGridWrapper
        // 
        pnlGridWrapper.BackColor = Color.FromArgb(244, 247, 246);
        pnlGridWrapper.Controls.Add(card);
        pnlGridWrapper.Dock = DockStyle.Fill;
        pnlGridWrapper.Location = new Point(0, 70);
        pnlGridWrapper.Name = "pnlGridWrapper";
        pnlGridWrapper.Padding = new Padding(24, 16, 24, 24);
        pnlGridWrapper.Size = new Size(1331, 422);
        pnlGridWrapper.TabIndex = 0;
        // 
        // card
        // 
        card.BackColor = Color.White;
        card.Controls.Add(gridStaff);
        card.Controls.Add(strip);
        card.Dock = DockStyle.Fill;
        card.Location = new Point(24, 16);
        card.Name = "card";
        card.Size = new Size(1283, 382);
        card.TabIndex = 0;
        card.Paint += card_Paint;
        // 
        // gridStaff
        // 
        gridStaff.ColumnHeadersHeight = 29;
        gridStaff.Dock = DockStyle.Fill;
        gridStaff.Location = new Point(0, 42);
        gridStaff.Name = "gridStaff";
        gridStaff.RowHeadersWidth = 51;
        gridStaff.Size = new Size(1283, 340);
        gridStaff.TabIndex = 0;
        // 
        // strip
        // 
        strip.BackColor = Color.White;
        strip.Controls.Add(lblRecordCount);
        strip.Controls.Add(lblSection);
        strip.Dock = DockStyle.Top;
        strip.Location = new Point(0, 0);
        strip.Name = "strip";
        strip.Padding = new Padding(16, 0, 16, 0);
        strip.Size = new Size(1283, 42);
        strip.TabIndex = 1;
        strip.Paint += strip_Paint;
        // 
        // lblRecordCount
        // 
        lblRecordCount.Dock = DockStyle.Right;
        lblRecordCount.Font = new Font("Segoe UI", 8.5F);
        lblRecordCount.ForeColor = Color.FromArgb(120, 130, 148);
        lblRecordCount.Location = new Point(1167, 0);
        lblRecordCount.Name = "lblRecordCount";
        lblRecordCount.Size = new Size(100, 42);
        lblRecordCount.TabIndex = 0;
        lblRecordCount.Text = "0 records";
        lblRecordCount.TextAlign = ContentAlignment.MiddleRight;
        // 
        // lblSection
        // 
        lblSection.Dock = DockStyle.Left;
        lblSection.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        lblSection.ForeColor = Color.FromArgb(120, 130, 148);
        lblSection.Location = new Point(16, 0);
        lblSection.Name = "lblSection";
        lblSection.Size = new Size(200, 42);
        lblSection.TabIndex = 1;
        lblSection.Text = "REGISTERED IT STAFF";
        lblSection.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // SettingsUserControl
        // 
        BackColor = Color.FromArgb(244, 247, 246);
        Controls.Add(pnlGridWrapper);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 9.5F);
        Name = "SettingsUserControl";
        Size = new Size(1331, 492);
        pnlHeader.ResumeLayout(false);
        pnlRightContainer.ResumeLayout(false);
        flow.ResumeLayout(false);
        pnlGridWrapper.ResumeLayout(false);
        card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridStaff).EndInit();
        strip.ResumeLayout(false);
        ResumeLayout(false);
    }
}
