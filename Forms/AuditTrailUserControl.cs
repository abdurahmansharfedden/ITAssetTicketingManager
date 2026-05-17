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
        var assetLookup = ctx.Assets.ToDictionary(a => a.Id, a => a.AssetTag);
        var staffLookup = ctx.Staff.ToDictionary(s => s.Id, s => s.FullName);

        var hardwareLogs = ctx.AssetLogs
            .OrderByDescending(l => l.Timestamp)
            .Select(l => new
            {
                l.Id,
                Timestamp = l.Timestamp.ToLocalTime(),
                Asset = assetLookup.TryGetValue(l.AssetId, out var tag) ? tag : "Unknown",
                Action = l.ActionType,
                Previous = l.PreviousState,
                New = l.NewState,
                User = staffLookup.TryGetValue(l.PerformedByStaffId, out var name) ? name : "System",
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
        var ticketLookup = ctx.Tickets.ToDictionary(t => t.Id, t => t.Title);
        var staffLookup = ctx.Staff.ToDictionary(s => s.Id, s => s.FullName);

        var ticketLogs = ctx.TicketLogs
            .OrderByDescending(l => l.Timestamp)
            .Select(l => new
            {
                l.Id,
                Timestamp = l.Timestamp.ToLocalTime(),
                Ticket = ticketLookup.TryGetValue(l.TicketId, out var title) ? title : "Unknown",
                Action = l.ActionType,
                Previous = l.PreviousState,
                New = l.NewState,
                User = staffLookup.TryGetValue(l.PerformedByStaffId, out var name) ? name : "System",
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
