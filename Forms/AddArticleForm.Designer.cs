namespace ITAssetTicketingManager.Forms;

partial class AddArticleForm
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblArticleTitle;
    private System.Windows.Forms.TextBox txtArticleTitle;
    private System.Windows.Forms.Label lblCategory;
    private System.Windows.Forms.ComboBox cmbCategory;
    private System.Windows.Forms.Label lblContent;
    private System.Windows.Forms.RichTextBox rtbContent;
    private System.Windows.Forms.Panel rtbWrapper;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Panel pnl;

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
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblArticleTitle = new System.Windows.Forms.Label();
        this.txtArticleTitle = new System.Windows.Forms.TextBox();
        this.lblCategory = new System.Windows.Forms.Label();
        this.cmbCategory = new System.Windows.Forms.ComboBox();
        this.lblContent = new System.Windows.Forms.Label();
        this.rtbContent = new System.Windows.Forms.RichTextBox();
        this.rtbWrapper = new System.Windows.Forms.Panel();
        this.btnSave = new System.Windows.Forms.Button();
        this.pnl = new System.Windows.Forms.Panel();

        this.pnl.SuspendLayout();
        this.rtbWrapper.SuspendLayout();
        this.SuspendLayout();

        // 
        // lblTitle
        // 
        this.lblTitle.Text = "Add Knowledge Base Article";
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.lblTitle.AutoSize = true;
        this.lblTitle.Location = new System.Drawing.Point(32, 24);

        // 
        // lblArticleTitle
        // 
        this.lblArticleTitle.Text = "Article Title";
        this.lblArticleTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblArticleTitle.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblArticleTitle.AutoSize = true;
        this.lblArticleTitle.Location = new System.Drawing.Point(32, 72);

        // 
        // txtArticleTitle
        // 
        this.txtArticleTitle.Location = new System.Drawing.Point(32, 96);
        this.txtArticleTitle.Size = new System.Drawing.Size(420, 34);
        this.txtArticleTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtArticleTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.txtArticleTitle.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.txtArticleTitle.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);

        // 
        // lblCategory
        // 
        this.lblCategory.Text = "Linked Category";
        this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblCategory.AutoSize = true;
        this.lblCategory.Location = new System.Drawing.Point(32, 148);

        // 
        // cmbCategory
        // 
        this.cmbCategory.Location = new System.Drawing.Point(32, 172);
        this.cmbCategory.Size = new System.Drawing.Size(420, 34);
        this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.cmbCategory.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.cmbCategory.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

        // 
        // lblContent
        // 
        this.lblContent.Text = "Article Content (Tips / SOP)";
        this.lblContent.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblContent.ForeColor = System.Drawing.Color.FromArgb(120, 130, 148);
        this.lblContent.AutoSize = true;
        this.lblContent.Location = new System.Drawing.Point(32, 224);

        // 
        // rtbWrapper
        // 
        this.rtbWrapper.Location = new System.Drawing.Point(32, 248);
        this.rtbWrapper.Size = new System.Drawing.Size(420, 180);
        this.rtbWrapper.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.rtbWrapper.Padding = new System.Windows.Forms.Padding(6);
        this.rtbWrapper.Controls.Add(this.rtbContent);

        // 
        // rtbContent
        // 
        this.rtbContent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.rtbContent.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.rtbContent.BackColor = System.Drawing.Color.FromArgb(248, 249, 251);
        this.rtbContent.ForeColor = System.Drawing.Color.FromArgb(22, 32, 56);
        this.rtbContent.BorderStyle = System.Windows.Forms.BorderStyle.None;

        // 
        // btnSave
        // 
        this.btnSave.Text = "Save Article";
        this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 86, 179);
        this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSave.FlatAppearance.BorderSize = 0;
        this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSave.Size = new System.Drawing.Size(180, 42);
        this.btnSave.Location = new System.Drawing.Point(32, 450);
        this.btnSave.Click += new System.EventHandler(this.OnSaveClicked);
        this.btnSave.MouseEnter += new System.EventHandler(this.btnSave_MouseEnter);
        this.btnSave.MouseLeave += new System.EventHandler(this.btnSave_MouseLeave);

        // 
        // pnl
        // 
        this.pnl.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnl.Controls.Add(this.lblTitle);
        this.pnl.Controls.Add(this.lblArticleTitle);
        this.pnl.Controls.Add(this.txtArticleTitle);
        this.pnl.Controls.Add(this.lblCategory);
        this.pnl.Controls.Add(this.cmbCategory);
        this.pnl.Controls.Add(this.lblContent);
        this.pnl.Controls.Add(this.rtbWrapper);
        this.pnl.Controls.Add(this.btnSave);

        // 
        // AddArticleForm
        // 
        this.Text = "Add Knowledge Base Article";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = System.Drawing.Color.White;
        this.Size = new System.Drawing.Size(500, 550);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);

        this.Controls.Add(this.pnl);

        this.rtbWrapper.ResumeLayout(false);
        this.pnl.ResumeLayout(false);
        this.pnl.PerformLayout();
        this.ResumeLayout(false);
    }
}
