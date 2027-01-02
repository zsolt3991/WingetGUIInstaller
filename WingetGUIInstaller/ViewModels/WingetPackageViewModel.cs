using CommunityToolkit.Mvvm.ComponentModel;
using WingetHelper.Models;

namespace WingetGUIInstaller.ViewModels;

public sealed partial class WingetPackageViewModel : ObservableObject
{
    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    [ObservableProperty]
    public partial string Name { get; set; }

    [ObservableProperty]
    public partial string Id { get; set; }

    [ObservableProperty]
    public partial string Version { get; set; }

    [ObservableProperty]
    public partial string Available { get; set; }

    [ObservableProperty]
    public partial string Source { get; set; }

    public WingetPackageViewModel(WingetPackageEntry packageEntry)
    {
        Available = packageEntry.Available;
        Id = packageEntry.Id;
        Name = packageEntry.Name;
        Source = packageEntry.Source;
        Version = packageEntry.Version;
        IsSelected = false;
    }
}
