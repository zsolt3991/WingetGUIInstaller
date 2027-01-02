using CommunityToolkit.Mvvm.ComponentModel;
using WingetGUIInstaller.Enums;
using WingetGUIInstaller.Models;

namespace WingetGUIInstaller.ViewModels;

public sealed partial class RecommendedItemViewModel(RecommendedItem recommendedItem) : ObservableObject
{
    [ObservableProperty]
    public partial string Name { get; set; } = recommendedItem.Name;

    [ObservableProperty]
    public partial string Id { get; set; } = recommendedItem.Id;

    [ObservableProperty]
    public partial RecommendationGroupType Group { get; set; } = recommendedItem.Group;

    [ObservableProperty]
    public partial bool IsInstalled { get; set; } = false;

    [ObservableProperty]
    public partial bool IsSelected { get; set; } = false;

    [ObservableProperty]
    public partial bool HasUpdate { get; set; }
}
