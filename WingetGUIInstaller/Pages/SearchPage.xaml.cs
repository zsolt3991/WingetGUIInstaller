using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.WinUI.Collections;
using Microsoft.UI.Xaml.Controls;
using WingetGUIInstaller.Utils;
using WingetGUIInstaller.ViewModels;

namespace WingetGUIInstaller.Pages;

[NavigationKey(Enums.NavigationItemKey.Search)]
public sealed partial class SearchPage : Page
{
    private readonly Dictionary<string, SortDirection?> _sortDirections;
    public SearchPageViewModel ViewModel { get; }

    public SearchPage()
    {
        InitializeComponent();
        DataContext = ViewModel = Ioc.Default.GetRequiredService<SearchPageViewModel>();
        _sortDirections = new Dictionary<string, SortDirection?>
        {
            {nameof(WingetPackageViewModel.Name), null },
            {nameof(WingetPackageViewModel.Id), null },
            {nameof(WingetPackageViewModel.Source), null }
        };
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "Parameters are required by the event handler delegate.")]
    private void NameColumnHeader_Tapped(object sender, Microsoft.UI.Xaml.Input.TappedRoutedEventArgs e)
    {
        CollectionSorting(nameof(WingetPackageViewModel.Name));
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "Parameters are required by the event handler delegate.")]
    private void IdColumnHeader_Tapped(object sender, Microsoft.UI.Xaml.Input.TappedRoutedEventArgs e)
    {
        CollectionSorting(nameof(WingetPackageViewModel.Id));
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "Parameters are required by the event handler delegate.")]
    private void SourceColumnHeader_Tapped(object sender, Microsoft.UI.Xaml.Input.TappedRoutedEventArgs e)
    {
        CollectionSorting(nameof(WingetPackageViewModel.Source));
    }

    private void CollectionSorting(string fieldName)
    {
        foreach (string sortingField in _sortDirections.Keys)
        {
            if (sortingField != fieldName)
            {
                _sortDirections[sortingField] = null;
            }
        }

        _sortDirections[fieldName] = ViewModel.PackagesView.ApplySorting(fieldName, _sortDirections[fieldName]);
    }
}
