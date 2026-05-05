namespace ITAssetTicketingManager.Forms;

partial class TicketEntryUserControl
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TextBox txtTitle;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.ComboBox cmbPriority;
    private System.Windows.Forms.Label lblPriority;
    private System.Windows.Forms.RichTextBox rtbDescription;
    private System.Windows.Forms.Button btnSubmit;
    private System.Windows.Forms.FlowLayoutPanel flpSOPs;
    private System.Windows.Forms.SplitContainer split;
    private System.Windows.Forms.Panel cardLeft;
    private System.Windows.Forms.Label lblHeaderLeft;
    private System.Windows.Forms.Panel dividerLeft;
    private System.Windows.Forms.Panel contentLeft;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.Label lblDescription;
    private System.Windows.Forms.Panel rtbWrapper;
    private System.Windows.Forms.Panel bottomWrapper;
    private System.Windows.Forms.Panel cardRight;
    private System.Windows.Forms.Label lblHeaderRight;
    private System.Windows.Forms.Panel dividerRight;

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
        this.txtTitle = new System.Windows.Forms.TextBox();
        this.cmbCategory = new System.Windows.Forms.ComboBox();
        this.cmbPriority = new System.Windows.Forms.ComboBox();
        this.lblPriority = new System.Windows.Forms.Label();
        this.rtbDescription = new System.Windows.Forms.RichTextBox();
        this.btnSubmit = new System.Windows.Forms.Button();
        this.flpSOPs = new System.Windows.Forms.FlowLayoutPanel();
        this.split = new System.Windows.Forms.SplitContainer();
        
        this.cardLeft = new System.Windows.Forms.Panel();
        this.lblHeaderLeft = new System.Windows.Forms.Label();
        this.dividerLeft = new System.Windows.Forms.Panel();
        this.contentLeft = new System.Windows.Forms.Panel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblCategory = new System.Windows.Forms.Label();
        this.lblDescription = new System.Windows.Forms.Label();
        this.rtbWrapper = new System.Windows.Forms.Panel();
        this.bottomWrapper = new System.Windows.Forms.Panel();
        
        this.cardRight = new System.Windows.Forms.Panel();
        this.lblHeaderRight = new System.Windows.Forms.Label();
        this.dividerRight = new System.Windows.Forms.Panel();

        ((System.ComponentModel.ISupportInitialize)(this.split)).BeginInit();
        this.split.Panel1.SuspendLayout();
        this.split.Panel2.SuspendLayout();
        this.split.SuspendLayout();
        
        this.cardLeft.SuspendLayout();
        this.contentLeft.SuspendLayout();
        this.rtbWrapper.SuspendLayout();
        this.bottomWrapper.SuspendLayout();
        
        this.cardRight.SuspendLayout();
        this.SuspendLayout();

        // 
        // split
        // 
        this.split.Dock = System.Windows.Forms.DockStyle.Fill;
        this.split.Orientation = System.Windows.Forms.Orientation.Vertical;
        this.split.SplitterWidth = 8;
        this.split.BackColor = System.Drawing.Color.FromArgb(244, 247, 246);
        this.split.IsSplitterFixed = false;
        this.split.HandleCreated += new System.EventHandler(this.split_HandleCreated);
        
        this.split.Panel1.BackColor = System.Drawing.Color.FromArgb(244, 247, 246);
        this.split.Panel2.BackColor = System.Drawing.Color.FromArgb(244, 247, 246);
        this.split.Panel1.Padding = new System.Windows.Forms.Padding(32, 32, 16, 32);
        this.split.Panel2.Padding = new System.Windows.Forms.Padding(16, 32, 32, 32);
        
        this.split.Panel1.Controls.Add(this.cardLeft);
        this.split.Panel2.Controls.Add(this.cardRight);

        // 
        // cardLeft
        // 
        this.cardLeft.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardLeft.BackColor = System.Drawing.Color.White;
        this.cardLeft.Padding = new System.Windows.Forms.Padding(32);
        this.cardLeft.Paint += new System.Windows.Forms.PaintEventHandler(this.DrawCardBorder);
        this.cardLeft.Controls.Add(this.contentLeft);
        this.cardLeft.Controls.Add(this.dividerLeft);
        this.cardLeft.Controls.Add(this.lblHeaderLeft);
        this.cardLeft.Controls.Add(this.bottomWrapper);

        // 
        // lblHeaderLeft
        // 
        this.lblHeaderLeft.Text = "Create Support Ticket";
        this.lblHeaderLeft.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblHeaderLeft.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.lblHeaderLeft.AutoSize = false;
        this.lblHeaderLeft.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblHeaderLeft.Height = 50;
        this.lblHeaderLeft.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

        // 
        // dividerLeft
        // 
        this.dividerLeft.Dock = System.Windows.Forms.DockStyle.Top;
        this.dividerLeft.Height = 24;
        this.dividerLeft.BackColor = System.Drawing.Color.Transparent;

        // 
        // contentLeft
        // 
        this.contentLeft.Dock = System.Windows.Forms.DockStyle.Fill;
        this.contentLeft.BackColor = System.Drawing.Color.Transparent;
        this.contentLeft.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
        this.contentLeft.Controls.Add(this.lblTitle);
        this.contentLeft.Controls.Add(this.txtTitle);
        this.contentLeft.Controls.Add(this.lblCategory);
        this.contentLeft.Controls.Add(this.cmbCategory);
        this.contentLeft.Controls.Add(this.lblPriority);
        this.contentLeft.Controls.Add(this.cmbPriority);
        this.contentLeft.Controls.Add(this.lblDescription);
        this.contentLeft.Controls.Add(this.rtbWrapper);

        // 
        // lblTitle
        // 
        this.lblTitle.Text = "Ticket Title";
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblTitle.AutoSize = true;
        this.lblTitle.Location = new System.Drawing.Point(0, 0);

        // 
        // txtTitle
        // 
        this.txtTitle.Location = new System.Drawing.Point(0, 24);
        this.txtTitle.Size = new System.Drawing.Size(500, 34);
        this.txtTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtTitle.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtTitle.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.txtTitle.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);

        // 
        // lblCategory
        // 
        this.lblCategory.Text = "Category";
        this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblCategory.AutoSize = true;
        this.lblCategory.Location = new System.Drawing.Point(0, 80);

        // 
        // cmbCategory
        // 
        this.cmbCategory.Location = new System.Drawing.Point(0, 104);
        this.cmbCategory.Size = new System.Drawing.Size(240, 34);
        this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbCategory.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

        // 
        // lblPriority
        // 
        this.lblPriority.Text = "Priority";
        this.lblPriority.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblPriority.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblPriority.AutoSize = true;
        this.lblPriority.Location = new System.Drawing.Point(260, 80);

        // 
        // cmbPriority
        // 
        this.cmbPriority.Location = new System.Drawing.Point(260, 104);
        this.cmbPriority.Size = new System.Drawing.Size(240, 34);
        this.cmbPriority.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbPriority.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbPriority.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.cmbPriority.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

        // 
        // lblDescription
        // 
        this.lblDescription.Text = "Description";
        this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblDescription.AutoSize = true;
        this.lblDescription.Location = new System.Drawing.Point(0, 160);

        // 
        // rtbWrapper
        // 
        this.rtbWrapper.Location = new System.Drawing.Point(0, 184);
        this.rtbWrapper.Size = new System.Drawing.Size(500, 200);
        this.rtbWrapper.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Bottom;
        this.rtbWrapper.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.rtbWrapper.Padding = new System.Windows.Forms.Padding(8);
        this.rtbWrapper.Paint += new System.Windows.Forms.PaintEventHandler(this.DrawCardBorder);
        this.rtbWrapper.Controls.Add(this.rtbDescription);

        // 
        // rtbDescription
        // 
        this.rtbDescription.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rtbDescription.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.rtbDescription.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.rtbDescription.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);

        // 
        // bottomWrapper
        // 
        this.bottomWrapper.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.bottomWrapper.Height = 66;
        this.bottomWrapper.BackColor = System.Drawing.Color.Transparent;
        this.bottomWrapper.Padding = new System.Windows.Forms.Padding(0, 24, 0, 0);
        this.bottomWrapper.Controls.Add(this.btnSubmit);

        // 
        // btnSubmit
        // 
        this.btnSubmit.Text = "Submit Ticket";
        this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSubmit.ForeColor = System.Drawing.Color.White;
        this.btnSubmit.BackColor = System.Drawing.Color.FromArgb(0, 86, 179);
        this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSubmit.FlatAppearance.BorderSize = 0;
        this.btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSubmit.Size = new System.Drawing.Size(160, 42);
        this.btnSubmit.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.btnSubmit.Margin = new System.Windows.Forms.Padding(0, 24, 0, 0);
        this.btnSubmit.Click += new System.EventHandler(this.OnSubmitClicked);
        this.btnSubmit.MouseEnter += new System.EventHandler(this.btnSubmit_MouseEnter);
        this.btnSubmit.MouseLeave += new System.EventHandler(this.btnSubmit_MouseLeave);

        // 
        // cardRight
        // 
        this.cardRight.Dock = System.Windows.Forms.DockStyle.Fill;
        this.cardRight.BackColor = System.Drawing.Color.White;
        this.cardRight.Padding = new System.Windows.Forms.Padding(24);
        this.cardRight.Paint += new System.Windows.Forms.PaintEventHandler(this.DrawCardBorder);
        this.cardRight.Controls.Add(this.flpSOPs);
        this.cardRight.Controls.Add(this.dividerRight);
        this.cardRight.Controls.Add(this.lblHeaderRight);

        // 
        // lblHeaderRight
        // 
        this.lblHeaderRight.Text = "Suggested Knowledge Base Articles";
        this.lblHeaderRight.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblHeaderRight.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.lblHeaderRight.AutoSize = false;
        this.lblHeaderRight.Dock = System.Windows.Forms.DockStyle.Top;
        this.lblHeaderRight.Height = 40;
        this.lblHeaderRight.TextAlign = System.Drawing.ContentAlignment.BottomLeft;

        // 
        // dividerRight
        // 
        this.dividerRight.Dock = System.Windows.Forms.DockStyle.Top;
        this.dividerRight.Height = 16;
        this.dividerRight.BackColor = System.Drawing.Color.Transparent;

        // 
        // flpSOPs
        // 
        this.flpSOPs.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpSOPs.AutoScroll = true;
        this.flpSOPs.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.flpSOPs.WrapContents = false;
        this.flpSOPs.BackColor = System.Drawing.Color.Transparent;

        // 
        // TicketEntryUserControl
        // 
        this.Dock = System.Windows.Forms.DockStyle.Fill;
        this.BackColor = System.Drawing.Color.FromArgb(244, 247, 246);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        
        this.Controls.Add(this.split);

        this.split.Panel1.ResumeLayout(false);
        this.split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.split)).EndInit();
        this.split.ResumeLayout(false);

        this.cardLeft.ResumeLayout(false);
        this.contentLeft.ResumeLayout(false);
        this.contentLeft.PerformLayout();
        this.rtbWrapper.ResumeLayout(false);
        this.bottomWrapper.ResumeLayout(false);
        
        this.cardRight.ResumeLayout(false);

        this.ResumeLayout(false);
    }
}
