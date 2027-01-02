using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WingetGUIInstaller.Contracts;
using WingetGUIInstaller.Enums;
using WingetGUIInstaller.Models;

namespace WingetGUIInstaller.ViewModels;

public partial class PackageTagViewModel(string tag, INavigationService<NavigationItemKey> navigationService) : ObservableObject
{
    private readonly INavigationService<NavigationItemKey> _navigationService = navigationService;

    [ObservableProperty]
    public partial string TagName { get; set; } = tag;

    [RelayCommand]
    private void GoToTagSearch()
    {
        _navigationService.Navigate(NavigationItemKey.Search, args: new SearchArguments(TagName));
    }
}
