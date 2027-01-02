using CommunityToolkit.Mvvm.ComponentModel;
using WingetGUIInstaller.Enums;
using WingetGUIInstaller.Models;

namespace WingetGUIInstaller.ViewModels;

public sealed partial class RecommendedItemViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string Name { get; set; }

    [ObservableProperty]
    public partial string Id { get; set; }

    [ObservableProperty]
    public partial RecommendationGroupType Group { get; set; }

    [ObservableProperty]
    public partial bool IsInstalled { get; set; }

    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    [ObservableProperty]
    public partial bool HasUpdate { get; set; }

    public RecommendedItemViewModel(RecommendedItem recommendedItem)
    {
        Name = recommendedItem.Name;
        Id = recommendedItem.Id;
        Group = recommendedItem.Group;
        IsInstalled = false;
        IsSelected = false;
    }
}
