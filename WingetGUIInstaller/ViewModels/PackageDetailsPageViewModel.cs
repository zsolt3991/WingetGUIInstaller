using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.UI.Dispatching;
using Windows.ApplicationModel.Resources;
using WingetGUIInstaller.Contracts;
using WingetGUIInstaller.Enums;
using WingetGUIInstaller.Messages;
using WingetGUIInstaller.Models;
using WingetGUIInstaller.Services;
using WingetGUIInstaller.Utils;
using WingetHelper.Enums;
using WingetHelper.Models;

namespace WingetGUIInstaller.ViewModels;

internal sealed partial class PackageDetailsPageViewModel(PackageManager packageManager, DispatcherQueue dispatcherQueue,
    ToastNotificationManager toastNotificationManager, PackageDetailsCache packageDetailsCache,
   IPackageDetailsViewModelFactory packageDetailsViewModelFactory) : ObservableObject
{
    private readonly PackageManager _packageManager = packageManager;
    private readonly DispatcherQueue _dispatcherQueue = dispatcherQueue;
    private readonly ToastNotificationManager _toastNotificationManager = toastNotificationManager;
    private readonly PackageDetailsCache _packageDetailsCache = packageDetailsCache;
    private readonly IPackageDetailsViewModelFactory _packageDetailsViewModelFactory = packageDetailsViewModelFactory;
    private readonly ResourceLoader _resourceLoader = ResourceLoader.GetForViewIndependentUse();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsInstallSupported))]
    [NotifyPropertyChangedFor(nameof(IsUpdateSupported))]
    [NotifyPropertyChangedFor(nameof(IsUninstallSupported))]
    public partial AvailableOperation AvailableOperation { get; set; }

    [ObservableProperty]
    public partial string LoadingText { get; set; }

    [ObservableProperty]
    public partial bool IsLoading { get; set; }

    [ObservableProperty]
    public partial PackageDetailsViewModel? PackageDetails { get; set; }

    public bool IsInstallSupported => AvailableOperation.HasFlag(AvailableOperation.Install);

    public bool IsUpdateSupported => AvailableOperation.HasFlag(AvailableOperation.Update);

    public bool IsUninstallSupported => AvailableOperation.HasFlag(AvailableOperation.Uninstall);

    public void UpdateData(PackageDetailsNavigationArgs packageDetails)
    {
        if (string.IsNullOrEmpty(packageDetails.PackageId))
        {
            throw new ArgumentException("Package ID must be provided.", nameof(packageDetails));
        }

        BackroundTaskUtils.RunInBackground(() => FetchPackageDetailsAsync(packageDetails.PackageId));
        AvailableOperation = packageDetails.AvailableOperation;
    }

    [RelayCommand]
    private async Task InstallPackageAsync(string packageId)
    {
        if (PackageDetails is not { } packageDetails)
        {
            return;
        }

        BackroundTaskUtils.RunInBackground(async () =>
        {
            _dispatcherQueue.TryEnqueue(() => IsLoading = true);
            WeakReferenceMessenger.Default.Send(new TopLevelNavigationAllowedMessage(false));

            bool installresult = await _packageManager.InstallPacakge(packageId, OnPackageInstallProgress);
            if (installresult)
            {
                AvailableOperation = AvailableOperation &= ~AvailableOperation.Install;
            }

            _toastNotificationManager.ShowPackageOperationStatus(packageDetails.PackageName, InstallOperation.Install, installresult);
            _dispatcherQueue.TryEnqueue(() =>
            {
                IsLoading = false;
                LoadingText = _resourceLoader.GetString("LoadingText");
            });
            WeakReferenceMessenger.Default.Send(new TopLevelNavigationAllowedMessage(true));
        });
    }

    [RelayCommand]
    private async Task UpgradePackageAsync(string packageId)
    {
        if (PackageDetails is not { } packageDetails)
        {
            return;
        }

        BackroundTaskUtils.RunInBackground(async () =>
        {
            _dispatcherQueue.TryEnqueue(() => IsLoading = true);
            WeakReferenceMessenger.Default.Send(new TopLevelNavigationAllowedMessage(false));

            bool upgradeResult = await _packageManager.UpgradePackage(packageId, OnPackageInstallProgress);
            if (upgradeResult)
            {
                AvailableOperation = AvailableOperation &= ~AvailableOperation.Update;
            }

            _toastNotificationManager.ShowPackageOperationStatus(packageDetails.PackageName, InstallOperation.Upgrade, upgradeResult);
            _dispatcherQueue.TryEnqueue(() =>
            {
                IsLoading = false;
                LoadingText = _resourceLoader.GetString("LoadingText");
            });
            WeakReferenceMessenger.Default.Send(new TopLevelNavigationAllowedMessage(true));
        });
    }

    [RelayCommand]
    private async Task UninstallPackageAsync(string packageId)
    {
        if (PackageDetails is not { } packageDetails)
        {
            return;
        }

        BackroundTaskUtils.RunInBackground(async () =>
        {
            _dispatcherQueue.TryEnqueue(() => IsLoading = true);
            WeakReferenceMessenger.Default.Send(new TopLevelNavigationAllowedMessage(false));

            bool uninstallResult = await _packageManager.RemovePackage(packageId, OnPackageInstallProgress);
            if (uninstallResult)
            {
                AvailableOperation = AvailableOperation &= ~AvailableOperation.Uninstall;
            }

            _toastNotificationManager.ShowPackageOperationStatus(packageDetails.PackageName, InstallOperation.Uninstall, uninstallResult);
            _dispatcherQueue.TryEnqueue(() =>
            {
                IsLoading = false;
                LoadingText = _resourceLoader.GetString("LoadingText");
            });
            WeakReferenceMessenger.Default.Send(new TopLevelNavigationAllowedMessage(true));
        });
    }


    private async Task FetchPackageDetailsAsync(string packageId)
    {
        _dispatcherQueue.TryEnqueue(() =>
        {
            LoadingText = _resourceLoader.GetString("LoadingText");
            IsLoading = true;
        });

        WingetPackageDetails? details = await _packageDetailsCache.GetPackageDetails(packageId);

        if (details is null)
        {
            _dispatcherQueue.TryEnqueue(() => IsLoading = false);
            return;
        }

        _dispatcherQueue.TryEnqueue(() =>
        {
            PackageDetails = _packageDetailsViewModelFactory.GetPackageDetailsViewModel(details);
            IsLoading = false;
        });
    }

    private void OnPackageInstallProgress(WingetProcessState progess)
    {
        _dispatcherQueue.TryEnqueue(() => LoadingText = _resourceLoader.GetString(progess.GetResourceKey()));
    }
}
