using CommunityToolkit.Mvvm.ComponentModel;
using WingetHelper.Models;

namespace WingetGUIInstaller.ViewModels;

public sealed partial class WingetPackageSourceViewModel(WingetPackageSource packageSource, bool isEnabled = false) : ObservableObject
{
    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    [ObservableProperty]
    public partial string Name { get; set; } = packageSource.Name;

    [ObservableProperty]
    public partial string Argument { get; set; } = packageSource.Argument;

    [ObservableProperty]
    public partial bool IsEnabled { get; set; } = isEnabled;
}
