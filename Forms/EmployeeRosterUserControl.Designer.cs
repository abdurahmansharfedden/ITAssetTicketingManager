namespace ITAssetTicketingManager.Forms;

partial class EmployeeRosterUserControl
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel pnlRightContainer;
    private System.Windows.Forms.FlowLayoutPanel flow;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Panel searchPanel;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Panel pnlGridWrapper;
    private System.Windows.Forms.Panel card;
    private System.Windows.Forms.Panel strip;
    private System.Windows.Forms.Label lblSection;
    private System.Windows.Forms.Label lblRecordCount;
    private System.Windows.Forms.DataGridView gridEmployees;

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
        searchPanel = new Panel();
        txtSearch = new TextBox();
        lblTitle = new Label();
        pnlGridWrapper = new Panel();
        card = new Panel();
        gridEmployees = new DataGridView();
        strip = new Panel();
        lblRecordCount = new Label();
        lblSection = new Label();
        pnlHeader.SuspendLayout();
        pnlRightContainer.SuspendLayout();
        flow.SuspendLayout();
        searchPanel.SuspendLayout();
        pnlGridWrapper.SuspendLayout();
        card.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridEmployees).BeginInit();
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
        pnlRightContainer.Location = new Point(851, 0);
        pnlRightContainer.Name = "pnlRightContainer";
        pnlRightContainer.Size = new Size(460, 70);
        pnlRightContainer.TabIndex = 0;
        // 
        // flow
        // 
        flow.BackColor = Color.Transparent;
        flow.Controls.Add(btnAdd);
        flow.Controls.Add(searchPanel);
        flow.Dock = DockStyle.Fill;
        flow.FlowDirection = FlowDirection.RightToLeft;
        flow.Location = new Point(0, 0);
        flow.Name = "flow";
        flow.Padding = new Padding(0, 16, 0, 0);
        flow.Size = new Size(460, 70);
        flow.TabIndex = 0;
        flow.WrapContents = false;
        // 
        // btnAdd
        // 
        btnAdd.BackColor = Color.FromArgb(0, 86, 179);
        btnAdd.Cursor = Cursors.Hand;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAdd.ForeColor = Color.White;
        btnAdd.Location = new Point(300, 16);
        btnAdd.Margin = new Padding(6, 0, 0, 0);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(160, 36);
        btnAdd.TabIndex = 0;
        btnAdd.Text = "＋  Add Employee";
        btnAdd.UseVisualStyleBackColor = false;
        btnAdd.Click += btnAdd_Click;
        btnAdd.MouseEnter += btnAdd_MouseEnter;
        btnAdd.MouseLeave += btnAdd_MouseLeave;
        // 
        // searchPanel
        // 
        searchPanel.BackColor = Color.FromArgb(248, 249, 251);
        searchPanel.Controls.Add(txtSearch);
        searchPanel.Location = new Point(54, 16);
        searchPanel.Margin = new Padding(6, 0, 0, 0);
        searchPanel.Name = "searchPanel";
        searchPanel.Size = new Size(240, 36);
        searchPanel.TabIndex = 1;
        searchPanel.Paint += searchPanel_Paint;
        // 
        // txtSearch
        // 
        txtSearch.BackColor = Color.FromArgb(248, 249, 251);
        txtSearch.BorderStyle = BorderStyle.None;
        txtSearch.Dock = DockStyle.Fill;
        txtSearch.Font = new Font("Segoe UI", 9.5F);
        txtSearch.ForeColor = Color.FromArgb(22, 32, 56);
        txtSearch.Location = new Point(0, 0);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search by name, dept, email...";
        txtSearch.Size = new Size(240, 22);
        txtSearch.TabIndex = 0;
        txtSearch.TextChanged += txtSearch_TextChanged;
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Left;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(22, 32, 56);
        lblTitle.Location = new Point(28, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(320, 70);
        lblTitle.TabIndex = 1;
        lblTitle.Text = "Employee Roster";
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
        card.Controls.Add(gridEmployees);
        card.Controls.Add(strip);
        card.Dock = DockStyle.Fill;
        card.Location = new Point(24, 16);
        card.Name = "card";
        card.Size = new Size(1283, 382);
        card.TabIndex = 0;
        card.Paint += card_Paint;
        // 
        // gridEmployees
        // 
        gridEmployees.ColumnHeadersHeight = 29;
        gridEmployees.Dock = DockStyle.Fill;
        gridEmployees.Location = new Point(0, 42);
        gridEmployees.Name = "gridEmployees";
        gridEmployees.RowHeadersWidth = 51;
        gridEmployees.Size = new Size(1283, 340);
        gridEmployees.TabIndex = 0;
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
        lblSection.Size = new Size(140, 42);
        lblSection.TabIndex = 1;
        lblSection.Text = "ALL EMPLOYEES";
        lblSection.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // EmployeeRosterUserControl
        // 
        BackColor = Color.FromArgb(244, 247, 246);
        Controls.Add(pnlGridWrapper);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 9.5F);
        Name = "EmployeeRosterUserControl";
        Size = new Size(1331, 492);
        pnlHeader.ResumeLayout(false);
        pnlRightContainer.ResumeLayout(false);
        flow.ResumeLayout(false);
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        pnlGridWrapper.ResumeLayout(false);
        card.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridEmployees).EndInit();
        strip.ResumeLayout(false);
        ResumeLayout(false);
    }
}
