namespace ITAssetTicketingManager.Forms;

partial class DashboardUserControl
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.FlowLayoutPanel rightFlow;
    private System.Windows.Forms.Label lblToday;
    private System.Windows.Forms.Button btnAddStaff;
    private System.Windows.Forms.Panel pnlStatsRow;
    private System.Windows.Forms.TableLayoutPanel gridStats;
    private System.Windows.Forms.Panel pnlStat1;
    private System.Windows.Forms.Label lblTotalAssetsTitle;
    private System.Windows.Forms.Label lblTotalAssets;
    private System.Windows.Forms.Label lblTotalAssetsSub;
    private System.Windows.Forms.Panel pnlStat2;
    private System.Windows.Forms.Label lblInStorageTitle;
    private System.Windows.Forms.Label lblInStorage;
    private System.Windows.Forms.Label lblInStorageSub;
    private System.Windows.Forms.Panel pnlStat3;
    private System.Windows.Forms.Label lblOpenTicketsTitle;
    private System.Windows.Forms.Label lblOpenTickets;
    private System.Windows.Forms.Label lblOpenTicketsSub;
    private System.Windows.Forms.Panel pnlStat4;
    private System.Windows.Forms.Label lblEmployeesTitle;
    private System.Windows.Forms.Label lblEmployees;
    private System.Windows.Forms.Label lblEmployeesSub;
    private System.Windows.Forms.Panel pnlBody;
    private System.Windows.Forms.Panel pnlBodyContainer;
    private System.Windows.Forms.SplitContainer split;
    private System.Windows.Forms.Panel pnlActivityFeed;
    private System.Windows.Forms.Label lblActivityHeading;
    private System.Windows.Forms.Label lblActivitySub;
    private System.Windows.Forms.Panel divActivity;
    private System.Windows.Forms.Panel spacerActivity;
    private System.Windows.Forms.DataGridView gridActivity;
    private System.Windows.Forms.Label lblNoActivity;
    private System.Windows.Forms.Panel pnlTasks;
    private System.Windows.Forms.Label lblTasksHeading;
    private System.Windows.Forms.Label lblTasksSub;
    private System.Windows.Forms.Panel divTasks;
    private System.Windows.Forms.Panel spacerTasks;
    private System.Windows.Forms.CheckedListBox chkTasks;
    private System.Windows.Forms.Panel margin1;
    private System.Windows.Forms.Panel margin2;
    private System.Windows.Forms.Panel margin3;
    private System.Windows.Forms.Panel margin4;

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
        lblTitle = new Label();
        rightFlow = new FlowLayoutPanel();
        lblToday = new Label();
        btnAddStaff = new Button();
        pnlStatsRow = new Panel();
        gridStats = new TableLayoutPanel();
        margin1 = new Panel();
        pnlStat1 = new Panel();
        lblTotalAssets = new Label();
        lblTotalAssetsSub = new Label();
        lblTotalAssetsTitle = new Label();
        margin2 = new Panel();
        pnlStat2 = new Panel();
        lblInStorage = new Label();
        lblInStorageSub = new Label();
        lblInStorageTitle = new Label();
        margin3 = new Panel();
        pnlStat3 = new Panel();
        lblOpenTickets = new Label();
        lblOpenTicketsSub = new Label();
        lblOpenTicketsTitle = new Label();
        margin4 = new Panel();
        pnlStat4 = new Panel();
        lblEmployees = new Label();
        lblEmployeesSub = new Label();
        lblEmployeesTitle = new Label();
        pnlBody = new Panel();
        pnlBodyContainer = new Panel();
        split = new SplitContainer();
        pnlActivityFeed = new Panel();
        gridActivity = new DataGridView();
        lblNoActivity = new Label();
        spacerActivity = new Panel();
        divActivity = new Panel();
        lblActivitySub = new Label();
        lblActivityHeading = new Label();
        pnlTasks = new Panel();
        chkTasks = new CheckedListBox();
        spacerTasks = new Panel();
        divTasks = new Panel();
        lblTasksSub = new Label();
        lblTasksHeading = new Label();
        pnlHeader.SuspendLayout();
        rightFlow.SuspendLayout();
        pnlStatsRow.SuspendLayout();
        gridStats.SuspendLayout();
        margin1.SuspendLayout();
        pnlStat1.SuspendLayout();
        margin2.SuspendLayout();
        pnlStat2.SuspendLayout();
        margin3.SuspendLayout();
        pnlStat3.SuspendLayout();
        margin4.SuspendLayout();
        pnlStat4.SuspendLayout();
        pnlBody.SuspendLayout();
        pnlBodyContainer.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)split).BeginInit();
        split.Panel1.SuspendLayout();
        split.Panel2.SuspendLayout();
        split.SuspendLayout();
        pnlActivityFeed.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridActivity).BeginInit();
        pnlTasks.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.Transparent;
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(rightFlow);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Padding = new Padding(32, 0, 32, 0);
        pnlHeader.Size = new Size(1365, 72);
        pnlHeader.TabIndex = 2;
        // 
        // lblTitle
        // 
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(0, 86, 179);
        lblTitle.Location = new Point(32, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1075, 72);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Welcome back";
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // rightFlow
        // 
        rightFlow.AutoSize = true;
        rightFlow.Controls.Add(lblToday);
        rightFlow.Controls.Add(btnAddStaff);
        rightFlow.Dock = DockStyle.Right;
        rightFlow.FlowDirection = FlowDirection.RightToLeft;
        rightFlow.Location = new Point(1107, 0);
        rightFlow.Name = "rightFlow";
        rightFlow.Padding = new Padding(0, 20, 0, 0);
        rightFlow.Size = new Size(226, 72);
        rightFlow.TabIndex = 1;
        rightFlow.WrapContents = false;
        // 
        // lblToday
        // 
        lblToday.AutoSize = true;
        lblToday.Font = new Font("Segoe UI", 9F);
        lblToday.ForeColor = Color.FromArgb(120, 130, 148);
        lblToday.Location = new Point(160, 25);
        lblToday.Margin = new Padding(20, 5, 0, 0);
        lblToday.Name = "lblToday";
        lblToday.Size = new Size(66, 20);
        lblToday.TabIndex = 0;
        lblToday.Text = "📅 Date";
        lblToday.TextAlign = ContentAlignment.MiddleRight;
        // 
        // btnAddStaff
        // 
        btnAddStaff.BackColor = Color.FromArgb(0, 86, 179);
        btnAddStaff.Cursor = Cursors.Hand;
        btnAddStaff.FlatAppearance.BorderSize = 0;
        btnAddStaff.FlatStyle = FlatStyle.Flat;
        btnAddStaff.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnAddStaff.ForeColor = Color.White;
        btnAddStaff.Location = new Point(0, 20);
        btnAddStaff.Margin = new Padding(0);
        btnAddStaff.Name = "btnAddStaff";
        btnAddStaff.Size = new Size(140, 32);
        btnAddStaff.TabIndex = 1;
        btnAddStaff.Text = "＋ Add IT Staff";
        btnAddStaff.UseVisualStyleBackColor = false;
        btnAddStaff.Click += btnAddStaff_Click;
        btnAddStaff.MouseEnter += btnAddStaff_MouseEnter;
        btnAddStaff.MouseLeave += btnAddStaff_MouseLeave;
        // 
        // pnlStatsRow
        // 
        pnlStatsRow.BackColor = Color.Transparent;
        pnlStatsRow.Controls.Add(gridStats);
        pnlStatsRow.Dock = DockStyle.Top;
        pnlStatsRow.Location = new Point(0, 72);
        pnlStatsRow.Name = "pnlStatsRow";
        pnlStatsRow.Padding = new Padding(24, 0, 24, 0);
        pnlStatsRow.Size = new Size(1365, 130);
        pnlStatsRow.TabIndex = 1;
        // 
        // gridStats
        // 
        gridStats.BackColor = Color.Transparent;
        gridStats.ColumnCount = 4;
        gridStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        gridStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        gridStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        gridStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        gridStats.Controls.Add(margin1, 0, 0);
        gridStats.Controls.Add(margin2, 1, 0);
        gridStats.Controls.Add(margin3, 2, 0);
        gridStats.Controls.Add(margin4, 3, 0);
        gridStats.Dock = DockStyle.Fill;
        gridStats.Location = new Point(24, 0);
        gridStats.Name = "gridStats";
        gridStats.RowCount = 1;
        gridStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        gridStats.Size = new Size(1317, 130);
        gridStats.TabIndex = 0;
        // 
        // margin1
        // 
        margin1.BackColor = Color.Transparent;
        margin1.Controls.Add(pnlStat1);
        margin1.Dock = DockStyle.Fill;
        margin1.Location = new Point(3, 3);
        margin1.Name = "margin1";
        margin1.Padding = new Padding(6, 4, 6, 4);
        margin1.Size = new Size(323, 124);
        margin1.TabIndex = 0;
        // 
        // pnlStat1
        // 
        pnlStat1.BackColor = Color.White;
        pnlStat1.Controls.Add(lblTotalAssets);
        pnlStat1.Controls.Add(lblTotalAssetsSub);
        pnlStat1.Controls.Add(lblTotalAssetsTitle);
        pnlStat1.Dock = DockStyle.Fill;
        pnlStat1.Location = new Point(6, 4);
        pnlStat1.Name = "pnlStat1";
        pnlStat1.Padding = new Padding(20, 14, 20, 14);
        pnlStat1.Size = new Size(311, 116);
        pnlStat1.TabIndex = 0;
        pnlStat1.Paint += DrawStatCardBorder1;
        // 
        // lblTotalAssets
        // 
        lblTotalAssets.Dock = DockStyle.Fill;
        lblTotalAssets.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
        lblTotalAssets.ForeColor = Color.FromArgb(18, 24, 40);
        lblTotalAssets.Location = new Point(20, 36);
        lblTotalAssets.Name = "lblTotalAssets";
        lblTotalAssets.Size = new Size(271, 48);
        lblTotalAssets.TabIndex = 0;
        lblTotalAssets.Text = "0";
        lblTotalAssets.TextAlign = ContentAlignment.MiddleLeft;
        lblTotalAssets.UseCompatibleTextRendering = true;
        // 
        // lblTotalAssetsSub
        // 
        lblTotalAssetsSub.Dock = DockStyle.Bottom;
        lblTotalAssetsSub.Font = new Font("Segoe UI", 7.5F);
        lblTotalAssetsSub.ForeColor = Color.FromArgb(120, 130, 148);
        lblTotalAssetsSub.Location = new Point(20, 84);
        lblTotalAssetsSub.Name = "lblTotalAssetsSub";
        lblTotalAssetsSub.Size = new Size(271, 18);
        lblTotalAssetsSub.TabIndex = 1;
        lblTotalAssetsSub.Text = "All registered hardware";
        // 
        // lblTotalAssetsTitle
        // 
        lblTotalAssetsTitle.Dock = DockStyle.Top;
        lblTotalAssetsTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        lblTotalAssetsTitle.ForeColor = Color.FromArgb(120, 130, 148);
        lblTotalAssetsTitle.Location = new Point(20, 14);
        lblTotalAssetsTitle.Name = "lblTotalAssetsTitle";
        lblTotalAssetsTitle.Size = new Size(271, 22);
        lblTotalAssetsTitle.TabIndex = 2;
        lblTotalAssetsTitle.Text = "💻 TOTAL ASSETS";
        lblTotalAssetsTitle.TextAlign = ContentAlignment.BottomLeft;
        // 
        // margin2
        // 
        margin2.BackColor = Color.Transparent;
        margin2.Controls.Add(pnlStat2);
        margin2.Dock = DockStyle.Fill;
        margin2.Location = new Point(332, 3);
        margin2.Name = "margin2";
        margin2.Padding = new Padding(6, 4, 6, 4);
        margin2.Size = new Size(323, 124);
        margin2.TabIndex = 1;
        // 
        // pnlStat2
        // 
        pnlStat2.BackColor = Color.White;
        pnlStat2.Controls.Add(lblInStorage);
        pnlStat2.Controls.Add(lblInStorageSub);
        pnlStat2.Controls.Add(lblInStorageTitle);
        pnlStat2.Dock = DockStyle.Fill;
        pnlStat2.Location = new Point(6, 4);
        pnlStat2.Name = "pnlStat2";
        pnlStat2.Padding = new Padding(20, 14, 20, 14);
        pnlStat2.Size = new Size(311, 116);
        pnlStat2.TabIndex = 0;
        pnlStat2.Paint += DrawStatCardBorder2;
        // 
        // lblInStorage
        // 
        lblInStorage.Dock = DockStyle.Fill;
        lblInStorage.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
        lblInStorage.ForeColor = Color.FromArgb(18, 24, 40);
        lblInStorage.Location = new Point(20, 36);
        lblInStorage.Name = "lblInStorage";
        lblInStorage.Size = new Size(271, 48);
        lblInStorage.TabIndex = 0;
        lblInStorage.Text = "0";
        lblInStorage.TextAlign = ContentAlignment.MiddleLeft;
        lblInStorage.UseCompatibleTextRendering = true;
        // 
        // lblInStorageSub
        // 
        lblInStorageSub.Dock = DockStyle.Bottom;
        lblInStorageSub.Font = new Font("Segoe UI", 7.5F);
        lblInStorageSub.ForeColor = Color.FromArgb(120, 130, 148);
        lblInStorageSub.Location = new Point(20, 84);
        lblInStorageSub.Name = "lblInStorageSub";
        lblInStorageSub.Size = new Size(271, 18);
        lblInStorageSub.TabIndex = 1;
        lblInStorageSub.Text = "Ready for deployment";
        // 
        // lblInStorageTitle
        // 
        lblInStorageTitle.Dock = DockStyle.Top;
        lblInStorageTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        lblInStorageTitle.ForeColor = Color.FromArgb(120, 130, 148);
        lblInStorageTitle.Location = new Point(20, 14);
        lblInStorageTitle.Name = "lblInStorageTitle";
        lblInStorageTitle.Size = new Size(271, 22);
        lblInStorageTitle.TabIndex = 2;
        lblInStorageTitle.Text = "📦 HARDWARE IN STORAGE";
        lblInStorageTitle.TextAlign = ContentAlignment.BottomLeft;
        // 
        // margin3
        // 
        margin3.BackColor = Color.Transparent;
        margin3.Controls.Add(pnlStat3);
        margin3.Dock = DockStyle.Fill;
        margin3.Location = new Point(661, 3);
        margin3.Name = "margin3";
        margin3.Padding = new Padding(6, 4, 6, 4);
        margin3.Size = new Size(323, 124);
        margin3.TabIndex = 2;
        // 
        // pnlStat3
        // 
        pnlStat3.BackColor = Color.White;
        pnlStat3.Controls.Add(lblOpenTickets);
        pnlStat3.Controls.Add(lblOpenTicketsSub);
        pnlStat3.Controls.Add(lblOpenTicketsTitle);
        pnlStat3.Dock = DockStyle.Fill;
        pnlStat3.Location = new Point(6, 4);
        pnlStat3.Name = "pnlStat3";
        pnlStat3.Padding = new Padding(20, 14, 20, 14);
        pnlStat3.Size = new Size(311, 116);
        pnlStat3.TabIndex = 0;
        pnlStat3.Paint += DrawStatCardBorder3;
        // 
        // lblOpenTickets
        // 
        lblOpenTickets.Dock = DockStyle.Fill;
        lblOpenTickets.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
        lblOpenTickets.ForeColor = Color.FromArgb(18, 24, 40);
        lblOpenTickets.Location = new Point(20, 36);
        lblOpenTickets.Name = "lblOpenTickets";
        lblOpenTickets.Size = new Size(271, 48);
        lblOpenTickets.TabIndex = 0;
        lblOpenTickets.Text = "0";
        lblOpenTickets.TextAlign = ContentAlignment.MiddleLeft;
        lblOpenTickets.UseCompatibleTextRendering = true;
        // 
        // lblOpenTicketsSub
        // 
        lblOpenTicketsSub.Dock = DockStyle.Bottom;
        lblOpenTicketsSub.Font = new Font("Segoe UI", 7.5F);
        lblOpenTicketsSub.ForeColor = Color.FromArgb(120, 130, 148);
        lblOpenTicketsSub.Location = new Point(20, 84);
        lblOpenTicketsSub.Name = "lblOpenTicketsSub";
        lblOpenTicketsSub.Size = new Size(271, 18);
        lblOpenTicketsSub.TabIndex = 1;
        lblOpenTicketsSub.Text = "Awaiting resolution";
        // 
        // lblOpenTicketsTitle
        // 
        lblOpenTicketsTitle.Dock = DockStyle.Top;
        lblOpenTicketsTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        lblOpenTicketsTitle.ForeColor = Color.FromArgb(120, 130, 148);
        lblOpenTicketsTitle.Location = new Point(20, 14);
        lblOpenTicketsTitle.Name = "lblOpenTicketsTitle";
        lblOpenTicketsTitle.Size = new Size(271, 22);
        lblOpenTicketsTitle.TabIndex = 2;
        lblOpenTicketsTitle.Text = "⚠️ OPEN TICKETS";
        lblOpenTicketsTitle.TextAlign = ContentAlignment.BottomLeft;
        // 
        // margin4
        // 
        margin4.BackColor = Color.Transparent;
        margin4.Controls.Add(pnlStat4);
        margin4.Dock = DockStyle.Fill;
        margin4.Location = new Point(990, 3);
        margin4.Name = "margin4";
        margin4.Padding = new Padding(6, 4, 6, 4);
        margin4.Size = new Size(324, 124);
        margin4.TabIndex = 3;
        // 
        // pnlStat4
        // 
        pnlStat4.BackColor = Color.White;
        pnlStat4.Controls.Add(lblEmployees);
        pnlStat4.Controls.Add(lblEmployeesSub);
        pnlStat4.Controls.Add(lblEmployeesTitle);
        pnlStat4.Dock = DockStyle.Fill;
        pnlStat4.Location = new Point(6, 4);
        pnlStat4.Name = "pnlStat4";
        pnlStat4.Padding = new Padding(20, 14, 20, 14);
        pnlStat4.Size = new Size(312, 116);
        pnlStat4.TabIndex = 0;
        pnlStat4.Paint += DrawStatCardBorder4;
        // 
        // lblEmployees
        // 
        lblEmployees.Dock = DockStyle.Fill;
        lblEmployees.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
        lblEmployees.ForeColor = Color.FromArgb(18, 24, 40);
        lblEmployees.Location = new Point(20, 36);
        lblEmployees.Name = "lblEmployees";
        lblEmployees.Size = new Size(272, 48);
        lblEmployees.TabIndex = 0;
        lblEmployees.Text = "0";
        lblEmployees.TextAlign = ContentAlignment.MiddleLeft;
        lblEmployees.UseCompatibleTextRendering = true;
        // 
        // lblEmployeesSub
        // 
        lblEmployeesSub.Dock = DockStyle.Bottom;
        lblEmployeesSub.Font = new Font("Segoe UI", 7.5F);
        lblEmployeesSub.ForeColor = Color.FromArgb(120, 130, 148);
        lblEmployeesSub.Location = new Point(20, 84);
        lblEmployeesSub.Name = "lblEmployeesSub";
        lblEmployeesSub.Size = new Size(272, 18);
        lblEmployeesSub.TabIndex = 1;
        lblEmployeesSub.Text = "Total roster count";
        // 
        // lblEmployeesTitle
        // 
        lblEmployeesTitle.Dock = DockStyle.Top;
        lblEmployeesTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
        lblEmployeesTitle.ForeColor = Color.FromArgb(120, 130, 148);
        lblEmployeesTitle.Location = new Point(20, 14);
        lblEmployeesTitle.Name = "lblEmployeesTitle";
        lblEmployeesTitle.Size = new Size(272, 22);
        lblEmployeesTitle.TabIndex = 2;
        lblEmployeesTitle.Text = "👥 ACTIVE EMPLOYEES";
        lblEmployeesTitle.TextAlign = ContentAlignment.BottomLeft;
        // 
        // pnlBody
        // 
        pnlBody.BackColor = Color.FromArgb(244, 247, 246);
        pnlBody.Controls.Add(pnlBodyContainer);
        pnlBody.Dock = DockStyle.Fill;
        pnlBody.Location = new Point(0, 202);
        pnlBody.Name = "pnlBody";
        pnlBody.Size = new Size(1365, 290);
        pnlBody.TabIndex = 0;
        // 
        // pnlBodyContainer
        // 
        pnlBodyContainer.BackColor = Color.FromArgb(244, 247, 246);
        pnlBodyContainer.Controls.Add(split);
        pnlBodyContainer.Dock = DockStyle.Fill;
        pnlBodyContainer.Location = new Point(0, 0);
        pnlBodyContainer.Name = "pnlBodyContainer";
        pnlBodyContainer.Padding = new Padding(24, 12, 24, 24);
        pnlBodyContainer.Size = new Size(1365, 290);
        pnlBodyContainer.TabIndex = 0;
        // 
        // split
        // 
        split.BackColor = Color.FromArgb(244, 247, 246);
        split.Dock = DockStyle.Fill;
        split.Location = new Point(24, 12);
        split.Name = "split";
        // 
        // split.Panel1
        // 
        split.Panel1.BackColor = Color.FromArgb(244, 247, 246);
        split.Panel1.Controls.Add(pnlActivityFeed);
        split.Panel1.Padding = new Padding(0, 0, 6, 0);
        // 
        // split.Panel2
        // 
        split.Panel2.BackColor = Color.FromArgb(244, 247, 246);
        split.Panel2.Controls.Add(pnlTasks);
        split.Panel2.Padding = new Padding(6, 0, 0, 0);
        split.Size = new Size(1317, 254);
        split.SplitterDistance = 439;
        split.SplitterWidth = 8;
        split.TabIndex = 0;
        split.HandleCreated += split_HandleCreated;
        // 
        // pnlActivityFeed
        // 
        pnlActivityFeed.BackColor = Color.White;
        pnlActivityFeed.Controls.Add(gridActivity);
        pnlActivityFeed.Controls.Add(lblNoActivity);
        pnlActivityFeed.Controls.Add(spacerActivity);
        pnlActivityFeed.Controls.Add(divActivity);
        pnlActivityFeed.Controls.Add(lblActivitySub);
        pnlActivityFeed.Controls.Add(lblActivityHeading);
        pnlActivityFeed.Dock = DockStyle.Fill;
        pnlActivityFeed.Location = new Point(0, 0);
        pnlActivityFeed.Name = "pnlActivityFeed";
        pnlActivityFeed.Padding = new Padding(24, 20, 24, 24);
        pnlActivityFeed.Size = new Size(433, 254);
        pnlActivityFeed.TabIndex = 0;
        pnlActivityFeed.Paint += DrawCardBorder;
        // 
        // gridActivity
        // 
        gridActivity.ColumnHeadersHeight = 29;
        gridActivity.Dock = DockStyle.Fill;
        gridActivity.Location = new Point(24, 91);
        gridActivity.Name = "gridActivity";
        gridActivity.RowHeadersWidth = 51;
        gridActivity.Size = new Size(385, 139);
        gridActivity.TabIndex = 0;
        // 
        // lblNoActivity
        // 
        lblNoActivity.Dock = DockStyle.Fill;
        lblNoActivity.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblNoActivity.ForeColor = Color.FromArgb(120, 130, 148);
        lblNoActivity.Location = new Point(24, 91);
        lblNoActivity.Name = "lblNoActivity";
        lblNoActivity.Size = new Size(385, 139);
        lblNoActivity.TabIndex = 1;
        lblNoActivity.Text = "No urgent tickets pending.";
        lblNoActivity.TextAlign = ContentAlignment.MiddleCenter;
        lblNoActivity.Visible = false;
        // 
        // spacerActivity
        // 
        spacerActivity.BackColor = Color.Transparent;
        spacerActivity.Dock = DockStyle.Top;
        spacerActivity.Location = new Point(24, 75);
        spacerActivity.Name = "spacerActivity";
        spacerActivity.Size = new Size(385, 16);
        spacerActivity.TabIndex = 2;
        // 
        // divActivity
        // 
        divActivity.BackColor = Color.FromArgb(228, 232, 235);
        divActivity.Dock = DockStyle.Top;
        divActivity.Location = new Point(24, 74);
        divActivity.Margin = new Padding(0, 8, 0, 8);
        divActivity.Name = "divActivity";
        divActivity.Size = new Size(385, 1);
        divActivity.TabIndex = 3;
        // 
        // lblActivitySub
        // 
        lblActivitySub.Dock = DockStyle.Top;
        lblActivitySub.Font = new Font("Segoe UI", 9F);
        lblActivitySub.ForeColor = Color.FromArgb(120, 130, 148);
        lblActivitySub.Location = new Point(24, 52);
        lblActivitySub.Name = "lblActivitySub";
        lblActivitySub.Padding = new Padding(2, 0, 0, 0);
        lblActivitySub.Size = new Size(385, 22);
        lblActivitySub.TabIndex = 4;
        lblActivitySub.Text = "High and Critical priority tickets";
        // 
        // lblActivityHeading
        // 
        lblActivityHeading.Dock = DockStyle.Top;
        lblActivityHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblActivityHeading.ForeColor = Color.FromArgb(22, 32, 56);
        lblActivityHeading.Location = new Point(24, 20);
        lblActivityHeading.Name = "lblActivityHeading";
        lblActivityHeading.Size = new Size(385, 32);
        lblActivityHeading.TabIndex = 5;
        lblActivityHeading.Text = "Urgent Tickets";
        lblActivityHeading.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlTasks
        // 
        pnlTasks.BackColor = Color.White;
        pnlTasks.Controls.Add(chkTasks);
        pnlTasks.Controls.Add(spacerTasks);
        pnlTasks.Controls.Add(divTasks);
        pnlTasks.Controls.Add(lblTasksSub);
        pnlTasks.Controls.Add(lblTasksHeading);
        pnlTasks.Dock = DockStyle.Fill;
        pnlTasks.Location = new Point(6, 0);
        pnlTasks.Name = "pnlTasks";
        pnlTasks.Padding = new Padding(24, 20, 24, 24);
        pnlTasks.Size = new Size(864, 254);
        pnlTasks.TabIndex = 0;
        pnlTasks.Paint += DrawCardBorder;
        // 
        // chkTasks
        // 
        chkTasks.BackColor = Color.White;
        chkTasks.BorderStyle = BorderStyle.None;
        chkTasks.CheckOnClick = true;
        chkTasks.Dock = DockStyle.Fill;
        chkTasks.Font = new Font("Segoe UI", 10F);
        chkTasks.ForeColor = Color.FromArgb(22, 32, 56);
        chkTasks.Location = new Point(24, 87);
        chkTasks.Name = "chkTasks";
        chkTasks.Size = new Size(816, 143);
        chkTasks.TabIndex = 0;
        // 
        // spacerTasks
        // 
        spacerTasks.BackColor = Color.Transparent;
        spacerTasks.Dock = DockStyle.Top;
        spacerTasks.Location = new Point(24, 75);
        spacerTasks.Name = "spacerTasks";
        spacerTasks.Size = new Size(816, 12);
        spacerTasks.TabIndex = 1;
        // 
        // divTasks
        // 
        divTasks.BackColor = Color.FromArgb(228, 232, 235);
        divTasks.Dock = DockStyle.Top;
        divTasks.Location = new Point(24, 74);
        divTasks.Margin = new Padding(0, 8, 0, 8);
        divTasks.Name = "divTasks";
        divTasks.Size = new Size(816, 1);
        divTasks.TabIndex = 2;
        // 
        // lblTasksSub
        // 
        lblTasksSub.Dock = DockStyle.Top;
        lblTasksSub.Font = new Font("Segoe UI", 9F);
        lblTasksSub.ForeColor = Color.FromArgb(120, 130, 148);
        lblTasksSub.Location = new Point(24, 52);
        lblTasksSub.Name = "lblTasksSub";
        lblTasksSub.Padding = new Padding(2, 0, 0, 0);
        lblTasksSub.Size = new Size(816, 22);
        lblTasksSub.TabIndex = 3;
        lblTasksSub.Text = "System-generated action items";
        // 
        // lblTasksHeading
        // 
        lblTasksHeading.Dock = DockStyle.Top;
        lblTasksHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTasksHeading.ForeColor = Color.FromArgb(22, 32, 56);
        lblTasksHeading.Location = new Point(24, 20);
        lblTasksHeading.Name = "lblTasksHeading";
        lblTasksHeading.Size = new Size(816, 32);
        lblTasksHeading.TabIndex = 4;
        lblTasksHeading.Text = "Daily Tasks";
        lblTasksHeading.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // DashboardUserControl
        // 
        AutoScroll = true;
        BackColor = Color.FromArgb(244, 247, 246);
        Controls.Add(pnlBody);
        Controls.Add(pnlStatsRow);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 9.5F);
        Name = "DashboardUserControl";
        Size = new Size(1365, 492);
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        rightFlow.ResumeLayout(false);
        rightFlow.PerformLayout();
        pnlStatsRow.ResumeLayout(false);
        gridStats.ResumeLayout(false);
        margin1.ResumeLayout(false);
        pnlStat1.ResumeLayout(false);
        margin2.ResumeLayout(false);
        pnlStat2.ResumeLayout(false);
        margin3.ResumeLayout(false);
        pnlStat3.ResumeLayout(false);
        margin4.ResumeLayout(false);
        pnlStat4.ResumeLayout(false);
        pnlBody.ResumeLayout(false);
        pnlBodyContainer.ResumeLayout(false);
        split.Panel1.ResumeLayout(false);
        split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)split).EndInit();
        split.ResumeLayout(false);
        pnlActivityFeed.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridActivity).EndInit();
        pnlTasks.ResumeLayout(false);
        ResumeLayout(false);
    }
}
