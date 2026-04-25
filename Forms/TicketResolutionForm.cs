using ITAssetTicketingManager.Data;
using ITAssetTicketingManager.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetTicketingManager.Forms;

public sealed class TicketResolutionForm : Form
{
    private readonly ApplicationDbContext _context;
    private readonly Ticket _ticket;

    private readonly ComboBox cmbStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly RichTextBox rtbResolution = new() { BorderStyle = BorderStyle.None };
    private readonly Button btnSave = new();

    public TicketResolutionForm(ApplicationDbContext context, int ticketId)
    {
        _context = context;

        // Load the ticket and who requested it
        _ticket = _context.Tickets
            .Include(t => t.RequesterEmployee)
            .First(t => t.Id == ticketId);

        BuildUI();
        LoadData();
    }

    private void BuildUI()
    {
        this.Text = $"Ticket #{_ticket.Id} - {_ticket.Title}";
        this.Size = new Size(500, 550);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.White;
        this.Font = new Font("Segoe UI", 9.5f);

        int y = 20;

        // Header
        var lblHeader = new Label { Text = "Ticket Resolution", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(22, 32, 56), Location = new Point(30, y), AutoSize = true };
        y += 40;

        // Read-only info panel
        var lblInfo = new Label
        {
            Text = $"Requested by: {_ticket.RequesterEmployee.FullName}\nReported Issue: {_ticket.Description}",
            Location = new Point(30, y),
            Size = new Size(420, 80),
            ForeColor = Color.Gray
        };
        y += 90;

        // Status Dropdown
        var lblStatus = new Label { Text = "Update Status", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        cmbStatus.Location = new Point(30, y + 20);
        cmbStatus.Size = new Size(420, 30);
        cmbStatus.BackColor = Color.FromArgb(248, 249, 251);
        cmbStatus.DataSource = Enum.GetValues(typeof(TicketStatus));
        y += 70;

        // Resolution Notes
        var lblNotes = new Label { Text = "Resolution Notes / Comments", Location = new Point(30, y), AutoSize = true, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };

        var rtbWrapper = new Panel { Location = new Point(30, y + 20), Size = new Size(420, 120), BackColor = Color.FromArgb(248, 249, 251), Padding = new Padding(5) };
        rtbResolution.Dock = DockStyle.Fill;
        rtbResolution.BackColor = Color.FromArgb(248, 249, 251);
        rtbWrapper.Controls.Add(rtbResolution);

        // Draw border for the rich text box wrapper
        rtbWrapper.Paint += (_, e) => e.Graphics.DrawRectangle(new Pen(Color.FromArgb(228, 232, 235), 1), 0, 0, rtbWrapper.Width - 1, rtbWrapper.Height - 1);
        y += 160;

        // Save Button
        btnSave.Text = "Update Ticket";
        btnSave.BackColor = Color.FromArgb(0, 86, 179);
        btnSave.ForeColor = Color.White;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Size = new Size(140, 40);
        btnSave.Location = new Point(30, y);
        btnSave.Cursor = Cursors.Hand;
        btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);

        btnSave.Click += OnSaveClicked;

        this.Controls.AddRange(new Control[] { lblHeader, lblInfo, lblStatus, cmbStatus, lblNotes, rtbWrapper, btnSave });
    }

    private void LoadData()
    {
        cmbStatus.SelectedItem = _ticket.Status;
        // If your ticket model has a 'ResolutionNotes' property, load it here:
        // rtbResolution.Text = _ticket.ResolutionNotes ?? ""; 
    }

    private void OnSaveClicked(object? sender, EventArgs e)
    {
        if (cmbStatus.SelectedItem is TicketStatus status) { _ticket.Status = status; }

        // Optional: If you add a string 'ResolutionNotes' to your Ticket.cs model, save it!
        // _ticket.ResolutionNotes = rtbResolution.Text;

        _context.SaveChanges();
        this.DialogResult = DialogResult.OK;
        this.Close();
    }
}