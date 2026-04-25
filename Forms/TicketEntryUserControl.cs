using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Forms;

/// <summary>
/// Phase 11 — Ticket Entry View with Contextual SOPs.
/// Displays a form to create a new support ticket on the left,
/// and dynamically loads related Knowledge Base articles on the right
/// based on the selected ticket category.
/// </summary>
public sealed class TicketEntryUserControl : UserControl
{
    // ── Palette ───────────────────────────────────────────────────────────────
    private static readonly Color ColShell       = Color.FromArgb(244, 247, 246);
    private static readonly Color ColCard        = Color.White;
    private static readonly Color ColBorder      = Color.FromArgb(228, 232, 235);
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColHeading     = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText     = Color.FromArgb(120, 130, 148);
    private static readonly Color ColInputBg     = Color.FromArgb(248, 249, 251);

    // ── Controls ─────────────────────────────────────────────────────────────
    private readonly TextBox         txtTitle       = new();
    private readonly ComboBox        cmbCategory    = new();
    private readonly RichTextBox     rtbDescription = new();
    private readonly Button          btnSubmit      = new();
    private readonly FlowLayoutPanel flpSOPs        = new();

    // ── DbContext reference (only held while active) ─────────────────────────
    private ApplicationDbContext? _context;

    public TicketEntryUserControl() => BuildUI();

    // =========================================================================
    //  UI CONSTRUCTION
    // =========================================================================

    private void BuildUI()
    {
        Dock      = DockStyle.Fill;
        BackColor = ColShell;
        Font      = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);

        SuspendLayout();

        var split = new SplitContainer
        {
            Dock             = DockStyle.Fill,
            Orientation      = Orientation.Vertical,
            SplitterWidth    = 8,
            BackColor        = ColShell,
            IsSplitterFixed  = false
        };

        // Defer splitter distance until layout is calculated
        split.HandleCreated += (_, _) =>
        {
            int dist = (int)(split.Width * 0.60);
            if (dist > 100) split.SplitterDistance = dist;
        };
        split.SplitterMoved += (_, _) => { }; // Suppress default cursor

        split.Panel1.BackColor = ColShell;
        split.Panel2.BackColor = ColShell;
        split.Panel1.Padding   = new Padding(32, 32, 16, 32);
        split.Panel2.Padding   = new Padding(16, 32, 32, 32);

        BuildLeftPanel(split.Panel1);
        BuildRightPanel(split.Panel2);

        Controls.Add(split);
        ResumeLayout(performLayout: true);
    }

    private void BuildLeftPanel(Control parent)
    {
        var card = new Panel
        {
            Dock      = DockStyle.Fill,
            BackColor = ColCard,
            Padding   = new Padding(32),
        };
        card.Paint += DrawCardBorder;

        // Header
        var lblHeader = new Label
        {
            Text      = "Create Support Ticket",
            Font      = new Font("Segoe UI", 18f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColHeading,
            AutoSize  = false,
            Dock      = DockStyle.Top,
            Height    = 50,
            TextAlign = ContentAlignment.BottomLeft,
        };

        var divider = new Panel { Dock = DockStyle.Top, Height = 24, BackColor = Color.Transparent };

        // Wrapper for inputs
        var content = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(0, 10, 0, 0) };

        int yPos = 0;
        int inputWidth = 500; // Will be scaled by layout

        // Title
        var lblTitle = CreateInputLabel("Ticket Title", yPos);
        txtTitle.Location = new Point(0, yPos + 24);
        txtTitle.Size = new Size(inputWidth, 34);
        txtTitle.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        txtTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        StyleInputBox(txtTitle);
        yPos += 80;

        // Category
        var lblCategory = CreateInputLabel("Category", yPos);
        cmbCategory.Location = new Point(0, yPos + 24);
        cmbCategory.Size = new Size(inputWidth, 34);
        cmbCategory.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbCategory.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cmbCategory.BackColor = ColInputBg;
        cmbCategory.FlatStyle = FlatStyle.Flat;
        yPos += 80;

        // Description
        var lblDescription = CreateInputLabel("Description", yPos);
        rtbDescription.Location = new Point(0, yPos + 24);
        rtbDescription.Size = new Size(inputWidth, 200);
        rtbDescription.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
        rtbDescription.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        rtbDescription.BorderStyle = BorderStyle.None;
        rtbDescription.BackColor = ColInputBg;

        // Wrap RTB to give it a border
        var rtbWrapper = new Panel
        {
            Location = new Point(0, yPos + 24),
            Size = new Size(inputWidth, 200),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
            BackColor = ColInputBg,
            Padding = new Padding(8),
        };
        rtbWrapper.Paint += DrawCardBorder;
        rtbDescription.Dock = DockStyle.Fill;
        rtbWrapper.Controls.Add(rtbDescription);

        // Submit Button
        btnSubmit.Text = "Submit Ticket";
        btnSubmit.Font = new Font("Segoe UI", 10f, FontStyle.Bold, GraphicsUnit.Point);
        btnSubmit.ForeColor = Color.White;
        btnSubmit.BackColor = ColAccent;
        btnSubmit.FlatStyle = FlatStyle.Flat;
        btnSubmit.FlatAppearance.BorderSize = 0;
        btnSubmit.Cursor = Cursors.Hand;
        btnSubmit.Size = new Size(160, 42);
        btnSubmit.Dock = DockStyle.Bottom;
        btnSubmit.Margin = new Padding(0, 24, 0, 0);

        var bottomWrapper = new Panel { Dock = DockStyle.Bottom, Height = 66, BackColor = Color.Transparent, Padding = new Padding(0, 24, 0, 0) };
        bottomWrapper.Controls.Add(btnSubmit);

        btnSubmit.MouseEnter += (_, _) => btnSubmit.BackColor = ColAccentHover;
        btnSubmit.MouseLeave += (_, _) => btnSubmit.BackColor = ColAccent;

        content.Controls.AddRange([lblTitle, txtTitle, lblCategory, cmbCategory, lblDescription, rtbWrapper]);
        
        card.Controls.Add(content);
        card.Controls.Add(divider);
        card.Controls.Add(lblHeader);
        card.Controls.Add(bottomWrapper);

        parent.Controls.Add(card);
    }

    private void BuildRightPanel(Control parent)
    {
        var card = new Panel
        {
            Dock      = DockStyle.Fill,
            BackColor = ColCard,
            Padding   = new Padding(24),
        };
        card.Paint += DrawCardBorder;

        var lblHeader = new Label
        {
            Text      = "Suggested Knowledge Base Articles",
            Font      = new Font("Segoe UI", 12f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColHeading,
            AutoSize  = false,
            Dock      = DockStyle.Top,
            Height    = 40,
            TextAlign = ContentAlignment.BottomLeft,
        };

        var divider = new Panel { Dock = DockStyle.Top, Height = 16, BackColor = Color.Transparent };

        flpSOPs.Dock = DockStyle.Fill;
        flpSOPs.AutoScroll = true;
        flpSOPs.FlowDirection = FlowDirection.TopDown;
        flpSOPs.WrapContents = false;
        flpSOPs.BackColor = Color.Transparent;

        card.Controls.Add(flpSOPs);
        card.Controls.Add(divider);
        card.Controls.Add(lblHeader);

        parent.Controls.Add(card);
    }

    // ── Layout Helpers ────────────────────────────────────────────────────────

    private static void DrawCardBorder(object? sender, PaintEventArgs e)
    {
        if (sender is not Control ctrl) return;
        using var pen = new Pen(ColBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
    }

    private static Label CreateInputLabel(string text, int y) => new()
    {
        Text      = text,
        Font      = new Font("Segoe UI", 9f, FontStyle.Bold, GraphicsUnit.Point),
        ForeColor = ColSubText,
        Location  = new Point(0, y),
        AutoSize  = true,
    };

    private static void StyleInputBox(TextBoxBase box)
    {
        box.BorderStyle = BorderStyle.FixedSingle;
        box.BackColor   = ColInputBg;
        box.ForeColor   = ColHeading;
    }

    // =========================================================================
    //  DATA BINDING & EVENT HANDLING
    // =========================================================================

    public void Initialize(ApplicationDbContext context)
    {
        _context = context;

        // Populate Categories
        cmbCategory.DataSource = Enum.GetValues(typeof(TicketCategory));
        
        // Clear selection initially
        cmbCategory.SelectedIndex = -1;

        // Wire event
        cmbCategory.SelectedIndexChanged += OnCategoryChanged;
        btnSubmit.Click += OnSubmitClicked;
    }

    private void OnCategoryChanged(object? sender, EventArgs e)
    {
        flpSOPs.Controls.Clear();

        if (_context == null || cmbCategory.SelectedItem == null) return;

        var selectedCategory = (TicketCategory)cmbCategory.SelectedItem;

        var articles = _context.KnowledgeArticles
            .Where(a => a.LinkedCategory == selectedCategory)
            .OrderByDescending(a => a.LastUpdated)
            .ToList();

        if (articles.Count == 0)
        {
            var noResults = new Label
            {
                Text = "No SOPs found for this category.",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Italic, GraphicsUnit.Point),
                ForeColor = ColSubText,
                AutoSize = true,
                Margin = new Padding(4, 16, 0, 0)
            };
            flpSOPs.Controls.Add(noResults);
            return;
        }

        foreach (var article in articles)
        {
            flpSOPs.Controls.Add(BuildSOPCard(article));
        }
    }

    private void OnSubmitClicked(object? sender, EventArgs e)
    {
        if (_context == null) return;

        // 1. Basic Validation
        if (string.IsNullOrWhiteSpace(txtTitle.Text))
        {
            MessageBox.Show("Please enter a title for the ticket.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (cmbCategory.SelectedItem == null)
        {
            MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // 2. Create the Ticket Object
        var newTicket = new Ticket
        {
            Title = txtTitle.Text.Trim(),
            Description = rtbDescription.Text.Trim(),
            Category = (TicketCategory)cmbCategory.SelectedItem,
            Status = TicketStatus.Open,
            CreatedAt = DateTime.UtcNow,

            // Since we haven't built a login system yet, we'll assign this 
            // to the first staff member (the Administrator) created by your seeder.
            RequesterEmployeeId = 1
        };

        // 3. Save to Database
        try
        {
            _context.Tickets.Add(newTicket);
            _context.SaveChanges();

            MessageBox.Show("Support ticket has been created and logged.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // 4. Navigate back to the Ticket List
            if (this.ParentForm is MainLayoutForm mainForm)
            {
                mainForm.SwitchToTicketsList();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Critical error saving ticket: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private Control BuildSOPCard(KnowledgeArticle article)
    {
        var panel = new Panel
        {
            Width     = flpSOPs.ClientSize.Width - 16, // leave room for scrollbar
            BackColor = ColCard,
            Padding   = new Padding(16),
            Margin    = new Padding(0, 0, 0, 16),
        };
        panel.Paint += DrawCardBorder;

        var lblTitle = new Label
        {
            Text      = article.Title,
            Font      = new Font("Segoe UI", 10.5f, FontStyle.Bold, GraphicsUnit.Point),
            ForeColor = ColAccent,
            Dock      = DockStyle.Top,
            AutoSize  = true,
            MaximumSize = new Size(panel.Width - 32, 0),
        };

        var divider = new Panel { Dock = DockStyle.Top, Height = 8, BackColor = Color.Transparent };

        var rtbContent = new RichTextBox
        {
            Text      = article.Content,
            Font      = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point),
            ForeColor = ColHeading,
            Dock      = DockStyle.Top,
            ReadOnly  = true,
            BorderStyle = BorderStyle.None,
            BackColor = ColCard,
            ScrollBars = RichTextBoxScrollBars.None,
        };

        // Calculate needed height for RTB based on text
        using (var g = rtbContent.CreateGraphics())
        {
            var size = g.MeasureString(rtbContent.Text, rtbContent.Font, panel.Width - 32);
            rtbContent.Height = (int)Math.Ceiling(size.Height) + 10;
        }

        // Set overall panel height
        panel.Height = panel.Padding.Top + lblTitle.Height + divider.Height + rtbContent.Height + panel.Padding.Bottom;

        // Add controls bottom-up for correct Dock.Top stacking
        panel.Controls.Add(rtbContent);
        panel.Controls.Add(divider);
        panel.Controls.Add(lblTitle);

        return panel;
    }
}
