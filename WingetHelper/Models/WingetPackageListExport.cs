namespace WingetHelper.Models;

internal sealed class WingetPackageListExportData
{
    public DateTime CreationDate { get; set; }
    public PackageGroupExportData[] Sources { get; set; } = [];
    public string WinGetVersion { get; set; } = string.Empty;
}

internal sealed class PackageGroupExportData
{
    public PackageExportData[] Packages { get; set; } = [];
    public PackageSourceExportData SourceDetails { get; set; } = new();
}

internal sealed class PackageSourceExportData
{
    public string Argument { get; set; } = string.Empty;
    public string Identifier { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}

internal sealed class PackageExportData
{
    public string PackageIdentifier { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Channel { get; set; } = string.Empty;
    public string Scope { get; set; } = string.Empty;
}

