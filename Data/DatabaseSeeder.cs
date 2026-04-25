using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Data;

/// <summary>
/// Utility class that populates the database with a realistic set of seed data
/// for development and testing purposes.
///
/// SAFETY: The entire seeding block is gated behind <c>!context.Staff.Any()</c>,
/// so it is a no-op on subsequent application starts once the database has data.
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>
    /// Seeds the database if it is completely empty (no Staff records exist).
    /// Call this once at application startup, before <c>Application.Run()</c>.
    /// </summary>
    /// <param name="context">A fully-configured <see cref="ApplicationDbContext"/> instance.</param>
    public static void Initialize(ApplicationDbContext context)
    {
        // ── Safety gate ───────────────────────────────────────────────────────
        // Only seed if the database is empty. This prevents duplicate data on
        // every subsequent application launch.
        if (context.Staff.Any())
            return;

        // ── 1. Staff ──────────────────────────────────────────────────────────
        // BCrypt hashes are generated at seed time. Both accounts use "password"
        // as the plain-text password — change before any real deployment.
        var adminStaff = new Staff
        {
            Username     = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
            FullName     = "Alex Morgan",
            Role         = StaffRole.Admin,
        };

        var helpdeskStaff = new Staff
        {
            Username     = "helpdesk",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
            FullName     = "Jordan Riley",
            Role         = StaffRole.SoftwareSpecialist,
        };

        context.Staff.AddRange(adminStaff, helpdeskStaff);

        // ── 2. Employees ──────────────────────────────────────────────────────
        var emp1 = new Employee
        {
            FullName     = "Sarah Jenkins",
            Email        = "s.jenkins@assetcore.internal",
            Department   = "Engineering",
            PhoneNumber  = "555-0101",
        };
        var emp2 = new Employee
        {
            FullName     = "David Chen",
            Email        = "d.chen@assetcore.internal",
            Department   = "Engineering",
            PhoneNumber  = "555-0102",
        };
        var emp3 = new Employee
        {
            FullName     = "Priya Kapoor",
            Email        = "p.kapoor@assetcore.internal",
            Department   = "Design",
            PhoneNumber  = "555-0201",
        };
        var emp4 = new Employee
        {
            FullName     = "Marcus Williams",
            Email        = "m.williams@assetcore.internal",
            Department   = "Design",
            PhoneNumber  = "555-0202",
        };
        var emp5 = new Employee
        {
            FullName     = "Elena Vasquez",
            Email        = "e.vasquez@assetcore.internal",
            Department   = "Sales",
            PhoneNumber  = "555-0301",
        };
        var emp6 = new Employee
        {
            FullName     = "Tom Hartley",
            Email        = "t.hartley@assetcore.internal",
            Department   = "Sales",
            PhoneNumber  = "555-0302",
        };

        context.Employees.AddRange(emp1, emp2, emp3, emp4, emp5, emp6);

        // ── 3. Assets ─────────────────────────────────────────────────────────
        // Mapping user intent → actual enum values:
        //   "Laptop/Workstation"  → AssetCategory.Workstation
        //   "Monitor/Peripheral"  → AssetCategory.Peripheral
        //   "Tablet"              → AssetCategory.Peripheral
        //   "Available"           → AssetStatus.Storage
        //   "In Use"              → AssetStatus.Deployed
        //   "In Repair"           → AssetStatus.InRepair

        // Deployed assets — assigned to employees
        var asset1 = new Asset
        {
            AssetTag         = "WS-0001",
            MakeModel        = "Dell XPS 15 (9530)",
            Category         = AssetCategory.Workstation,
            Status           = AssetStatus.Deployed,
            AssignedEmployee = emp1,
        };
        var asset2 = new Asset
        {
            AssetTag         = "WS-0002",
            MakeModel        = "Lenovo ThinkPad X1 Carbon Gen 11",
            Category         = AssetCategory.Workstation,
            Status           = AssetStatus.Deployed,
            AssignedEmployee = emp2,
        };
        var asset3 = new Asset
        {
            AssetTag         = "WS-0003",
            MakeModel        = "Apple MacBook Pro 14\" M3",
            Category         = AssetCategory.Workstation,
            Status           = AssetStatus.Deployed,
            AssignedEmployee = emp3,
        };
        var asset4 = new Asset
        {
            AssetTag         = "WS-0004",
            MakeModel        = "HP EliteBook 840 G10",
            Category         = AssetCategory.Workstation,
            Status           = AssetStatus.Deployed,
            AssignedEmployee = emp5,
        };
        var asset5 = new Asset
        {
            AssetTag         = "PER-0001",
            MakeModel        = "Dell UltraSharp 27\" U2723D",
            Category         = AssetCategory.Peripheral,
            Status           = AssetStatus.Deployed,
            AssignedEmployee = emp1,
        };
        var asset6 = new Asset
        {
            AssetTag         = "PER-0002",
            MakeModel        = "LG 32\" 4K UHD 32UN880",
            Category         = AssetCategory.Peripheral,
            Status           = AssetStatus.Deployed,
            AssignedEmployee = emp2,
        };
        var asset7 = new Asset
        {
            AssetTag         = "PER-0003",
            MakeModel        = "Apple iPad Pro 12.9\" M2",
            Category         = AssetCategory.Peripheral,
            Status           = AssetStatus.Deployed,
            AssignedEmployee = emp4,
        };
        var asset8 = new Asset
        {
            AssetTag         = "PER-0004",
            MakeModel        = "Samsung Galaxy Tab S9+",
            Category         = AssetCategory.Peripheral,
            Status           = AssetStatus.Deployed,
            AssignedEmployee = emp6,
        };

        // Storage (available) assets — unassigned
        var asset9 = new Asset
        {
            AssetTag  = "WS-0005",
            MakeModel = "Dell Latitude 5540",
            Category  = AssetCategory.Workstation,
            Status    = AssetStatus.Storage,
        };
        var asset10 = new Asset
        {
            AssetTag  = "WS-0006",
            MakeModel = "HP ZBook Fury 16 G10",
            Category  = AssetCategory.Workstation,
            Status    = AssetStatus.Storage,
        };
        var asset11 = new Asset
        {
            AssetTag  = "PER-0005",
            MakeModel = "Dell UltraSharp 24\" U2422H",
            Category  = AssetCategory.Peripheral,
            Status    = AssetStatus.Storage,
        };
        var asset12 = new Asset
        {
            AssetTag  = "PER-0006",
            MakeModel = "Microsoft Surface Pro 10",
            Category  = AssetCategory.Peripheral,
            Status    = AssetStatus.Storage,
        };

        // In-Repair assets
        var asset13 = new Asset
        {
            AssetTag  = "WS-0007",
            MakeModel = "Apple MacBook Air 13\" M2",
            Category  = AssetCategory.Workstation,
            Status    = AssetStatus.InRepair,
        };
        var asset14 = new Asset
        {
            AssetTag  = "PER-0007",
            MakeModel = "Lenovo ThinkVision T27p-30",
            Category  = AssetCategory.Peripheral,
            Status    = AssetStatus.InRepair,
        };
        var asset15 = new Asset
        {
            AssetTag  = "NET-0001",
            MakeModel = "Cisco Catalyst 9200L-48P Switch",
            Category  = AssetCategory.NetworkGear,
            Status    = AssetStatus.InRepair,
        };

        context.Assets.AddRange(
            asset1, asset2, asset3, asset4, asset5, asset6, asset7, asset8,
            asset9, asset10, asset11, asset12, asset13, asset14, asset15);

        // ── 4. Tickets ────────────────────────────────────────────────────────

        // Open tickets — unassigned
        var ticket1 = new Ticket
        {
            Title               = "Screen flickering on secondary monitor",
            Description         = "My Dell UltraSharp monitor has been flickering intermittently "  +
                                  "since yesterday afternoon. The issue occurs roughly every 10 "   +
                                  "minutes and lasts for about 5 seconds. DisplayPort cable has "   +
                                  "been re-seated but the problem persists.",
            Category            = TicketCategory.Hardware,
            Status              = TicketStatus.Open,
            CreatedAt           = DateTime.UtcNow.AddDays(-3),
            RequesterEmployee   = emp1,
            RelatedAsset        = asset5,
        };
        var ticket2 = new Ticket
        {
            Title               = "Need Adobe Creative Cloud license",
            Description         = "The Design team requires an additional Adobe CC seat for the "   +
                                  "new contractor starting on Monday. Please provision a licence "   +
                                  "and configure it on workstation PER-0003.",
            Category            = TicketCategory.General,
            Status              = TicketStatus.Open,
            CreatedAt           = DateTime.UtcNow.AddDays(-1),
            RequesterEmployee   = emp3,
        };
        var ticket3 = new Ticket
        {
            Title               = "VPN connection drops frequently on remote sessions",
            Description         = "When working from home via the corporate VPN, the connection "   +
                                  "drops every 15–30 minutes, forcing a full re-authentication. "   +
                                  "The issue is reproducible on both Wi-Fi and Ethernet.",
            Category            = TicketCategory.Network,
            Status              = TicketStatus.Open,
            CreatedAt           = DateTime.UtcNow.AddDays(-2),
            RequesterEmployee   = emp5,
        };

        // In-progress tickets — assigned to a staff member
        var ticket4 = new Ticket
        {
            Title               = "Keyboard unresponsive after Windows update",
            Description         = "Following the latest cumulative Windows Update (KB5034441), "    +
                                  "the built-in keyboard on WS-0002 stopped responding on cold "    +
                                  "boot. External USB keyboard works fine. Rolled back driver "     +
                                  "with no improvement.",
            Category            = TicketCategory.Hardware,
            Status              = TicketStatus.InProgress,
            CreatedAt           = DateTime.UtcNow.AddDays(-5),
            RequesterEmployee   = emp2,
            AssignedStaff       = helpdeskStaff,
            RelatedAsset        = asset2,
        };
        var ticket5 = new Ticket
        {
            Title               = "Network share permissions incorrect for Design team",
            Description         = "The \\\\fileserver\\Design share is returning 'Access Denied' "   +
                                  "for all Design department members since the AD group policy "     +
                                  "update on Tuesday. Marketing staff can still access the share.",
            Category            = TicketCategory.Network,
            Status              = TicketStatus.InProgress,
            CreatedAt           = DateTime.UtcNow.AddDays(-4),
            RequesterEmployee   = emp4,
            AssignedStaff       = adminStaff,
        };
        var ticket6 = new Ticket
        {
            Title               = "Laptop battery drains in under 2 hours",
            Description         = "WS-0004 battery health has degraded significantly. Full charge "  +
                                  "provides less than 2 hours of usage despite the power plan being " +
                                  "set to 'Balanced'. Battery diagnostic reports 38% wear level.",
            Category            = TicketCategory.Hardware,
            Status              = TicketStatus.InProgress,
            CreatedAt           = DateTime.UtcNow.AddDays(-6),
            RequesterEmployee   = emp5,
            AssignedStaff       = helpdeskStaff,
            RelatedAsset        = asset4,
        };

        // Resolved tickets
        var ticket7 = new Ticket
        {
            Title               = "Outlook not syncing emails",
            Description         = "Outlook 365 was stuck on 'Updating Inbox' for over 48 hours. "   +
                                  "Webmail worked correctly. Issue resolved by removing and "        +
                                  "re-adding the email account profile in Outlook.",
            Category            = TicketCategory.General,
            Status              = TicketStatus.Resolved,
            CreatedAt           = DateTime.UtcNow.AddDays(-10),
            RequesterEmployee   = emp6,
            AssignedStaff       = helpdeskStaff,
        };
        var ticket8 = new Ticket
        {
            Title               = "Projector HDMI port not detecting signal",
            Description         = "The conference room projector (PER-0007) stopped detecting HDMI " +
                                  "input from laptops. HDMI cable and port on laptops confirmed "    +
                                  "working. Projector sent for repair — replacement sourced in "     +
                                  "the meantime.",
            Category            = TicketCategory.Hardware,
            Status              = TicketStatus.Resolved,
            CreatedAt           = DateTime.UtcNow.AddDays(-14),
            RequesterEmployee   = emp3,
            AssignedStaff       = adminStaff,
            RelatedAsset        = asset14,
        };

        context.Tickets.AddRange(
            ticket1, ticket2, ticket3, ticket4,
            ticket5, ticket6, ticket7, ticket8);

        // ── 5. Knowledge Articles ─────────────────────────────────────────────
        var article1 = new KnowledgeArticle
        {
            Title          = "Troubleshooting Docking Station Displays",
            Content        = "If the external monitors connected via the docking station are not detected, try power cycling the dock and then reconnecting the USB-C cable.",
            LinkedCategory = TicketCategory.Hardware,
            AuthorStaff    = adminStaff,
            LastUpdated    = DateTime.UtcNow
        };
        var article2 = new KnowledgeArticle
        {
            Title          = "Resetting Cisco VPN Adapters",
            Content        = "When the VPN adapter gets stuck in 'Connecting' state, go to Network Connections, disable the Cisco AnyConnect Virtual Miniport Adapter, and re-enable it.",
            LinkedCategory = TicketCategory.Network,
            AuthorStaff    = adminStaff,
            LastUpdated    = DateTime.UtcNow
        };
        var article3 = new KnowledgeArticle
        {
            Title          = "Clearing Outlook Cache",
            Content        = "If Outlook is slow or stuck syncing, close Outlook, navigate to %localappdata%\\Microsoft\\Outlook, and rename the OST file to .old. Restart Outlook.",
            LinkedCategory = TicketCategory.General, // General is the closest match for "Software"
            AuthorStaff    = adminStaff,
            LastUpdated    = DateTime.UtcNow
        };

        context.KnowledgeArticles.AddRange(article1, article2, article3);

        // ── 6. Persist everything in a single transaction ─────────────────────
        context.SaveChanges();
    }
}
