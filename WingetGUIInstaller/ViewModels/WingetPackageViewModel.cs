using CommunityToolkit.Mvvm.ComponentModel;
using WingetHelper.Models;

namespace WingetGUIInstaller.ViewModels;

public sealed partial class WingetPackageViewModel(WingetPackageEntry packageEntry) : ObservableObject
{
    [ObservableProperty]
    public partial bool IsSelected { get; set; } = false;

    [ObservableProperty]
    public partial string Name { get; set; } = packageEntry.Name;

    [ObservableProperty]
    public partial string Id { get; set; } = packageEntry.Id;

    [ObservableProperty]
    public partial string Version { get; set; } = packageEntry.Version;

    [ObservableProperty]
    public partial string Available { get; set; } = packageEntry.Available ?? string.Empty;

    [ObservableProperty]
    public partial string Source { get; set; } = packageEntry.Source;
}
