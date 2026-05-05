using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

public partial class SettingsUserControl : UserControl
{
    private static readonly Color ColShell       = Color.FromArgb(244, 247, 246);
    private static readonly Color ColCard        = Color.White;
    private static readonly Color ColBorder      = Color.FromArgb(228, 232, 235);
    private static readonly Color ColAccent      = Color.FromArgb(0, 86, 179);
    private static readonly Color ColAccentHover = Color.FromArgb(0, 103, 214);
    private static readonly Color ColHeading     = Color.FromArgb(22, 32, 56);
    private static readonly Color ColSubText     = Color.FromArgb(120, 130, 148);
    private static readonly Color ColHeaderBg    = Color.FromArgb(248, 249, 251);
    private static readonly Color ColRowSelect   = Color.FromArgb(240, 244, 250);

    public SettingsUserControl()
    {
        InitializeComponent();
        ConfigureGrid();
    }

    private void ConfigureGrid()
    {
        gridStaff.BackgroundColor = ColCard;
        gridStaff.BorderStyle     = BorderStyle.None;
        gridStaff.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridStaff.GridColor       = Color.FromArgb(238, 242, 246);
        gridStaff.RowHeadersVisible = false;

        gridStaff.EnableHeadersVisualStyles                       = false;
        gridStaff.ColumnHeadersDefaultCellStyle.BackColor         = ColHeaderBg;
        gridStaff.ColumnHeadersDefaultCellStyle.ForeColor         = ColSubText;
        gridStaff.ColumnHeadersDefaultCellStyle.Font              = new Font("Segoe UI", 8f, FontStyle.Bold, GraphicsUnit.Point);
        gridStaff.ColumnHeadersDefaultCellStyle.Padding           = new Padding(10, 0, 0, 0);
        gridStaff.ColumnHeadersBorderStyle                        = DataGridViewHeaderBorderStyle.Single;
        gridStaff.ColumnHeadersHeight                             = 38;
        gridStaff.ColumnHeadersHeightSizeMode                     = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        gridStaff.RowTemplate.Height                     = 45;
        gridStaff.DefaultCellStyle.Font                  = new Font("Segoe UI", 9.5f, FontStyle.Regular, GraphicsUnit.Point);
        gridStaff.DefaultCellStyle.ForeColor             = ColHeading;
        gridStaff.DefaultCellStyle.BackColor             = ColCard;
        gridStaff.DefaultCellStyle.Padding               = new Padding(10, 0, 0, 0);
        gridStaff.DefaultCellStyle.SelectionBackColor    = ColRowSelect;
        gridStaff.DefaultCellStyle.SelectionForeColor    = ColHeading;

        gridStaff.AlternatingRowsDefaultCellStyle.BackColor          = Color.FromArgb(251, 252, 254);
        gridStaff.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColRowSelect;
        gridStaff.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColHeading;

        gridStaff.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        gridStaff.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
        gridStaff.MultiSelect           = false;
        gridStaff.ReadOnly              = true;
        gridStaff.AllowUserToAddRows    = false;
        gridStaff.AllowUserToDeleteRows = false;
        gridStaff.AllowUserToResizeRows = false;
        gridStaff.ScrollBars            = ScrollBars.Both;

        gridStaff.RowPrePaint += (_, e) => e.PaintParts &= ~DataGridViewPaintParts.Focus;
        gridStaff.CellPainting += OnRoleCellPainting;
        gridStaff.CellDoubleClick += GridStaff_CellDoubleClick;
    }

    private void GridStaff_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var cellValue = gridStaff.Rows[e.RowIndex].Cells["ID"]?.Value;
        if (cellValue is int staffId)
        {
            var result = MessageBox.Show("Are you sure you want to revoke access and delete this IT Staff account?", "Revoke Access", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using var ctx = DbContextFactory.Create();
                var staff = ctx.Staff.Find(staffId);
                if (staff != null)
                {
                    if (staff.Id == ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Id)
                    {
                        MessageBox.Show("You cannot delete your own account.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    bool hasTickets = ctx.Tickets.Any(t => t.AssignedStaffId == staffId);
                    if (hasTickets)
                    {
                        MessageBox.Show("Cannot delete staff member. They have tickets assigned to them.", "Action Blocked", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    ctx.Staff.Remove(staff);
                    ctx.SaveChanges();

                    using var reloadCtx = DbContextFactory.Create();
                    LoadData(reloadCtx);
                }
            }
        }
    }

    private void OnRoleCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        if (gridStaff.Columns[e.ColumnIndex].Name != "Role") return;

        e.PaintBackground(e.ClipBounds, true);

        var role = e.Value?.ToString() ?? string.Empty;

        var (fg, bg) = role switch
        {
            "Admin" => (Color.FromArgb(220, 53, 69), Color.FromArgb(248, 215, 218)),
            var r when r.Contains("Specialist") => (Color.FromArgb(25, 135, 84), Color.FromArgb(209, 231, 221)),
            "Auditor" => (Color.FromArgb(13, 202, 240), Color.FromArgb(207, 244, 252)),
            _ => (ColSubText, Color.FromArgb(243, 244, 246)),
        };

        const int pH = 22;
        int pW = Math.Min(e.CellBounds.Width - 20, 140);
        int cx = e.CellBounds.Left + 10 + pW / 2;
        int cy = e.CellBounds.Top  + e.CellBounds.Height / 2;
        var pill = new Rectangle(cx - pW / 2, cy - pH / 2, pW, pH);

        using var bgBrush = new SolidBrush(bg);
        e.Graphics!.FillRectangle(bgBrush, pill);

        using var fgBrush = new SolidBrush(fg);
        using var font    = new Font("Segoe UI", 8f, FontStyle.Bold);
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        e.Graphics!.DrawString(role, font, fgBrush, pill, sf);

        e.Handled = true;
    }

    public void LoadData(ApplicationDbContext context)
    {
        var rows = context.Staff
            .AsNoTracking()
            .OrderBy(s => s.FullName)
            .Select(s => new
            {
                ID       = s.Id,
                Name     = s.FullName,
                Username = s.Username,
                Role     = s.Role.ToString()
            })
            .ToList();

        gridStaff.DataSource = rows;

        if (gridStaff.Columns.Count > 0)
        {
            gridStaff.Columns["ID"]!.HeaderText       = "#";
            gridStaff.Columns["ID"]!.FillWeight       = 10;

            gridStaff.Columns["Name"]!.HeaderText     = "Full Name";
            gridStaff.Columns["Name"]!.FillWeight     = 40;

            gridStaff.Columns["Username"]!.HeaderText = "Username";
            gridStaff.Columns["Username"]!.FillWeight = 30;

            gridStaff.Columns["Role"]!.HeaderText     = "Access Role";
            gridStaff.Columns["Role"]!.FillWeight     = 20;
        }

        lblRecordCount.Text = $"{rows.Count:N0} records";
    }

    private void btnAdd_Click(object? sender, EventArgs e)
    {
        using var ctx = DbContextFactory.Create();
        using var form = new AddStaffForm(ctx);
        if (form.ShowDialog() == DialogResult.OK)
        {
            using var reloadCtx = DbContextFactory.Create();
            LoadData(reloadCtx);
        }
    }

    private void btnAdd_MouseEnter(object? sender, EventArgs e) => btnAdd.BackColor = ColAccentHover;
    private void btnAdd_MouseLeave(object? sender, EventArgs e) => btnAdd.BackColor = ColAccent;

    private void pnlHeader_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(ColBorder, 1);
        e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
    }

    private void card_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(ColBorder, 1);
        e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
    }

    private void strip_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(ColBorder, 1);
        e.Graphics.DrawLine(pen, 0, strip.Height - 1, strip.Width, strip.Height - 1);
    }
}
