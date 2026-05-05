namespace ITAssetTicketingManager.Forms;

partial class InventoryUserControl
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel pnlRightContainer;
    private System.Windows.Forms.FlowLayoutPanel flow;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnExport;
    private System.Windows.Forms.Button btnFilters;
    private System.Windows.Forms.Panel searchPanel;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.Panel pnlGridWrapper;
    private System.Windows.Forms.Panel card;
    private System.Windows.Forms.Panel strip;
    private System.Windows.Forms.Label lblAssets;
    private System.Windows.Forms.Label lblRecordCount;
    private System.Windows.Forms.DataGridView gridInventory;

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
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.pnlRightContainer = new System.Windows.Forms.Panel();
        this.flow = new System.Windows.Forms.FlowLayoutPanel();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnExport = new System.Windows.Forms.Button();
        this.btnFilters = new System.Windows.Forms.Button();
        this.searchPanel = new System.Windows.Forms.Panel();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.pnlGridWrapper = new System.Windows.Forms.Panel();
        this.card = new System.Windows.Forms.Panel();
        this.strip = new System.Windows.Forms.Panel();
        this.lblAssets = new System.Windows.Forms.Label();
        this.lblRecordCount = new System.Windows.Forms.Label();
        this.gridInventory = new System.Windows.Forms.DataGridView();

        this.pnlHeader.SuspendLayout();
        this.pnlRightContainer.SuspendLayout();
        this.flow.SuspendLayout();
        this.searchPanel.SuspendLayout();
        this.pnlGridWrapper.SuspendLayout();
        this.card.SuspendLayout();
        this.strip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridInventory)).BeginInit();
        this.SuspendLayout();

        // 
        // pnlHeader
        // 
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Height = 70;
        this.pnlHeader.BackColor = System.Drawing.Color.White;
        this.pnlHeader.Padding = new System.Windows.Forms.Padding(28, 0, 20, 0);
        this.pnlHeader.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlHeader_Paint);
        this.pnlHeader.Controls.Add(this.pnlRightContainer);
        this.pnlHeader.Controls.Add(this.lblTitle);

        // 
        // lblTitle
        // 
        this.lblTitle.Text = "Hardware Inventory";
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.lblTitle.AutoSize = false;
        this.lblTitle.Dock = System.Windows.Forms.DockStyle.Left;
        this.lblTitle.Width = 320;
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // pnlRightContainer
        // 
        this.pnlRightContainer.Dock = System.Windows.Forms.DockStyle.Right;
        this.pnlRightContainer.Width = 560;
        this.pnlRightContainer.BackColor = System.Drawing.Color.White;
        this.pnlRightContainer.Controls.Add(this.flow);

        // 
        // flow
        // 
        this.flow.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flow.WrapContents = false;
        this.flow.BackColor = System.Drawing.Color.Transparent;
        this.flow.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
        this.flow.Controls.Add(this.btnAdd);
        this.flow.Controls.Add(this.btnExport);
        this.flow.Controls.Add(this.btnFilters);
        this.flow.Controls.Add(this.searchPanel);

        // 
        // btnAdd
        // 
        this.btnAdd.Text = "＋  Add New Equipment";
        this.btnAdd.Name = "BtnAddNewEquipment";
        this.btnAdd.Width = 185;
        this.btnAdd.Height = 36;
        this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnAdd.ForeColor = System.Drawing.Color.White;
        this.btnAdd.BackColor = System.Drawing.Color.FromArgb(0, 86, 179);
        this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAdd.FlatAppearance.BorderSize = 0;
        this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAdd.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
        this.btnAdd.MouseEnter += new System.EventHandler(this.btnAdd_MouseEnter);
        this.btnAdd.MouseLeave += new System.EventHandler(this.btnAdd_MouseLeave);

        // 
        // btnExport
        // 
        this.btnExport.Text = "⬇  Export CSV";
        this.btnExport.Name = "BtnExportCSV";
        this.btnExport.Width = 130;
        this.btnExport.Height = 36;
        this.btnExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnExport.ForeColor = System.Drawing.Color.White;
        this.btnExport.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
        this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnExport.FlatAppearance.BorderSize = 0;
        this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnExport.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
        this.btnExport.Click += new System.EventHandler(this.btnExport_Click);

        // 
        // btnFilters
        // 
        this.btnFilters.Text = "⚙  Filters";
        this.btnFilters.Name = "BtnFilters";
        this.btnFilters.Width = 100;
        this.btnFilters.Height = 36;
        this.btnFilters.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.btnFilters.ForeColor = System.Drawing.Color.FromArgb(0, 86, 179);
        this.btnFilters.BackColor = System.Drawing.Color.FromArgb(240, 244, 250);
        this.btnFilters.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnFilters.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(228, 232, 235);
        this.btnFilters.FlatAppearance.BorderSize = 1;
        this.btnFilters.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnFilters.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
        this.btnFilters.MouseEnter += new System.EventHandler(this.btnFilters_MouseEnter);
        this.btnFilters.MouseLeave += new System.EventHandler(this.btnFilters_MouseLeave);

        // 
        // searchPanel
        // 
        this.searchPanel.Width = 240;
        this.searchPanel.Height = 36;
        this.searchPanel.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.searchPanel.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
        this.searchPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.searchPanel_Paint);
        this.searchPanel.Controls.Add(this.txtSearch);

        // 
        // txtSearch
        // 
        this.txtSearch.Name = "TxtSearchInventory";
        this.txtSearch.PlaceholderText = "Search by ID, name...";
        this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.txtSearch.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.txtSearch.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

        // 
        // pnlGridWrapper
        // 
        this.pnlGridWrapper.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlGridWrapper.BackColor = System.Drawing.Color.FromArgb(244, 247, 246);
        this.pnlGridWrapper.Padding = new System.Windows.Forms.Padding(24, 16, 24, 24);
        this.pnlGridWrapper.Controls.Add(this.card);

        // 
        // card
        // 
        this.card.Dock = System.Windows.Forms.DockStyle.Fill;
        this.card.BackColor = System.Drawing.Color.White;
        this.card.Paint += new System.Windows.Forms.PaintEventHandler(this.card_Paint);
        this.card.Controls.Add(this.gridInventory);
        this.card.Controls.Add(this.strip);

        // 
        // strip
        // 
        this.strip.Dock = System.Windows.Forms.DockStyle.Top;
        this.strip.Height = 42;
        this.strip.BackColor = System.Drawing.Color.White;
        this.strip.Padding = new System.Windows.Forms.Padding(16, 0, 16, 0);
        this.strip.Paint += new System.Windows.Forms.PaintEventHandler(this.strip_Paint);
        this.strip.Controls.Add(this.lblRecordCount);
        this.strip.Controls.Add(this.lblAssets);

        // 
        // lblAssets
        // 
        this.lblAssets.Text = "ALL ASSETS";
        this.lblAssets.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblAssets.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblAssets.AutoSize = false;
        this.lblAssets.Dock = System.Windows.Forms.DockStyle.Left;
        this.lblAssets.Width = 120;
        this.lblAssets.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

        // 
        // lblRecordCount
        // 
        this.lblRecordCount.Text = "0 records";
        this.lblRecordCount.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblRecordCount.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblRecordCount.AutoSize = false;
        this.lblRecordCount.Dock = System.Windows.Forms.DockStyle.Right;
        this.lblRecordCount.Width = 100;
        this.lblRecordCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

        // 
        // gridInventory
        // 
        this.gridInventory.Dock = System.Windows.Forms.DockStyle.Fill;

        // 
        // InventoryUserControl
        // 
        this.Dock = System.Windows.Forms.DockStyle.Fill;
        this.BackColor = System.Drawing.Color.FromArgb(244, 247, 246);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        
        this.Controls.Add(this.pnlGridWrapper);
        this.Controls.Add(this.pnlHeader);

        this.pnlHeader.ResumeLayout(false);
        this.pnlRightContainer.ResumeLayout(false);
        this.flow.ResumeLayout(false);
        this.searchPanel.ResumeLayout(false);
        this.searchPanel.PerformLayout();
        this.pnlGridWrapper.ResumeLayout(false);
        this.card.ResumeLayout(false);
        this.strip.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridInventory)).EndInit();
        this.ResumeLayout(false);
    }
}
