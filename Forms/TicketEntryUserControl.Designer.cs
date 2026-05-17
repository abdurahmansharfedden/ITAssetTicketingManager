namespace ITAssetTicketingManager.Forms;

partial class TicketEntryUserControl
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.TextBox txtTitle;
    private System.Windows.Forms.ComboBox cmbRequester;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.ComboBox cmbPriority;
    private System.Windows.Forms.Label lblRequester;
    private System.Windows.Forms.Label lblPriority;
    private System.Windows.Forms.Label lblExpectedTime;
    private System.Windows.Forms.NumericUpDown numExpectedDays;
    private System.Windows.Forms.Label lblExpectedDays;
    private System.Windows.Forms.NumericUpDown numExpectedHours;
    private System.Windows.Forms.Label lblExpectedHours;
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
        txtTitle = new TextBox();
        cmbRequester = new ComboBox();
        lblRequester = new Label();
        cmbCategory = new ComboBox();
        cmbPriority = new ComboBox();
        lblPriority = new Label();
        lblExpectedTime = new Label();
        numExpectedDays = new NumericUpDown();
        lblExpectedDays = new Label();
        numExpectedHours = new NumericUpDown();
        lblExpectedHours = new Label();
        rtbDescription = new RichTextBox();
        btnSubmit = new Button();
        flpSOPs = new FlowLayoutPanel();
        split = new SplitContainer();
        cardLeft = new Panel();
        contentLeft = new Panel();
        lblTitle = new Label();
        lblCategory = new Label();
        lblDescription = new Label();
        rtbWrapper = new Panel();
        dividerLeft = new Panel();
        lblHeaderLeft = new Label();
        bottomWrapper = new Panel();
        cardRight = new Panel();
        dividerRight = new Panel();
        lblHeaderRight = new Label();
        ((System.ComponentModel.ISupportInitialize)numExpectedDays).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numExpectedHours).BeginInit();
        ((System.ComponentModel.ISupportInitialize)split).BeginInit();
        split.Panel1.SuspendLayout();
        split.Panel2.SuspendLayout();
        split.SuspendLayout();
        cardLeft.SuspendLayout();
        contentLeft.SuspendLayout();
        rtbWrapper.SuspendLayout();
        bottomWrapper.SuspendLayout();
        cardRight.SuspendLayout();
        SuspendLayout();
        // 
        // txtTitle
        // 
        txtTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtTitle.BackColor = Color.FromArgb(248, 249, 251);
        txtTitle.BorderStyle = BorderStyle.FixedSingle;
        txtTitle.Font = new Font("Segoe UI", 10.5F);
        txtTitle.ForeColor = Color.FromArgb(22, 32, 56);
        txtTitle.Location = new Point(0, 24);
        txtTitle.Name = "txtTitle";
        txtTitle.Size = new Size(312, 31);
        txtTitle.TabIndex = 1;
        // 
        // lblRequester
        // 
        lblRequester.AutoSize = true;
        lblRequester.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblRequester.ForeColor = Color.FromArgb(120, 130, 148);
        lblRequester.Location = new Point(0, 68);
        lblRequester.Name = "lblRequester";
        lblRequester.Size = new Size(100, 20);
        lblRequester.TabIndex = 20;
        lblRequester.Text = "Requested By";
        // 
        // cmbRequester
        // 
        cmbRequester.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbRequester.BackColor = Color.FromArgb(248, 249, 251);
        cmbRequester.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRequester.FlatStyle = FlatStyle.Flat;
        cmbRequester.Font = new Font("Segoe UI", 10.5F);
        cmbRequester.Location = new Point(0, 92);
        cmbRequester.Name = "cmbRequester";
        cmbRequester.Size = new Size(312, 31);
        cmbRequester.TabIndex = 21;
        // 
        // cmbCategory
        // 
        cmbCategory.BackColor = Color.FromArgb(248, 249, 251);
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.FlatStyle = FlatStyle.Flat;
        cmbCategory.Font = new Font("Segoe UI", 10.5F);
        cmbCategory.Location = new Point(0, 180);
        cmbCategory.Name = "cmbCategory";
        cmbCategory.Size = new Size(169, 31);
        cmbCategory.TabIndex = 3;
        cmbCategory.SelectedIndexChanged += OnCategoryChanged;
        // 
        // cmbPriority
        // 
        cmbPriority.BackColor = Color.FromArgb(248, 249, 251);
        cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPriority.FlatStyle = FlatStyle.Flat;
        cmbPriority.Font = new Font("Segoe UI", 10.5F);
        cmbPriority.Location = new Point(193, 180);
        cmbPriority.Name = "cmbPriority";
        cmbPriority.Size = new Size(128, 31);
        cmbPriority.TabIndex = 5;
        // 
        // lblPriority
        // 
        lblPriority.AutoSize = true;
        lblPriority.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblPriority.ForeColor = Color.FromArgb(120, 130, 148);
        lblPriority.Location = new Point(193, 156);
        lblPriority.Name = "lblPriority";
        lblPriority.Size = new Size(61, 20);
        lblPriority.TabIndex = 4;
        lblPriority.Text = "Priority";
        // 
        // lblExpectedTime
        // 
        lblExpectedTime.AutoSize = true;
        lblExpectedTime.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblExpectedTime.ForeColor = Color.FromArgb(120, 130, 148);
        lblExpectedTime.Location = new Point(0, 236);
        lblExpectedTime.Name = "lblExpectedTime";
        lblExpectedTime.Size = new Size(110, 20);
        lblExpectedTime.TabIndex = 8;
        lblExpectedTime.Text = "Expected Time";
        // 
        // lblExpectedDays
        // 
        lblExpectedDays.AutoSize = true;
        lblExpectedDays.Font = new Font("Segoe UI", 8F);
        lblExpectedDays.ForeColor = Color.FromArgb(120, 130, 148);
        lblExpectedDays.Location = new Point(0, 264);
        lblExpectedDays.Name = "lblExpectedDays";
        lblExpectedDays.Size = new Size(33, 13);
        lblExpectedDays.TabIndex = 10;
        lblExpectedDays.Text = "Days";
        // 
        // numExpectedDays
        // 
        numExpectedDays.Location = new Point(36, 260);
        numExpectedDays.Name = "numExpectedDays";
        numExpectedDays.Size = new Size(60, 26);
        numExpectedDays.TabIndex = 11;
        numExpectedDays.Maximum = 365;
        // 
        // lblExpectedHours
        // 
        lblExpectedHours.AutoSize = true;
        lblExpectedHours.Font = new Font("Segoe UI", 8F);
        lblExpectedHours.ForeColor = Color.FromArgb(120, 130, 148);
        lblExpectedHours.Location = new Point(106, 264);
        lblExpectedHours.Name = "lblExpectedHours";
        lblExpectedHours.Size = new Size(38, 13);
        lblExpectedHours.TabIndex = 12;
        lblExpectedHours.Text = "Hours";
        // 
        // numExpectedHours
        // 
        numExpectedHours.Location = new Point(148, 260);
        numExpectedHours.Name = "numExpectedHours";
        numExpectedHours.Size = new Size(60, 26);
        numExpectedHours.TabIndex = 13;
        numExpectedHours.Maximum = 23;
        // 
        // rtbDescription
        // 
        rtbDescription.BackColor = Color.FromArgb(248, 249, 251);
        rtbDescription.BorderStyle = BorderStyle.None;
        rtbDescription.Dock = DockStyle.Fill;
        rtbDescription.Font = new Font("Segoe UI", 10.5F);
        rtbDescription.Location = new Point(8, 8);
        rtbDescription.Name = "rtbDescription";
        rtbDescription.Size = new Size(596, 308);
        rtbDescription.TabIndex = 0;
        rtbDescription.Text = "";
        // 
        // btnSubmit
        // 
        btnSubmit.BackColor = Color.FromArgb(0, 86, 179);
        btnSubmit.Cursor = Cursors.Hand;
        btnSubmit.Dock = DockStyle.Bottom;
        btnSubmit.FlatAppearance.BorderSize = 0;
        btnSubmit.FlatStyle = FlatStyle.Flat;
        btnSubmit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnSubmit.ForeColor = Color.White;
        btnSubmit.Location = new Point(0, 24);
        btnSubmit.Margin = new Padding(0, 24, 0, 0);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(312, 42);
        btnSubmit.TabIndex = 0;
        btnSubmit.Text = "Submit Ticket";
        btnSubmit.UseVisualStyleBackColor = false;
        btnSubmit.Click += OnSubmitClicked;
        btnSubmit.MouseEnter += btnSubmit_MouseEnter;
        btnSubmit.MouseLeave += btnSubmit_MouseLeave;
        // 
        // flpSOPs
        // 
        flpSOPs.AutoScroll = true;
        flpSOPs.BackColor = Color.Transparent;
        flpSOPs.Dock = DockStyle.Fill;
        flpSOPs.FlowDirection = FlowDirection.TopDown;
        flpSOPs.Location = new Point(24, 80);
        flpSOPs.Name = "flpSOPs";
        flpSOPs.Size = new Size(803, 324);
        flpSOPs.TabIndex = 0;
        flpSOPs.WrapContents = false;
        // 
        // split
        // 
        split.BackColor = Color.FromArgb(244, 247, 246);
        split.Dock = DockStyle.Fill;
        split.Location = new Point(0, 0);
        split.Name = "split";
        // 
        // split.Panel1
        // 
        split.Panel1.BackColor = Color.FromArgb(244, 247, 246);
        split.Panel1.Controls.Add(cardLeft);
        split.Panel1.Padding = new Padding(32, 32, 16, 32);
        // 
        // split.Panel2
        // 
        split.Panel2.BackColor = Color.FromArgb(244, 247, 246);
        split.Panel2.Controls.Add(cardRight);
        split.Panel2.Padding = new Padding(16, 32, 32, 32);
        split.Size = new Size(1331, 492);
        split.SplitterDistance = 424;
        split.SplitterWidth = 8;
        split.TabIndex = 0;
        split.HandleCreated += split_HandleCreated;
        // 
        // cardLeft
        // 
        cardLeft.BackColor = Color.White;
        cardLeft.Controls.Add(contentLeft);
        cardLeft.Controls.Add(dividerLeft);
        cardLeft.Controls.Add(lblHeaderLeft);
        cardLeft.Controls.Add(bottomWrapper);
        cardLeft.Dock = DockStyle.Fill;
        cardLeft.Location = new Point(32, 32);
        cardLeft.Name = "cardLeft";
        cardLeft.Padding = new Padding(32);
        cardLeft.Size = new Size(376, 428);
        cardLeft.TabIndex = 0;
        cardLeft.Paint += DrawCardBorder;
        // 
        // contentLeft
        // 
        contentLeft.BackColor = Color.Transparent;
        contentLeft.Controls.Add(lblTitle);
        contentLeft.Controls.Add(txtTitle);
        contentLeft.Controls.Add(lblRequester);
        contentLeft.Controls.Add(cmbRequester);
        contentLeft.Controls.Add(lblCategory);
        contentLeft.Controls.Add(cmbCategory);
        contentLeft.Controls.Add(lblPriority);
        contentLeft.Controls.Add(cmbPriority);
        contentLeft.Controls.Add(lblExpectedTime);
        contentLeft.Controls.Add(lblExpectedDays);
        contentLeft.Controls.Add(numExpectedDays);
        contentLeft.Controls.Add(lblExpectedHours);
        contentLeft.Controls.Add(numExpectedHours);
        contentLeft.Controls.Add(lblDescription);
        contentLeft.Controls.Add(rtbWrapper);
        contentLeft.Dock = DockStyle.Fill;
        contentLeft.Location = new Point(32, 106);
        contentLeft.Name = "contentLeft";
        contentLeft.Padding = new Padding(0, 10, 0, 0);
        contentLeft.Size = new Size(312, 224);
        contentLeft.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(120, 130, 148);
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(86, 20);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Ticket Title";
        // 
        // lblCategory
        // 
        lblCategory.AutoSize = true;
        lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblCategory.ForeColor = Color.FromArgb(120, 130, 148);
        lblCategory.Location = new Point(0, 156);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(73, 20);
        lblCategory.TabIndex = 2;
        lblCategory.Text = "Category";
        // 
        // lblDescription
        // 
        lblDescription.AutoSize = true;
        lblDescription.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblDescription.ForeColor = Color.FromArgb(120, 130, 148);
        lblDescription.Location = new Point(0, 316);
        lblDescription.Name = "lblDescription";
        lblDescription.Size = new Size(89, 20);
        lblDescription.TabIndex = 6;
        lblDescription.Text = "Description";
        // 
        // rtbWrapper
        // 
        rtbWrapper.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbWrapper.BackColor = Color.FromArgb(248, 249, 251);
        rtbWrapper.Controls.Add(rtbDescription);
        rtbWrapper.Location = new Point(0, 340);
        rtbWrapper.Name = "rtbWrapper";
        rtbWrapper.Padding = new Padding(8);
        rtbWrapper.Size = new Size(312, 168);
        rtbWrapper.TabIndex = 7;
        rtbWrapper.Paint += DrawCardBorder;
        // 
        // dividerLeft
        // 
        dividerLeft.BackColor = Color.Transparent;
        dividerLeft.Dock = DockStyle.Top;
        dividerLeft.Location = new Point(32, 82);
        dividerLeft.Name = "dividerLeft";
        dividerLeft.Size = new Size(312, 24);
        dividerLeft.TabIndex = 1;
        // 
        // lblHeaderLeft
        // 
        lblHeaderLeft.Dock = DockStyle.Top;
        lblHeaderLeft.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblHeaderLeft.ForeColor = Color.FromArgb(22, 32, 56);
        lblHeaderLeft.Location = new Point(32, 32);
        lblHeaderLeft.Name = "lblHeaderLeft";
        lblHeaderLeft.Size = new Size(312, 50);
        lblHeaderLeft.TabIndex = 2;
        lblHeaderLeft.Text = "Create Support Ticket";
        lblHeaderLeft.TextAlign = ContentAlignment.BottomLeft;
        // 
        // bottomWrapper
        // 
        bottomWrapper.BackColor = Color.Transparent;
        bottomWrapper.Controls.Add(btnSubmit);
        bottomWrapper.Dock = DockStyle.Bottom;
        bottomWrapper.Location = new Point(32, 330);
        bottomWrapper.Name = "bottomWrapper";
        bottomWrapper.Padding = new Padding(0, 24, 0, 0);
        bottomWrapper.Size = new Size(312, 66);
        bottomWrapper.TabIndex = 3;
        // 
        // cardRight
        // 
        cardRight.BackColor = Color.White;
        cardRight.Controls.Add(flpSOPs);
        cardRight.Controls.Add(dividerRight);
        cardRight.Controls.Add(lblHeaderRight);
        cardRight.Dock = DockStyle.Fill;
        cardRight.Location = new Point(16, 32);
        cardRight.Name = "cardRight";
        cardRight.Padding = new Padding(24);
        cardRight.Size = new Size(851, 428);
        cardRight.TabIndex = 0;
        cardRight.Paint += DrawCardBorder;
        // 
        // dividerRight
        // 
        dividerRight.BackColor = Color.Transparent;
        dividerRight.Dock = DockStyle.Top;
        dividerRight.Location = new Point(24, 64);
        dividerRight.Name = "dividerRight";
        dividerRight.Size = new Size(803, 16);
        dividerRight.TabIndex = 1;
        // 
        // lblHeaderRight
        // 
        lblHeaderRight.Dock = DockStyle.Top;
        lblHeaderRight.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblHeaderRight.ForeColor = Color.FromArgb(22, 32, 56);
        lblHeaderRight.Location = new Point(24, 24);
        lblHeaderRight.Name = "lblHeaderRight";
        lblHeaderRight.Size = new Size(803, 40);
        lblHeaderRight.TabIndex = 2;
        lblHeaderRight.Text = "Suggested Knowledge Base Articles";
        lblHeaderRight.TextAlign = ContentAlignment.BottomLeft;
        // 
        // TicketEntryUserControl
        // 
        BackColor = Color.FromArgb(244, 247, 246);
        Controls.Add(split);
        Font = new Font("Segoe UI", 9.5F);
        Name = "TicketEntryUserControl";
        Size = new Size(1331, 492);
        split.Panel1.ResumeLayout(false);
        split.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)numExpectedDays).EndInit();
        ((System.ComponentModel.ISupportInitialize)numExpectedHours).EndInit();
        ((System.ComponentModel.ISupportInitialize)split).EndInit();
        split.ResumeLayout(false);
        cardLeft.ResumeLayout(false);
        contentLeft.ResumeLayout(false);
        contentLeft.PerformLayout();
        rtbWrapper.ResumeLayout(false);
        bottomWrapper.ResumeLayout(false);
        cardRight.ResumeLayout(false);
        ResumeLayout(false);
    }
}
