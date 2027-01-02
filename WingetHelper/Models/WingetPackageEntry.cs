namespace WingetHelper.Models;

public sealed class WingetPackageEntry
{
    public string Name { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Available { get; set; } = string.Empty;
    public string Source { get; set; } = string.Empty;
}
