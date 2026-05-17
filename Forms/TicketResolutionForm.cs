using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

public partial class TicketResolutionForm : Form
{
    private readonly ApplicationDbContext _context;
    private readonly Ticket _ticket;

    public TicketResolutionForm(ApplicationDbContext context, int ticketId)
    {
        _context = context;

        // Load the ticket and who requested it
        _ticket = _context.Tickets
            .Include(t => t.RequesterEmployee)
            .First(t => t.Id == ticketId);

        InitializeComponent();
        DialogScaler.Scale(this, 1.25f);
        
        lblHeader.Text = $"Ticket #{_ticket.Id} - {_ticket.Title}";
        lblInfo.Text = $"Requested by: {_ticket.RequesterEmployee.FullName}\nReported Issue: {_ticket.Description}";
        
        int expectedHeaderBottom = 50;
        int actualHeaderBottom = lblHeader.Bottom;
        if (actualHeaderBottom > expectedHeaderBottom)
        {
            int shift = actualHeaderBottom - expectedHeaderBottom;
            lblInfo.Top += shift;
            lblStatus.Top += shift;
            cmbStatus.Top += shift;
            lblPriority.Top += shift;
            cmbPriority.Top += shift;
            lblNotes.Top += shift;
            rtbWrapper.Top += shift;
            btnSave.Top += shift;
            this.Height += shift;
        }
        
        ApplyCustomRendering();
        LoadData();
    }

    private void ApplyCustomRendering()
    {
        rtbWrapper.Paint += (_, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(228, 232, 235), 1), 0, 0, rtbWrapper.Width - 1, rtbWrapper.Height - 1);
    }

    private void LoadData()
    {
        cmbStatus.DataSource = Enum.GetValues(typeof(TicketStatus));
        cmbStatus.SelectedItem = _ticket.Status;
        
        cmbPriority.DataSource = Enum.GetValues(typeof(TicketPriority));
        cmbPriority.SelectedItem = _ticket.Priority;
    }

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        var previousStatus = _ticket.Status;
        var previousPriority = _ticket.Priority;

        if (cmbStatus.SelectedItem is TicketStatus status) { _ticket.Status = status; }
        if (cmbPriority.SelectedItem is TicketPriority priority) { _ticket.Priority = priority; }

        // Log status change to audit trail
        if (previousStatus != _ticket.Status)
        {
            _context.LogTicketStatusChange(_ticket.Id, previousStatus, _ticket.Status);
        }

        // Log priority change to audit trail
        if (previousPriority != _ticket.Priority)
        {
            int staffId = _context.CurrentStaffId
                ?? ITAssetTicketingManager.Security.SessionManager.CurrentUser?.Id
                ?? 0;

            _context.TicketLogs.Add(new TicketHistoryLog
            {
                Id                 = _context.TicketLogs.Count + 1,
                TicketId           = _ticket.Id,
                PerformedByStaffId = staffId,
                Timestamp          = DateTime.UtcNow,
                ActionType         = "PriorityChange",
                PreviousState      = previousPriority.ToString(),
                NewState           = _ticket.Priority.ToString(),
                SystemNote         = $"Priority changed from '{previousPriority}' to '{_ticket.Priority}'."
            });
        }

        _context.SaveChanges();
        this.DialogResult = DialogResult.OK;
        this.Close();
    }
}
