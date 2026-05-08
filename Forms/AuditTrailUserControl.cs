using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ITAssetTicketingManager.Forms;

public partial class AuditTrailUserControl : UserControl
{
    public AuditTrailUserControl()
    {
        InitializeComponent();
        InitializeTabs();
    }

    private void InitializeTabs()
    {
        tabAudit.SelectedIndexChanged += TabAudit_SelectedIndexChanged;
    }

    public void LoadData(ApplicationDbContext ctx)
    {
        LoadHardwareLogs(ctx);
        LoadTicketLogs(ctx);
    }

    private void LoadHardwareLogs(ApplicationDbContext ctx)
    {
        var hardwareLogs = ctx.AssetLogs
            .Include(l => l.Asset)
            .Include(l => l.PerformedByStaff)
            .OrderByDescending(l => l.Timestamp)
            .Select(l => new
            {
                l.Id,
                Timestamp = l.Timestamp.ToLocalTime(),
                Asset = l.Asset != null ? l.Asset.AssetTag : "Unknown",
                Action = l.ActionType,
                Previous = l.PreviousState,
                New = l.NewState,
                User = l.PerformedByStaff != null ? l.PerformedByStaff.FullName : "System",
                Note = l.SystemNote
            })
            .ToList();

        dgvHardwareLogs.DataSource = hardwareLogs;
        
        if (dgvHardwareLogs.Columns.Count > 0)
        {
            dgvHardwareLogs.Columns["Id"].Visible = false;
            dgvHardwareLogs.Columns["Timestamp"].Width = 150;
            dgvHardwareLogs.Columns["Asset"].Width = 100;
            dgvHardwareLogs.Columns["Action"].Width = 100;
            dgvHardwareLogs.Columns["Previous"].Width = 120;
            dgvHardwareLogs.Columns["New"].Width = 120;
            dgvHardwareLogs.Columns["User"].Width = 150;
            dgvHardwareLogs.Columns["Note"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
    }

    private void LoadTicketLogs(ApplicationDbContext ctx)
    {
        var ticketLogs = ctx.TicketLogs
            .Include(l => l.Ticket)
            .Include(l => l.PerformedByStaff)
            .OrderByDescending(l => l.Timestamp)
            .Select(l => new
            {
                l.Id,
                Timestamp = l.Timestamp.ToLocalTime(),
                Ticket = l.Ticket != null ? l.Ticket.Title : "Unknown",
                Action = l.ActionType,
                Previous = l.PreviousState,
                New = l.NewState,
                User = l.PerformedByStaff != null ? l.PerformedByStaff.FullName : "System",
                Note = l.SystemNote
            })
            .ToList();

        dgvTicketLogs.DataSource = ticketLogs;
        
        if (dgvTicketLogs.Columns.Count > 0)
        {
            dgvTicketLogs.Columns["Id"].Visible = false;
            dgvTicketLogs.Columns["Timestamp"].Width = 150;
            dgvTicketLogs.Columns["Ticket"].Width = 150;
            dgvTicketLogs.Columns["Action"].Width = 100;
            dgvTicketLogs.Columns["Previous"].Width = 120;
            dgvTicketLogs.Columns["New"].Width = 120;
            dgvTicketLogs.Columns["User"].Width = 150;
            dgvTicketLogs.Columns["Note"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
    }

    private void TabAudit_SelectedIndexChanged(object? sender, EventArgs e)
    {
        // Data is pre-loaded on LoadData
    }
}
