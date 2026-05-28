using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Forms;

public partial class TicketEntryUserControl : UserControl
{
    // ── Palette ───────────────────────────────────────────────────────────────
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColHeading     = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText     = Color.FromArgb(120, 130, 148);
    private static readonly Color ColBorder      = Color.FromArgb(228, 232, 235);
    private static readonly Color ColCard        = Color.White;

    private ApplicationDbContext? _context;

    public TicketEntryUserControl()
    {
        InitializeComponent();
<<<<<<< Updated upstream
=======
        this.contentLeft.Resize += ContentLeft_Resize;
        cmbRequester.SelectedIndexChanged += OnRequesterChanged;
        cmbPriority.SelectedIndexChanged += OnPriorityChanged;
    }

    private void OnRequesterChanged(object? sender, EventArgs e)
    {
        if (_context == null)
            return;

        if (cmbRequester.SelectedItem is not EmployeeItem selectedEmployee)
        {
            cmbPriority.SelectedIndex = (int)TicketPriority.Medium;
            return;
        }

        var employee = _context.Employees.Find(selectedEmployee.Id);
        if (employee != null)
        {
            var priority = JobTitleHelper.GetPriorityForJobTitle(employee.JobTitle);
            cmbPriority.SelectedIndex = (int)priority;
        }
    }

    private void OnPriorityChanged(object? sender, EventArgs e)
    {
        if (cmbPriority.SelectedIndex < 0) return;
        var priority = (TicketPriority)cmbPriority.SelectedIndex;

        var (days, hours) = priority switch
        {
            TicketPriority.Critical => (1, 0),
            TicketPriority.High => (2, 0),
            TicketPriority.Medium => (3, 0),
            TicketPriority.Low => (7, 0),
            _ => (14, 0)
        };

        numExpectedDays.Value = days;
        numExpectedHours.Value = hours;
    }

    private void ContentLeft_Resize(object? sender, EventArgs e)
    {
        if (txtTitle == null || cmbCategory == null || cmbPriority == null || lblPriority == null) return;
        
        int gap = 20;
        int totalWidth = contentLeft.Width;
        int halfWidth = (totalWidth - gap) / 2;
        
        if (halfWidth > 0)
        {
            cmbRequester.Width = totalWidth;
            cmbCategory.Width = halfWidth;
            
            lblPriority.Left = cmbCategory.Right + gap;
            cmbPriority.Left = cmbCategory.Right + gap;
            cmbPriority.Width = halfWidth;
        }
>>>>>>> Stashed changes
    }

    private void DrawCardBorder(object? sender, PaintEventArgs e)
    {
        if (sender is not Control ctrl) return;
        using var pen = new Pen(ColBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
    }

    public void Initialize(ApplicationDbContext context)
    {
        _context = context;

<<<<<<< Updated upstream
        // Populate Categories and Priorities
=======
        // Populate Categories and Priorities first
>>>>>>> Stashed changes
        cmbCategory.DataSource = Enum.GetValues(typeof(TicketCategory));
        cmbPriority.DataSource = Enum.GetValues(typeof(TicketPriority));
        
        // Clear selection initially
        cmbCategory.SelectedIndex = -1;
        cmbPriority.SelectedItem = TicketPriority.Medium;
<<<<<<< Updated upstream
=======

        // Populate Requester dropdown last
        var employees = context.Employees
            .OrderBy(emp => emp.FullName)
            .Select(emp => new EmployeeItem { Id = emp.Id, Name = emp.FullName })
            .ToList();
        cmbRequester.DataSource = employees;
        cmbRequester.DisplayMember = "Name";
        cmbRequester.ValueMember = "Id";
        cmbRequester.SelectedIndex = -1;
>>>>>>> Stashed changes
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

<<<<<<< Updated upstream
        // 2. Create the Ticket Object
=======
        if (cmbRequester.SelectedItem is not EmployeeItem selectedEmployee)
        {
            MessageBox.Show("Please select the requesting employee.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // 2. Validate SLA & Create the Ticket Object
        var requester = _context.Employees.Find(selectedEmployee.Id);
        var priority = (TicketPriority)cmbPriority.SelectedItem!;

        TimeSpan requestedTime = TimeSpan.FromDays((double)numExpectedDays.Value) + TimeSpan.FromHours((double)numExpectedHours.Value);
        
        TimeSpan maxTime = priority switch
        {
            TicketPriority.Critical => TimeSpan.FromDays(1),
            TicketPriority.High => TimeSpan.FromDays(2),
            TicketPriority.Medium => TimeSpan.FromDays(3),
            _ => TimeSpan.FromDays(7)
        };
        
        if (requestedTime > maxTime)
        {
            MessageBox.Show($"The requested time exceeds the maximum allowed SLA ({maxTime.TotalDays} days) for {priority} priority.", "SLA Violation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

>>>>>>> Stashed changes
        var newTicket = new Ticket
        {
            Title = txtTitle.Text.Trim(),
            Description = rtbDescription.Text.Trim(),
            Category = (TicketCategory)cmbCategory.SelectedItem,
<<<<<<< Updated upstream
            Priority = (TicketPriority)cmbPriority.SelectedItem!,
            RequesterEmployeeId = 1,
=======
            Priority = priority,
            ExpectedResolutionTime = $"{numExpectedDays.Value} Days, {numExpectedHours.Value} Hours",
            RequesterEmployeeId = selectedEmployee.Id,
>>>>>>> Stashed changes
            Status = TicketStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        // 3. Save to Database
        try
        {
            _context.Tickets.Add(newTicket);
<<<<<<< Updated upstream
=======

            // Log ticket creation to audit trail
            var staffId = ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Id ?? 0;
            _context.TicketLogs.Add(new TicketHistoryLog
            {
                Ticket             = newTicket,
                PerformedByStaffId = staffId,
                Timestamp          = DateTime.UtcNow,
                ActionType         = "Created",
                PreviousState      = null,
                NewState           = "Open",
                SystemNote         = $"Ticket '{newTicket.Title}' created with {newTicket.Priority} priority."
            });

>>>>>>> Stashed changes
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

        using (var g = rtbContent.CreateGraphics())
        {
            var size = g.MeasureString(rtbContent.Text, rtbContent.Font, panel.Width - 32);
            rtbContent.Height = (int)Math.Ceiling(size.Height) + 10;
        }

        panel.Height = panel.Padding.Top + lblTitle.Height + divider.Height + rtbContent.Height + panel.Padding.Bottom;

        panel.Controls.Add(rtbContent);
        panel.Controls.Add(divider);
        panel.Controls.Add(lblTitle);

        return panel;
    }

    private void btnSubmit_MouseEnter(object? sender, EventArgs e) => btnSubmit.BackColor = ColAccentHover;
    private void btnSubmit_MouseLeave(object? sender, EventArgs e) => btnSubmit.BackColor = ColAccent;

    private void split_HandleCreated(object? sender, EventArgs e)
    {
        int dist = (int)(split.Width * 0.60);
        if (dist > 100) split.SplitterDistance = dist;
    }
}
