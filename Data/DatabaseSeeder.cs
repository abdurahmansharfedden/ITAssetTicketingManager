using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Data;

/// <summary>
/// Utility class that populates in-memory collections with a realistic set
/// of seed data for development and testing purposes.
///
/// SAFETY: The entire seeding block is gated behind <c>!context.Staff.Any()</c>,
/// so it is a no-op on subsequent calls once data already exists.
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>
    /// Seeds the in-memory collections if they are empty (no Staff records exist).
    /// Call this once at application startup, before <c>Application.Run()</c>.
    /// </summary>
    public static void Initialize(ApplicationDbContext context)
    {
        // ── Safety gate ───────────────────────────────────────────────────────
        if (context.Staff.Any())
            return;

        // ── 1. Staff ──────────────────────────────────────────────────────────
        var adminStaff = new Staff
        {
            Id           = 1,
            Username     = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
            FullName     = "Abdurahman",
            Role         = StaffRole.Admin,
        };

        var helpdeskStaff = new Staff
        {
            Id           = 2,
            Username     = "helpdesk",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
            FullName     = "Zeyn",
            Role         = StaffRole.SoftwareSpecialist,
        };

        var NetworkEng = new Staff
        {
            Id = 3,
            Username = "network",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("password"),
            FullName = "Anas",
            Role = StaffRole.NetworkSpecialist,
        };

        context.Staff.AddRange(adminStaff, helpdeskStaff, NetworkEng);

        // ── 2. Employees ──────────────────────────────────────────────────────
        var emp1 = new Employee
        {
            Id           = 1,
            FullName     = "Sarah Jenkins",
            Email        = "s.jenkins@assetcore.internal",
            Department   = "Engineering",
            PhoneNumber  = "555-0101",
        };
        var emp2 = new Employee
        {
            Id           = 2,
            FullName     = "David Chen",
            Email        = "d.chen@assetcore.internal",
            Department   = "Engineering",
            PhoneNumber  = "555-0102",
        };
        var emp3 = new Employee
        {
            Id           = 3,
            FullName     = "Priya Kapoor",
            Email        = "p.kapoor@assetcore.internal",
            Department   = "Design",
            PhoneNumber  = "555-0201",
        };
        var emp4 = new Employee
        {
            Id           = 4,
            FullName     = "Marcus Williams",
            Email        = "m.williams@assetcore.internal",
            Department   = "Design",
            PhoneNumber  = "555-0202",
        };
        var emp5 = new Employee
        {
            Id           = 5,
            FullName     = "Elena Vasquez",
            Email        = "e.vasquez@assetcore.internal",
            Department   = "Sales",
            PhoneNumber  = "555-0301",
        };
        var emp6 = new Employee
        {
            Id           = 6,
            FullName     = "Tom Hartley",
            Email        = "t.hartley@assetcore.internal",
            Department   = "Sales",
            PhoneNumber  = "555-0302",
        };

        context.Employees.AddRange(emp1, emp2, emp3, emp4, emp5, emp6);

        // ── 3. Assets ─────────────────────────────────────────────────────────
        var asset1 = new Asset
        {
            Id               = 1,
            AssetTag         = "WS-0001",
            MakeModel        = "Dell XPS 15 (9530)",
            Category         = AssetCategory.Workstation,
            Status           = AssetStatus.Deployed,
            AssignedEmployeeId = emp1.Id,
            AssignedEmployee = emp1,
        };
        var asset2 = new Asset
        {
            Id               = 2,
            AssetTag         = "WS-0002",
            MakeModel        = "Lenovo ThinkPad X1 Carbon Gen 11",
            Category         = AssetCategory.Workstation,
            Status           = AssetStatus.Deployed,
            AssignedEmployeeId = emp2.Id,
            AssignedEmployee = emp2,
        };
        var asset3 = new Asset
        {
            Id               = 3,
            AssetTag         = "WS-0003",
            MakeModel        = "Apple MacBook Pro 14\" M3",
            Category         = AssetCategory.Workstation,
            Status           = AssetStatus.Deployed,
            AssignedEmployeeId = emp3.Id,
            AssignedEmployee = emp3,
        };
        var asset4 = new Asset
        {
            Id               = 4,
            AssetTag         = "WS-0004",
            MakeModel        = "HP EliteBook 840 G10",
            Category         = AssetCategory.Workstation,
            Status           = AssetStatus.Deployed,
            AssignedEmployeeId = emp5.Id,
            AssignedEmployee = emp5,
        };
        var asset5 = new Asset
        {
            Id               = 5,
            AssetTag         = "PER-0001",
            MakeModel        = "Dell UltraSharp 27\" U2723D",
            Category         = AssetCategory.Peripheral,
            Status           = AssetStatus.Deployed,
            AssignedEmployeeId = emp1.Id,
            AssignedEmployee = emp1,
        };
        var asset6 = new Asset
        {
            Id               = 6,
            AssetTag         = "PER-0002",
            MakeModel        = "LG 32\" 4K UHD 32UN880",
            Category         = AssetCategory.Peripheral,
            Status           = AssetStatus.Deployed,
            AssignedEmployeeId = emp2.Id,
            AssignedEmployee = emp2,
        };
        var asset7 = new Asset
        {
            Id               = 7,
            AssetTag         = "PER-0003",
            MakeModel        = "Apple iPad Pro 12.9\" M2",
            Category         = AssetCategory.Peripheral,
            Status           = AssetStatus.Deployed,
            AssignedEmployeeId = emp4.Id,
            AssignedEmployee = emp4,
        };
        var asset8 = new Asset
        {
            Id               = 8,
            AssetTag         = "PER-0004",
            MakeModel        = "Samsung Galaxy Tab S9+",
            Category         = AssetCategory.Peripheral,
            Status           = AssetStatus.Deployed,
            AssignedEmployeeId = emp6.Id,
            AssignedEmployee = emp6,
        };

        // Storage (available) assets — unassigned
        var asset9 = new Asset
        {
            Id        = 9,
            AssetTag  = "WS-0005",
            MakeModel = "Dell Latitude 5540",
            Category  = AssetCategory.Workstation,
            Status    = AssetStatus.Storage,
        };
        var asset10 = new Asset
        {
            Id        = 10,
            AssetTag  = "WS-0006",
            MakeModel = "HP ZBook Fury 16 G10",
            Category  = AssetCategory.Workstation,
            Status    = AssetStatus.Storage,
        };
        var asset11 = new Asset
        {
            Id        = 11,
            AssetTag  = "PER-0005",
            MakeModel = "Dell UltraSharp 24\" U2422H",
            Category  = AssetCategory.Peripheral,
            Status    = AssetStatus.Storage,
        };
        var asset12 = new Asset
        {
            Id        = 12,
            AssetTag  = "PER-0006",
            MakeModel = "Microsoft Surface Pro 10",
            Category  = AssetCategory.Peripheral,
            Status    = AssetStatus.Storage,
        };

        // In-Repair assets
        var asset13 = new Asset
        {
            Id        = 13,
            AssetTag  = "WS-0007",
            MakeModel = "Apple MacBook Air 13\" M2",
            Category  = AssetCategory.Workstation,
            Status    = AssetStatus.InRepair,
        };
        var asset14 = new Asset
        {
            Id        = 14,
            AssetTag  = "PER-0007",
            MakeModel = "Lenovo ThinkVision T27p-30",
            Category  = AssetCategory.Peripheral,
            Status    = AssetStatus.InRepair,
        };
        var asset15 = new Asset
        {
            Id        = 15,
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
            Id                    = 1,
            Title                 = "Screen flickering on secondary monitor",
            Description           = "My Dell UltraSharp monitor has been flickering intermittently "  +
                                    "since yesterday afternoon. The issue occurs roughly every 10 "   +
                                    "minutes and lasts for about 5 seconds. DisplayPort cable has "   +
                                    "been re-seated but the problem persists.",
            Category              = TicketCategory.Hardware,
            Priority              = TicketPriority.Low,
            Status                = TicketStatus.Open,
            CreatedAt             = DateTime.UtcNow.AddDays(-3),
            RequesterEmployeeId   = emp1.Id,
            RequesterEmployee     = emp1,
            RelatedAssetId        = asset5.Id,
            RelatedAsset          = asset5,
        };
        var ticket2 = new Ticket
        {
            Id                    = 2,
            Title                 = "Need Adobe Creative Cloud license",
            Description           = "The Design team requires an additional Adobe CC seat for the "   +
                                    "new contractor starting on Monday. Please provision a licence "   +
                                    "and configure it on workstation PER-0003.",
            Category              = TicketCategory.General,
            Priority              = TicketPriority.Medium,
            Status                = TicketStatus.Open,
            CreatedAt             = DateTime.UtcNow.AddDays(-1),
            RequesterEmployeeId   = emp3.Id,
            RequesterEmployee     = emp3,
        };
        var ticket3 = new Ticket
        {
            Id                    = 3,
            Title                 = "VPN connection drops frequently on remote sessions",
            Description           = "When working from home via the corporate VPN, the connection "   +
                                    "drops every 15–30 minutes, forcing a full re-authentication. "   +
                                    "The issue is reproducible on both Wi-Fi and Ethernet.",
            Category              = TicketCategory.Network,
            Priority              = TicketPriority.High,
            Status                = TicketStatus.Open,
            CreatedAt             = DateTime.UtcNow.AddDays(-2),
            RequesterEmployeeId   = emp5.Id,
            RequesterEmployee     = emp5,
        };

        // In-progress tickets — assigned to a staff member
        var ticket4 = new Ticket
        {
            Id                    = 4,
            Title                 = "Keyboard unresponsive after Windows update",
            Description           = "Following the latest cumulative Windows Update (KB5034441), "    +
                                    "the built-in keyboard on WS-0002 stopped responding on cold "    +
                                    "boot. External USB keyboard works fine. Rolled back driver "     +
                                    "with no improvement.",
            Category              = TicketCategory.Hardware,
            Priority              = TicketPriority.Medium,
            Status                = TicketStatus.InProgress,
            CreatedAt             = DateTime.UtcNow.AddDays(-5),
            RequesterEmployeeId   = emp2.Id,
            RequesterEmployee     = emp2,
            AssignedStaffId       = helpdeskStaff.Id,
            AssignedStaff         = helpdeskStaff,
            RelatedAssetId        = asset2.Id,
            RelatedAsset          = asset2,
        };
        var ticket5 = new Ticket
        {
            Id                    = 5,
            Title                 = "Network share permissions incorrect for Design team",
            Description           = "The \\\\fileserver\\Design share is returning 'Access Denied' "   +
                                    "for all Design department members since the AD group policy "     +
                                    "update on Tuesday. Marketing staff can still access the share.",
            Category              = TicketCategory.Network,
            Priority              = TicketPriority.Critical,
            Status                = TicketStatus.InProgress,
            CreatedAt             = DateTime.UtcNow.AddDays(-4),
            RequesterEmployeeId   = emp4.Id,
            RequesterEmployee     = emp4,
            AssignedStaffId       = adminStaff.Id,
            AssignedStaff         = adminStaff,
        };
        var ticket6 = new Ticket
        {
            Id                    = 6,
            Title                 = "Laptop battery drains in under 2 hours",
            Description           = "WS-0004 battery health has degraded significantly. Full charge "  +
                                    "provides less than 2 hours of usage despite the power plan being " +
                                    "set to 'Balanced'. Battery diagnostic reports 38% wear level.",
            Category              = TicketCategory.Hardware,
            Priority              = TicketPriority.High,
            Status                = TicketStatus.InProgress,
            CreatedAt             = DateTime.UtcNow.AddDays(-6),
            RequesterEmployeeId   = emp5.Id,
            RequesterEmployee     = emp5,
            AssignedStaffId       = helpdeskStaff.Id,
            AssignedStaff         = helpdeskStaff,
            RelatedAssetId        = asset4.Id,
            RelatedAsset          = asset4,
        };

        // Resolved tickets
        var ticket7 = new Ticket
        {
            Id                    = 7,
            Title                 = "Outlook not syncing emails",
            Description           = "Outlook 365 was stuck on 'Updating Inbox' for over 48 hours. "   +
                                    "Webmail worked correctly. Issue resolved by removing and "        +
                                    "re-adding the email account profile in Outlook.",
            Category              = TicketCategory.General,
            Priority              = TicketPriority.Low,
            Status                = TicketStatus.Resolved,
            CreatedAt             = DateTime.UtcNow.AddDays(-10),
            RequesterEmployeeId   = emp6.Id,
            RequesterEmployee     = emp6,
            AssignedStaffId       = helpdeskStaff.Id,
            AssignedStaff         = helpdeskStaff,
        };
        var ticket8 = new Ticket
        {
            Id                    = 8,
            Title                 = "Projector HDMI port not detecting signal",
            Description           = "The conference room projector (PER-0007) stopped detecting HDMI " +
                                    "input from laptops. HDMI cable and port on laptops confirmed "    +
                                    "working. Projector sent for repair — replacement sourced in "     +
                                    "the meantime.",
            Category              = TicketCategory.Hardware,
            Priority              = TicketPriority.Critical,
            Status                = TicketStatus.Resolved,
            CreatedAt             = DateTime.UtcNow.AddDays(-14),
            RequesterEmployeeId   = emp3.Id,
            RequesterEmployee     = emp3,
            AssignedStaffId       = adminStaff.Id,
            AssignedStaff         = adminStaff,
            RelatedAssetId        = asset14.Id,
            RelatedAsset          = asset14,
        };

        // Additional tickets to cover all Priority & Category combinations
        var ticket9 = new Ticket
        {
            Id                    = 9,
            Title                 = "New Contractor Onboarding Setup",
            Description           = "Please prepare the accounts and basic access for a new contractor starting next week. Standard access is needed.",
            Category              = TicketCategory.General,
            Priority              = TicketPriority.High,
            Status                = TicketStatus.Open,
            CreatedAt             = DateTime.UtcNow.AddDays(-1),
            RequesterEmployeeId   = emp1.Id,
            RequesterEmployee     = emp1,
        };
        var ticket10 = new Ticket
        {
            Id                    = 10,
            Title                 = "Office Access Card Not Working",
            Description           = "My access card is completely dead and I cannot enter the building. I am currently stuck at the front desk.",
            Category              = TicketCategory.General,
            Priority              = TicketPriority.Critical,
            Status                = TicketStatus.InProgress,
            CreatedAt             = DateTime.UtcNow.AddHours(-2),
            RequesterEmployeeId   = emp2.Id,
            RequesterEmployee     = emp2,
            AssignedStaffId       = adminStaff.Id,
            AssignedStaff         = adminStaff,
        };
        var ticket11 = new Ticket
        {
            Id                    = 11,
            Title                 = "Guest Wi-Fi Password Request",
            Description           = "I have a client coming in next Friday. What is the current guest Wi-Fi password?",
            Category              = TicketCategory.Network,
            Priority              = TicketPriority.Low,
            Status                = TicketStatus.Resolved,
            CreatedAt             = DateTime.UtcNow.AddDays(-8),
            RequesterEmployeeId   = emp4.Id,
            RequesterEmployee     = emp4,
            AssignedStaffId       = NetworkEng.Id,
            AssignedStaff         = NetworkEng,
        };
        var ticket12 = new Ticket
        {
            Id                    = 12,
            Title                 = "Intranet Portal Loading Slowly",
            Description           = "The internal HR portal is taking over a minute to load when connected via the office network.",
            Category              = TicketCategory.Network,
            Priority              = TicketPriority.Medium,
            Status                = TicketStatus.Open,
            CreatedAt             = DateTime.UtcNow.AddDays(-2),
            RequesterEmployeeId   = emp6.Id,
            RequesterEmployee     = emp6,
        };
        var ticket13 = new Ticket
        {
            Id                    = 13,
            Title                 = "Update Notepad++ to latest version",
            Description           = "Can we get the latest version of Notepad++ installed on my workstation? There is a new plugin I need to use.",
            Category              = TicketCategory.Software,
            Priority              = TicketPriority.Low,
            Status                = TicketStatus.Open,
            CreatedAt             = DateTime.UtcNow.AddDays(-1),
            RequesterEmployeeId   = emp3.Id,
            RequesterEmployee     = emp3,
        };
        var ticket14 = new Ticket
        {
            Id                    = 14,
            Title                 = "Excel Macro Security Warning",
            Description           = "I keep getting a security warning every time I open the monthly finance report in Excel. Can this be disabled?",
            Category              = TicketCategory.Software,
            Priority              = TicketPriority.Medium,
            Status                = TicketStatus.InProgress,
            CreatedAt             = DateTime.UtcNow.AddDays(-3),
            RequesterEmployeeId   = emp5.Id,
            RequesterEmployee     = emp5,
            AssignedStaffId       = helpdeskStaff.Id,
            AssignedStaff         = helpdeskStaff,
        };
        var ticket15 = new Ticket
        {
            Id                    = 15,
            Title                 = "Visual Studio License Expired",
            Description           = "My Visual Studio Enterprise license seems to have expired and I can no longer compile the main project.",
            Category              = TicketCategory.Software,
            Priority              = TicketPriority.High,
            Status                = TicketStatus.InProgress,
            CreatedAt             = DateTime.UtcNow.AddHours(-10),
            RequesterEmployeeId   = emp1.Id,
            RequesterEmployee     = emp1,
            AssignedStaffId       = adminStaff.Id,
            AssignedStaff         = adminStaff,
        };
        var ticket16 = new Ticket
        {
            Id                    = 16,
            Title                 = "Core CRM Application is Down",
            Description           = "The sales CRM is completely inaccessible. It shows a 502 Bad Gateway error. Nobody on the floor can work.",
            Category              = TicketCategory.Software,
            Priority              = TicketPriority.Critical,
            Status                = TicketStatus.Open,
            CreatedAt             = DateTime.UtcNow.AddMinutes(-30),
            RequesterEmployeeId   = emp6.Id,
            RequesterEmployee     = emp6,
        };

        context.Tickets.AddRange(
            ticket1, ticket2, ticket3, ticket4,
            ticket5, ticket6, ticket7, ticket8,
            ticket9, ticket10, ticket11, ticket12,
            ticket13, ticket14, ticket15, ticket16);

        // ── 5. Knowledge Articles ─────────────────────────────────────────────
        var article1 = new KnowledgeArticle
        {
            Id             = 1,
            Title          = "Troubleshooting Docking Station Displays",
            Content        = "If the external monitors connected via the docking station are not detected, try power cycling the dock and then reconnecting the USB-C cable.",
            LinkedCategory = TicketCategory.Hardware,
            AuthorStaffId  = adminStaff.Id,
            AuthorStaff    = adminStaff,
            LastUpdated    = DateTime.UtcNow
        };
        var article2 = new KnowledgeArticle
        {
            Id             = 2,
            Title          = "Resetting Cisco VPN Adapters",
            Content        = "When the VPN adapter gets stuck in 'Connecting' state, go to Network Connections, disable the Cisco AnyConnect Virtual Miniport Adapter, and re-enable it.",
            LinkedCategory = TicketCategory.Network,
            AuthorStaffId  = adminStaff.Id,
            AuthorStaff    = adminStaff,
            LastUpdated    = DateTime.UtcNow
        };
        var article3 = new KnowledgeArticle
        {
            Id             = 3,
            Title          = "Clearing Outlook Cache",
            Content        = "If Outlook is slow or stuck syncing, close Outlook, navigate to %localappdata%\\Microsoft\\Outlook, and rename the OST file to .old. Restart Outlook.",
            LinkedCategory = TicketCategory.General,
            AuthorStaffId  = adminStaff.Id,
            AuthorStaff    = adminStaff,
            LastUpdated    = DateTime.UtcNow
        };

        context.KnowledgeArticles.AddRange(article1, article2, article3);
    }
}
