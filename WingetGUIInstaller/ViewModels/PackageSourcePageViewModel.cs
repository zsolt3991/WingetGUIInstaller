using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using CommunityToolkit.Common.Extensions;
using CommunityToolkit.Helpers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CommunityToolkit.WinUI.Collections;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Dispatching;
using WingetGUIInstaller.Constants;
using WingetGUIInstaller.Messages;
using WingetGUIInstaller.Services;
using WingetGUIInstaller.Utils;
using WingetHelper.Models;

namespace WingetGUIInstaller.ViewModels;

public sealed partial class PackageSourcePageViewModel : ObservableObject
{
    private readonly DispatcherQueue _dispatcherQueue;
    private readonly PackageSourceManager _packageSourceManager;
    private readonly PackageSourceCache _packageSourceCache;
    private readonly ILogger<PackageSourcePageViewModel> _logger;
    private readonly ExclusionsManager _exclusionsManager;
    private readonly ISettingsStorageHelper<string> _configurationStore;
    private readonly ObservableCollection<WingetPackageSourceViewModel> _packageSources;
    private bool? _excludePackagesWithoutSourceEnabled;
    private bool? _packageSourceFilteringEnabled;

    [ObservableProperty]
    public partial AdvancedCollectionView PackageSourcesView { get; set; }

    [ObservableProperty]
    public partial string NewPackageSourceName { get; set; }

    [ObservableProperty]
    public partial string NewPackageSourceUrl { get; set; }

    [ObservableProperty]
    public partial string FilterText { get; set; }

    [ObservableProperty]
    public partial bool IsLoading { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedCount))]
    [NotifyPropertyChangedFor(nameof(IsSomethingSelected))]
    [NotifyCanExecuteChangedFor(nameof(RemoveSelectedPackageSourcesCommand))]
    public partial WingetPackageSourceViewModel SelectedSource { get; set; }

    public PackageSourcePageViewModel(DispatcherQueue dispatcherQueue, PackageSourceManager packageSourceManager,
        PackageSourceCache packageSourceCache, ExclusionsManager exclusionsManager,
        ISettingsStorageHelper<string> configurationStore, ILogger<PackageSourcePageViewModel> logger)
    {
        _dispatcherQueue = dispatcherQueue;
        _packageSourceManager = packageSourceManager;
        _packageSourceCache = packageSourceCache;
        _exclusionsManager = exclusionsManager;
        _configurationStore = configurationStore;
        _logger = logger;
        _packageSources = new ObservableCollection<WingetPackageSourceViewModel>();
        _packageSources.CollectionChanged += PackageSources_CollectionChanged;
        PackageSourcesView = new AdvancedCollectionView(_packageSources, true);
        PackageSourcesView.ApplySorting(nameof(WingetPackageSourceViewModel.Name), null);

        BackroundTaskUtils.RunInBackground(() => LoadPackageSourcesAsync());
    }

    public bool PackageSourceFilteringEnabled
    {
        get => _packageSourceFilteringEnabled ??= _configurationStore
            .GetValueOrDefault(ConfigurationPropertyKeys.PackageSourceFilteringEnabled, ConfigurationPropertyKeys.PackageSourceFilteringEnabledDefaultValue);
        set
        {
            if (SetProperty(ref _packageSourceFilteringEnabled, value))
            {
                _configurationStore.Save(ConfigurationPropertyKeys.PackageSourceFilteringEnabled, value);
                WeakReferenceMessenger.Default.Send(new FilterSourcesStatusChangedMessage(value));
            }
        }
    }

    public bool ExcludePackagesWithoutSourceEnabled
    {
        get => _excludePackagesWithoutSourceEnabled ??= _configurationStore
           .GetValueOrDefault(ConfigurationPropertyKeys.ExcludePackagesWithoutSource, ConfigurationPropertyKeys.ExcludePackagesWithoutSourceDefaultValue);
        set
        {
            if (SetProperty(ref _excludePackagesWithoutSourceEnabled, value))
            {
                _configurationStore.Save(ConfigurationPropertyKeys.ExcludePackagesWithoutSource, value);
                WeakReferenceMessenger.Default.Send(new IgnoreEmptySourcesStatusChangedMessage(value));
            }
        }
    }

    public int SelectedCount => _packageSources.Any(p => p.IsSelected) ?
        _packageSources.Count(p => p.IsSelected) : SelectedSource != default ? 1 : 0;

    public bool IsSomethingSelected => SelectedCount > 0;

    [RelayCommand]
    private async Task RefreshPackageSourceList()
    {
        BackroundTaskUtils.RunInBackground(() => LoadPackageSourcesAsync(true));
    }

    [RelayCommand]
    private async Task AddPackageSourceAsync()
    {
        BackroundTaskUtils.RunInBackground(async () =>
        {
            if (string.IsNullOrEmpty(NewPackageSourceName) || string.IsNullOrEmpty(NewPackageSourceUrl))
            {
                return;
            }

            _dispatcherQueue.TryEnqueue(() => IsLoading = true);
            await _packageSourceManager.AddPackageSource(NewPackageSourceName, NewPackageSourceUrl);
            _dispatcherQueue.TryEnqueue(() => IsLoading = false);

            await LoadPackageSourcesAsync(true);
        });

    }

    [RelayCommand(CanExecute = nameof(IsSomethingSelected))]
    private async Task RemoveSelectedPackageSourcesAsync()
    {
        BackroundTaskUtils.RunInBackground(async () =>
        {
            IEnumerable<string> sourceNames = GetSelectedPackageSourceNames();
            if (sourceNames.Any())
            {
                _dispatcherQueue.TryEnqueue(() => IsLoading = true);
                foreach (string sourceName in sourceNames)
                {
                    await _packageSourceManager.RemovePackageSource(sourceName);
                }
                _dispatcherQueue.TryEnqueue(() => IsLoading = false);

                await LoadPackageSourcesAsync(true);
            }
        });
    }

    partial void OnFilterTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            PackageSourcesView.ClearFiltering();
        }

        PackageSourcesView.ApplyFiltering<WingetPackageSourceViewModel>(packageSource =>
            packageSource.Name.Contains(value, StringComparison.InvariantCultureIgnoreCase)
            || packageSource.Argument.Contains(value, StringComparison.InvariantCultureIgnoreCase)
        );
    }

    private async Task LoadPackageSourcesAsync(bool forceReload = false)
    {
        _dispatcherQueue.TryEnqueue(() =>
        {
            _packageSources.Clear();
            IsLoading = true;
        });

        List<WingetPackageSource> wingetSources = await _packageSourceCache.GetAvailablePackageSources(forceReload);
        foreach (WingetPackageSource entry in wingetSources)
        {
            _dispatcherQueue.TryEnqueue(() => _packageSources.Add(
                new WingetPackageSourceViewModel(entry, !_exclusionsManager.IsPackageSourceExcluded(entry.Name, true))));
        }
        _dispatcherQueue.TryEnqueue(() => IsLoading = false);
    }

    private void PackageSources_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add && e.NewItems != default)
        {
            foreach (object item in e.NewItems)
            {
                if (item is WingetPackageSourceViewModel packageSourceViewModel)
                {
                    packageSourceViewModel.PropertyChanged += OnPackagePropertyChanged;
                }
            }
        }

        if ((e.Action == NotifyCollectionChangedAction.Remove || e.Action == NotifyCollectionChangedAction.Replace) && e.OldItems != default)
        {
            foreach (object item in e.OldItems)
            {
                if (item is WingetPackageSourceViewModel packageSourceViewModel)
                {
                    packageSourceViewModel.PropertyChanged -= OnPackagePropertyChanged;
                }
            }
        }

        OnPropertyChanged(nameof(SelectedCount));
    }

    private void OnPackagePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(WingetPackageSourceViewModel.IsSelected):
                OnPropertyChanged(nameof(SelectedCount));
                OnPropertyChanged(nameof(IsSomethingSelected));
                RemoveSelectedPackageSourcesCommand.NotifyCanExecuteChanged();
                break;
            case nameof(WingetPackageSourceViewModel.IsEnabled):
                UpdateEnabledPackageSourceList();
                break;
            default:
                break;
        }
    }

    private void UpdateEnabledPackageSourceList()
    {
        bool listChanged = false;
        foreach (string packageSource in _packageSources.Where(p => !p.IsEnabled).Select(p => p.Name))
        {
            listChanged |= _exclusionsManager.AddPackageSourceExclusion(packageSource);
            _logger.LogInformation("Adding {PackageSource} to package source filter blacklist", packageSource);
        }

        foreach (string packageSource in _packageSources.Where(p => p.IsEnabled).Select(p => p.Name))
        {
            listChanged |= _exclusionsManager.RemovePackageExclusion(packageSource);
            _logger.LogInformation("Removing {PackageSource} from package source filter blacklist", packageSource);
        }

        if (listChanged)
        {
            WeakReferenceMessenger.Default.Send(new FilterSourcesListUpdatedMessage(true));
        }
    }

    private IEnumerable<string> GetSelectedPackageSourceNames()
    {
        // Prioritize Selected Items
        if (_packageSources.Any(p => p.IsSelected))
        {
            return _packageSources.Where(p => p.IsSelected).Select(p => p.Name);
        }

        // Use the highlighted item if there is no selection
        if (SelectedSource != default)
        {
            return new List<string>() { SelectedSource.Name };
        }

        return new List<string>();
    }
}
