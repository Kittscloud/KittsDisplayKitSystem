using System.ComponentModel;

namespace KittsDisplayKitSystem;

public class Config
{
    /// <summary>
    /// Sends debug logs to console.
    /// </summary>
    [Description("Sends debug logs to console")]
    public bool Debug { get; set; } = false;
}