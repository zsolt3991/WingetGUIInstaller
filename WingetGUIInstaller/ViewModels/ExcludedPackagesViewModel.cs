using System.Collections.ObjectModel;
using CommunityToolkit.Common.Extensions;
using CommunityToolkit.Helpers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.WinUI.Collections;
using Microsoft.UI.Dispatching;
using Windows.ApplicationModel.Resources;
using WingetGUIInstaller.Constants;
using WingetGUIInstaller.Messages;
using WingetGUIInstaller.Services;
using WingetGUIInstaller.Utils;
using WingetHelper.Models;

namespace WingetGUIInstaller.ViewModels;

public sealed partial class ExcludedPackagesViewModel : ObservableObject
{
    private readonly ISettingsStorageHelper<string> _configurationStore;
    private readonly PackageCache _packageCache;
    private readonly DispatcherQueue _dispatcherQueue;
    private readonly ExclusionsManager _exclusionsManager;
    private readonly ObservableCollection<WingetPackageViewModel> _exclusions;
    private readonly ObservableCollection<WingetPackageViewModel> _excludables;
    private readonly ResourceLoader _resourceLoader = ResourceLoader.GetForViewIndependentUse();
    private bool? _excludedPackagesEnabled;

    [ObservableProperty]
    public partial bool IsLoading { get; set; }

    [ObservableProperty]
    public partial string LoadingText { get; set; }

    [ObservableProperty]
    public partial string FilterExcludedPackagesText { get; set; }

    [ObservableProperty]
    public partial string FilterExcludablePackagesText { get; set; }

    [ObservableProperty]
    public partial AdvancedCollectionView ExcludedPackagesCollection { get; set; }

    [ObservableProperty]
    public partial AdvancedCollectionView ExcludablePackagesCollection { get; set; }

    public ExcludedPackagesViewModel(ISettingsStorageHelper<string> configurationStore,
        PackageCache packageCache, DispatcherQueue dispatcherQueue, ExclusionsManager exclusionsManager)
    {
        _configurationStore = configurationStore;
        _packageCache = packageCache;
        _dispatcherQueue = dispatcherQueue;
        _exclusionsManager = exclusionsManager;
        LoadingText = _resourceLoader.GetString("LoadingText");
        _exclusions = new ObservableCollection<WingetPackageViewModel>();
        _excludables = new ObservableCollection<WingetPackageViewModel>();
        ExcludablePackagesCollection = new AdvancedCollectionView(_excludables, true);
        ExcludablePackagesCollection.ApplyDefaultPackageSort(_configurationStore);
        ExcludedPackagesCollection = new AdvancedCollectionView(_exclusions, true);
        ExcludedPackagesCollection.ApplyDefaultPackageSort(_configurationStore);
        _ = LoadExcludedPackagesAsync();
    }

    public bool ExcludedPackagesEnabled
    {
        get => _excludedPackagesEnabled ??= _configurationStore
            .GetValueOrDefault(ConfigurationPropertyKeys.ExcludedPackagesEnabled, ConfigurationPropertyKeys.ExcludedPackagesEnabledDefaultValue);
        set
        {
            if (SetProperty(ref _excludedPackagesEnabled, value))
            {
                _configurationStore.Save(ConfigurationPropertyKeys.ExcludedPackagesEnabled, value);
                WeakReferenceMessenger.Default.Send(new ExclusionStatusChangedMessage(value));
            }
        }
    }

    [RelayCommand]
    private async Task AddExcludedPackage(WingetPackageViewModel package)
    {
        if (_exclusionsManager.AddPackageExclusion(package.Id))
        {
            WeakReferenceMessenger.Default.Send(new ExclusionListUpdatedMessage(true));
            await RebuildListsAsync();
        }
    }

    [RelayCommand]
    private async Task RemoveExcludedPackage(WingetPackageViewModel package)
    {
        if (_exclusionsManager.RemovePackageExclusion(package.Id))
        {
            WeakReferenceMessenger.Default.Send(new ExclusionListUpdatedMessage(false));
            await RebuildListsAsync();
        }
    }

    private async Task LoadExcludedPackagesAsync()
    {
        _dispatcherQueue.TryEnqueue(() => IsLoading = true);
        await RebuildListsAsync();
        _dispatcherQueue.TryEnqueue(() => IsLoading = false);
    }

    private async Task RebuildListsAsync(bool forceRefresh = false)
    {
        List<WingetPackageEntry> packages = await _packageCache.GetInstalledPackages(forceReload: forceRefresh,
            ignorePackageExclusion: true);

        _exclusions.Clear();
        foreach (WingetPackageViewModel exclusion in packages
            .Where(package => _exclusionsManager.IsPackageExcluded(package.Id, true))
            .Select(package => new WingetPackageViewModel(package)))
        {
            _exclusions.Add(exclusion);
        }

        _excludables.Clear();
        foreach (WingetPackageViewModel excludable in packages
           .Where(package => !_exclusionsManager.IsPackageExcluded(package.Id, true))
           .Select(package => new WingetPackageViewModel(package)))
        {
            _excludables.Add(excludable);
        }
    }

    partial void OnFilterExcludedPackagesTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            ExcludedPackagesCollection.ClearFiltering();
        }

        ExcludedPackagesCollection.ApplyFiltering<WingetPackageViewModel>(package =>
            package.Name.Contains(value, StringComparison.InvariantCultureIgnoreCase)
            || package.Id.Contains(value, StringComparison.InvariantCultureIgnoreCase)
        );
    }

    partial void OnFilterExcludablePackagesTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            ExcludablePackagesCollection.ClearFiltering();
        }

        ExcludablePackagesCollection.ApplyFiltering<WingetPackageViewModel>(package =>
            package.Name.Contains(value, StringComparison.InvariantCultureIgnoreCase)
            || package.Id.Contains(value, StringComparison.InvariantCultureIgnoreCase)
        );
    }
}
