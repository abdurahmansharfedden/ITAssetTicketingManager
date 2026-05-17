using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Forms;

public partial class AddArticleForm : Form
{
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);

    private readonly ApplicationDbContext _context;

    public AddArticleForm(ApplicationDbContext context)
    {
        _context = context;
        InitializeComponent();
        DialogScaler.Scale(this, 1.25f);

        cmbCategory.DataSource = Enum.GetValues(typeof(TicketCategory));

        rtbWrapper.Paint += (_, e) =>
        {
            using var pen = new Pen(Color.FromArgb(228, 232, 235), 1);
            e.Graphics.DrawRectangle(pen, 0, 0, rtbWrapper.Width - 1, rtbWrapper.Height - 1);
        };
    }

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtArticleTitle.Text))
        {
            MessageBox.Show("Please enter an article title.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(rtbContent.Text))
        {
            MessageBox.Show("Please enter article content.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (cmbCategory.SelectedItem == null)
        {
            MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var staffId = ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Id ?? 1;

        var article = new KnowledgeArticle
        {
            Id = _context.KnowledgeArticles.Count > 0 ? _context.KnowledgeArticles.Max(a => a.Id) + 1 : 1,
            Title = txtArticleTitle.Text.Trim(),
            Content = rtbContent.Text.Trim(),
            LinkedCategory = (TicketCategory)cmbCategory.SelectedItem,
            LastUpdated = DateTime.UtcNow,
            AuthorStaffId = staffId
        };

        _context.KnowledgeArticles.Add(article);
        _context.SaveChanges();

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnSave_MouseEnter(object? sender, EventArgs e) => btnSave.BackColor = ColAccentHover;
    private void btnSave_MouseLeave(object? sender, EventArgs e) => btnSave.BackColor = ColAccent;
}

