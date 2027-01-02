using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WingetGUIInstaller.Contracts;
using WingetGUIInstaller.Enums;
using WingetGUIInstaller.Models;

namespace WingetGUIInstaller.ViewModels;

public partial class PackageTagViewModel : ObservableObject
{
    private readonly INavigationService<NavigationItemKey> _navigationService;

    [ObservableProperty]
    public partial string TagName { get; set; }

    public PackageTagViewModel(string tag, INavigationService<NavigationItemKey> navigationService)
    {
        TagName = tag;
        _navigationService = navigationService;
    }

    [RelayCommand]
    private void GoToTagSearch()
    {
        _navigationService.Navigate(NavigationItemKey.Search, args: new SearchArguments(TagName));
    }
}
