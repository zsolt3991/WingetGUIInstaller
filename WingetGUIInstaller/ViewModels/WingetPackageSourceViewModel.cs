using CommunityToolkit.Mvvm.ComponentModel;
using WingetHelper.Models;

namespace WingetGUIInstaller.ViewModels;

public sealed partial class WingetPackageSourceViewModel : ObservableObject
{
    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    [ObservableProperty]
    public partial string Name { get; set; }

    [ObservableProperty]
    public partial string Argument { get; set; }

    [ObservableProperty]
    public partial bool IsEnabled { get; set; }

    public WingetPackageSourceViewModel(WingetPackageSource packageSource, bool isEnabled = false)
    {
        Name = packageSource.Name;
        Argument = packageSource.Argument;
        IsEnabled = isEnabled;
    }
}
