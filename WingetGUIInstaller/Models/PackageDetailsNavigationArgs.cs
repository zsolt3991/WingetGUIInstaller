using WingetGUIInstaller.Enums;

namespace WingetGUIInstaller.Models;

internal sealed class PackageDetailsNavigationArgs
{
    public required string PackageId { get; init; }
    public AvailableOperation AvailableOperation { get; set; }
}
