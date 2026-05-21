namespace ITAssetTicketingManager.Models;

/// <summary>Physical/logical category of an IT asset.</summary>
public enum AssetCategory
{
    Desktop,
    Laptop,
    Server,
    StorageDevice,
    Printer,
    Displays,
    Peripheral,
    SoftwareLicense,
    NetworkGear
}

/// <summary>Current lifecycle state of an asset.
/// Changes to this field are intercepted in DbContext.SaveChanges()
/// to automatically generate an <see cref="AssetHistoryLog"/> record.</summary>
public enum AssetStatus
{
    Deployed,
    InRepair,
    Storage,
    Retired
}

/// <summary>Functional category of a support ticket.
/// Also used to link Knowledge Articles to tickets.</summary>
public enum TicketCategory
{
    General,
    Hardware,
    Network,
    Software
}

/// <summary>Workflow state of a ticket.
/// The DataGridView row colour is driven by this value.</summary>
public enum TicketStatus
{
    Open,
    InProgress,
    Resolved
}

/// <summary>Level of urgency for a ticket.</summary>
public enum TicketPriority
{
    Low,
    Medium,
    High,
    Critical
}
