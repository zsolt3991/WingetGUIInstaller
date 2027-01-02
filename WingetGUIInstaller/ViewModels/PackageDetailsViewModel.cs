using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using WingetGUIInstaller.Contracts;
using WingetGUIInstaller.Enums;
using WingetHelper.Models;

namespace WingetGUIInstaller.ViewModels;

public sealed partial class PackageDetailsViewModel(WingetPackageDetails wingetPackageDetails, INavigationService<NavigationItemKey> navigationService) : ObservableObject
{
    [ObservableProperty]
    public partial string PackageName { get; set; } = wingetPackageDetails.Name;

    [ObservableProperty]
    public partial string PackageId { get; set; } = wingetPackageDetails.Id;

    [ObservableProperty]
    public partial string Moniker { get; set; } = wingetPackageDetails.Moniker;

    [ObservableProperty]
    public partial string Version { get; set; } = wingetPackageDetails.Version;

    [ObservableProperty]
    public partial string Publisher { get; set; } = wingetPackageDetails.Publisher;

    [ObservableProperty]
    public partial Uri PublisherURL { get; set; } = !string.IsNullOrEmpty(wingetPackageDetails.Publisher_Url) ? new Uri(wingetPackageDetails.Publisher_Url) : default;

    [ObservableProperty]
    public partial Uri PublisherSupportURL { get; set; } = !string.IsNullOrEmpty(wingetPackageDetails.Publisher_Support_Url) ? new Uri(wingetPackageDetails.Publisher_Support_Url) : default;

    [ObservableProperty]
    public partial string PackageAuthor { get; set; } = wingetPackageDetails.Author;

    [ObservableProperty]
    public partial Uri PackageURL { get; set; } = !string.IsNullOrEmpty(wingetPackageDetails.Homepage) ? new Uri(wingetPackageDetails.Homepage) : default;

    [ObservableProperty]
    public partial string License { get; set; } = wingetPackageDetails.License;

    [ObservableProperty]
    public partial Uri LicenseURL { get; set; } = !string.IsNullOrEmpty(wingetPackageDetails.License_Url) ? new Uri(wingetPackageDetails.License_Url) : default;

    [ObservableProperty]
    public partial Uri PrivacyURL { get; set; } = !string.IsNullOrEmpty(wingetPackageDetails.Privacy_Url) ? new Uri(wingetPackageDetails.Privacy_Url) : default;

    [ObservableProperty]
    public partial string Copyright { get; set; } = wingetPackageDetails.Copyright;

    [ObservableProperty]
    public partial Uri CopyrightURL { get; set; } = !string.IsNullOrEmpty(wingetPackageDetails.Copyright_Url) ? new Uri(wingetPackageDetails.Copyright_Url) : default;

    [ObservableProperty]
    public partial string Description { get; set; } = wingetPackageDetails.Description;

    [ObservableProperty]
    public partial string ReleaseNotes { get; set; } = wingetPackageDetails.Release_Notes;

    [ObservableProperty]
    public partial Uri ReleaseNotesUrl { get; set; } = !string.IsNullOrEmpty(wingetPackageDetails.Release_Notes_Url) ? new Uri(wingetPackageDetails.Release_Notes_Url) : default;

    [ObservableProperty]
    public partial ObservableCollection<PackageTagViewModel> Tags { get; set; } = wingetPackageDetails.Tags?.Count > 0
            ? new ObservableCollection<PackageTagViewModel>(
                wingetPackageDetails.Tags.Select(tag => new PackageTagViewModel(tag, navigationService)))
            : new ObservableCollection<PackageTagViewModel>();
}
