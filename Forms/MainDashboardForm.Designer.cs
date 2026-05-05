namespace ITAssetTicketingManager.Forms;

partial class MainDashboardForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.SplitContainer _splitContainer;
    private System.Windows.Forms.Panel _sidebarHeader;
    private System.Windows.Forms.Label _appNameLabel;
    private System.Windows.Forms.Label _staffBadge;
    private System.Windows.Forms.FlowLayoutPanel _navPanel;
    private System.Windows.Forms.Panel _topBar;
    private System.Windows.Forms.Label _pageTitle;
    private System.Windows.Forms.Label _userChip;
    private System.Windows.Forms.Panel _rightContainer;
    private System.Windows.Forms.Panel _workspacePanel;
    private System.Windows.Forms.Panel _ticketQueuePanel;
    private System.Windows.Forms.Panel _toolbar;
    private System.Windows.Forms.Button _newTicketBtn;
    private System.Windows.Forms.Button _refreshBtn;
    private System.Windows.Forms.Label _filterLabel;
    private System.Windows.Forms.ComboBox _statusFilter;
    private System.Windows.Forms.Label _statusBar;
    private System.Windows.Forms.FlowLayoutPanel _flowToolbar;
    private System.Windows.Forms.DataGridView _ticketGrid;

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
        this._splitContainer = new System.Windows.Forms.SplitContainer();
        this._sidebarHeader = new System.Windows.Forms.Panel();
        this._appNameLabel = new System.Windows.Forms.Label();
        this._staffBadge = new System.Windows.Forms.Label();
        this._navPanel = new System.Windows.Forms.FlowLayoutPanel();
        this._topBar = new System.Windows.Forms.Panel();
        this._pageTitle = new System.Windows.Forms.Label();
        this._userChip = new System.Windows.Forms.Label();
        this._rightContainer = new System.Windows.Forms.Panel();
        this._workspacePanel = new System.Windows.Forms.Panel();
        this._ticketQueuePanel = new System.Windows.Forms.Panel();
        this._toolbar = new System.Windows.Forms.Panel();
        this._newTicketBtn = new System.Windows.Forms.Button();
        this._refreshBtn = new System.Windows.Forms.Button();
        this._filterLabel = new System.Windows.Forms.Label();
        this._statusFilter = new System.Windows.Forms.ComboBox();
        this._statusBar = new System.Windows.Forms.Label();
        this._flowToolbar = new System.Windows.Forms.FlowLayoutPanel();
        this._ticketGrid = new System.Windows.Forms.DataGridView();

        ((System.ComponentModel.ISupportInitialize)(this._splitContainer)).BeginInit();
        this._splitContainer.Panel1.SuspendLayout();
        this._splitContainer.Panel2.SuspendLayout();
        this._splitContainer.SuspendLayout();
        this._sidebarHeader.SuspendLayout();
        this._topBar.SuspendLayout();
        this._rightContainer.SuspendLayout();
        this._ticketQueuePanel.SuspendLayout();
        this._toolbar.SuspendLayout();
        this._flowToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this._ticketGrid)).BeginInit();
        this.SuspendLayout();

        // 
        // _splitContainer
        // 
        this._splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        this._splitContainer.IsSplitterFixed = true;
        this._splitContainer.Panel1MinSize = 220;
        this._splitContainer.SplitterDistance = 220;
        this._splitContainer.SplitterWidth = 1;
        this._splitContainer.BackColor = System.Drawing.Color.FromArgb(22, 27, 41);
        
        // 
        // _splitContainer.Panel1
        // 
        this._splitContainer.Panel1.BackColor = System.Drawing.Color.FromArgb(22, 27, 41);
        this._splitContainer.Panel1.Controls.Add(this._navPanel);
        this._splitContainer.Panel1.Controls.Add(this._sidebarHeader);
        this._splitContainer.Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this._splitContainer_Panel1_Paint);
        
        // 
        // _splitContainer.Panel2
        // 
        this._splitContainer.Panel2.Controls.Add(this._rightContainer);

        // 
        // _sidebarHeader
        // 
        this._sidebarHeader.BackColor = System.Drawing.Color.FromArgb(22, 27, 41);
        this._sidebarHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this._sidebarHeader.Height = 78;
        this._sidebarHeader.Controls.Add(this._staffBadge);
        this._sidebarHeader.Controls.Add(this._appNameLabel);

        // 
        // _appNameLabel
        // 
        this._appNameLabel.AutoSize = true;
        this._appNameLabel.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this._appNameLabel.ForeColor = System.Drawing.Color.FromArgb(220, 225, 235);
        this._appNameLabel.Location = new System.Drawing.Point(16, 14);
        this._appNameLabel.Text = "IT Manager";

        // 
        // _staffBadge
        // 
        this._staffBadge.AutoSize = true;
        this._staffBadge.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this._staffBadge.ForeColor = System.Drawing.Color.FromArgb(130, 140, 165);
        this._staffBadge.Location = new System.Drawing.Point(16, 42);

        // 
        // _navPanel
        // 
        this._navPanel.AutoScroll = true;
        this._navPanel.BackColor = System.Drawing.Color.FromArgb(22, 27, 41);
        this._navPanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this._navPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this._navPanel.Padding = new System.Windows.Forms.Padding(10);
        this._navPanel.WrapContents = false;

        // 
        // _rightContainer
        // 
        this._rightContainer.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
        this._rightContainer.Dock = System.Windows.Forms.DockStyle.Fill;
        this._rightContainer.Controls.Add(this._workspacePanel);
        this._rightContainer.Controls.Add(this._topBar);

        // 
        // _topBar
        // 
        this._topBar.BackColor = System.Drawing.Color.FromArgb(26, 32, 48);
        this._topBar.Dock = System.Windows.Forms.DockStyle.Top;
        this._topBar.Height = 56;
        this._topBar.Paint += new System.Windows.Forms.PaintEventHandler(this._topBar_Paint);
        this._topBar.Controls.Add(this._userChip);
        this._topBar.Controls.Add(this._pageTitle);

        // 
        // _pageTitle
        // 
        this._pageTitle.AutoSize = false;
        this._pageTitle.Dock = System.Windows.Forms.DockStyle.Left;
        this._pageTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this._pageTitle.ForeColor = System.Drawing.Color.FromArgb(220, 225, 235);
        this._pageTitle.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
        this._pageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        this._pageTitle.Width = 500;

        // 
        // _userChip
        // 
        this._userChip.AutoSize = false;
        this._userChip.Dock = System.Windows.Forms.DockStyle.Right;
        this._userChip.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this._userChip.ForeColor = System.Drawing.Color.FromArgb(130, 140, 165);
        this._userChip.Padding = new System.Windows.Forms.Padding(0, 0, 20, 0);
        this._userChip.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this._userChip.Width = 240;

        // 
        // _workspacePanel
        // 
        this._workspacePanel.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
        this._workspacePanel.Dock = System.Windows.Forms.DockStyle.Fill;

        // 
        // _ticketQueuePanel
        // 
        this._ticketQueuePanel.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
        this._ticketQueuePanel.Dock = System.Windows.Forms.DockStyle.Fill;
        this._ticketQueuePanel.Controls.Add(this._ticketGrid);
        this._ticketQueuePanel.Controls.Add(this._toolbar);

        // 
        // _toolbar
        // 
        this._toolbar.BackColor = System.Drawing.Color.FromArgb(24, 30, 46);
        this._toolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this._toolbar.Height = 54;
        this._toolbar.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
        this._toolbar.Paint += new System.Windows.Forms.PaintEventHandler(this._toolbar_Paint);
        this._toolbar.Controls.Add(this._flowToolbar);
        this._toolbar.Controls.Add(this._statusBar);

        // 
        // _statusBar
        // 
        this._statusBar.AutoSize = false;
        this._statusBar.Dock = System.Windows.Forms.DockStyle.Right;
        this._statusBar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this._statusBar.ForeColor = System.Drawing.Color.FromArgb(130, 140, 165);
        this._statusBar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this._statusBar.Width = 300;
        this._statusBar.Text = "Loading…";

        // 
        // _flowToolbar
        // 
        this._flowToolbar.AutoSize = true;
        this._flowToolbar.Dock = System.Windows.Forms.DockStyle.Left;
        this._flowToolbar.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        this._flowToolbar.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
        this._flowToolbar.WrapContents = false;
        this._flowToolbar.Controls.Add(this._newTicketBtn);
        this._flowToolbar.Controls.Add(this._refreshBtn);
        this._flowToolbar.Controls.Add(this._filterLabel);
        this._flowToolbar.Controls.Add(this._statusFilter);

        // 
        // _newTicketBtn
        // 
        this._newTicketBtn.AutoSize = false;
        this._newTicketBtn.BackColor = System.Drawing.Color.FromArgb(56, 139, 255);
        this._newTicketBtn.Cursor = System.Windows.Forms.Cursors.Hand;
        this._newTicketBtn.FlatAppearance.BorderSize = 0;
        this._newTicketBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._newTicketBtn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this._newTicketBtn.ForeColor = System.Drawing.Color.White;
        this._newTicketBtn.Height = 34;
        this._newTicketBtn.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this._newTicketBtn.Text = "＋  New Ticket";
        this._newTicketBtn.Width = 130;
        this._newTicketBtn.Click += new System.EventHandler(this._newTicketBtn_Click);
        this._newTicketBtn.MouseEnter += new System.EventHandler(this.MakeToolbarButton_MouseEnter);
        this._newTicketBtn.MouseLeave += new System.EventHandler(this.MakeToolbarButton_MouseLeave);

        // 
        // _refreshBtn
        // 
        this._refreshBtn.AutoSize = false;
        this._refreshBtn.BackColor = System.Drawing.Color.FromArgb(30, 37, 56);
        this._refreshBtn.Cursor = System.Windows.Forms.Cursors.Hand;
        this._refreshBtn.FlatAppearance.BorderSize = 0;
        this._refreshBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._refreshBtn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this._refreshBtn.ForeColor = System.Drawing.Color.FromArgb(220, 225, 235);
        this._refreshBtn.Height = 34;
        this._refreshBtn.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this._refreshBtn.Text = "⟳  Refresh";
        this._refreshBtn.Width = 130;
        this._refreshBtn.Click += new System.EventHandler(this._refreshBtn_Click);
        this._refreshBtn.MouseEnter += new System.EventHandler(this.MakeToolbarButton_MouseEnter);
        this._refreshBtn.MouseLeave += new System.EventHandler(this.MakeToolbarButton_MouseLeave);

        // 
        // _filterLabel
        // 
        this._filterLabel.AutoSize = false;
        this._filterLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this._filterLabel.ForeColor = System.Drawing.Color.FromArgb(130, 140, 165);
        this._filterLabel.Height = 34;
        this._filterLabel.Text = "Filter:";
        this._filterLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        this._filterLabel.Width = 42;

        // 
        // _statusFilter
        // 
        this._statusFilter.BackColor = System.Drawing.Color.FromArgb(30, 37, 56);
        this._statusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this._statusFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this._statusFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this._statusFilter.ForeColor = System.Drawing.Color.FromArgb(220, 225, 235);
        this._statusFilter.Height = 34;
        this._statusFilter.Width = 160;
        this._statusFilter.Items.AddRange(new object[] { "All", "Open", "In Progress", "Resolved" });
        this._statusFilter.SelectedIndexChanged += new System.EventHandler(this._statusFilter_SelectedIndexChanged);

        // 
        // _ticketGrid
        // 
        this._ticketGrid.AllowUserToAddRows = false;
        this._ticketGrid.AllowUserToDeleteRows = false;
        this._ticketGrid.AllowUserToResizeRows = false;
        this._ticketGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this._ticketGrid.BackgroundColor = System.Drawing.Color.FromArgb(22, 28, 42);
        this._ticketGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this._ticketGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this._ticketGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
        this._ticketGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this._ticketGrid.ColumnHeadersHeight = 38;
        this._ticketGrid.Dock = System.Windows.Forms.DockStyle.Fill;
        this._ticketGrid.EnableHeadersVisualStyles = false;
        this._ticketGrid.GridColor = System.Drawing.Color.FromArgb(40, 50, 72);
        this._ticketGrid.MultiSelect = false;
        this._ticketGrid.ReadOnly = true;
        this._ticketGrid.RowHeadersVisible = false;
        this._ticketGrid.RowTemplate.Height = 36;
        this._ticketGrid.ScrollBars = System.Windows.Forms.ScrollBars.Both;
        this._ticketGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        
        this._ticketGrid.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(22, 28, 42);
        this._ticketGrid.DefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(220, 225, 235);
        this._ticketGrid.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(38, 80, 150);
        this._ticketGrid.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
        this._ticketGrid.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this._ticketGrid.DefaultCellStyle.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);

        this._ticketGrid.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(26, 33, 50);
        this._ticketGrid.AlternatingRowsDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(38, 80, 150);

        this._ticketGrid.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(30, 37, 56);
        this._ticketGrid.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(130, 140, 165);
        this._ticketGrid.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
        this._ticketGrid.ColumnHeadersDefaultCellStyle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
        this._ticketGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(30, 37, 56);

        // 
        // MainDashboardForm
        // 
        this.BackColor = System.Drawing.Color.FromArgb(18, 22, 33);
        this.ClientSize = new System.Drawing.Size(1380, 820);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.MinimumSize = new System.Drawing.Size(1100, 640);
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "IT Asset & Ticketing Manager";
        
        this.Controls.Add(this._splitContainer);

        this._splitContainer.Panel1.ResumeLayout(false);
        this._splitContainer.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._splitContainer)).EndInit();
        this._splitContainer.ResumeLayout(false);
        this._sidebarHeader.ResumeLayout(false);
        this._sidebarHeader.PerformLayout();
        this._topBar.ResumeLayout(false);
        this._rightContainer.ResumeLayout(false);
        this._ticketQueuePanel.ResumeLayout(false);
        this._toolbar.ResumeLayout(false);
        this._toolbar.PerformLayout();
        this._flowToolbar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this._ticketGrid)).EndInit();
        this.ResumeLayout(false);
    }
}
