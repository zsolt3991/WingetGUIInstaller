using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using WingetGUIInstaller.Contracts;
using WingetGUIInstaller.Enums;
using WingetHelper.Models;

namespace WingetGUIInstaller.ViewModels;

public sealed partial class PackageDetailsViewModel : ObservableObject
{
    [ObservableProperty]
    public partial string PackageName { get; set; }

    [ObservableProperty]
    public partial string PackageId { get; set; }

    [ObservableProperty]
    public partial string Moniker { get; set; }

    [ObservableProperty]
    public partial string Version { get; set; }

    [ObservableProperty]
    public partial string Publisher { get; set; }

    [ObservableProperty]
    public partial Uri PublisherURL { get; set; }

    [ObservableProperty]
    public partial Uri PublisherSupportURL { get; set; }

    [ObservableProperty]
    public partial string PackageAuthor { get; set; }

    [ObservableProperty]
    public partial Uri PackageURL { get; set; }

    [ObservableProperty]
    public partial string License { get; set; }

    [ObservableProperty]
    public partial Uri LicenseURL { get; set; }

    [ObservableProperty]
    public partial Uri PrivacyURL { get; set; }

    [ObservableProperty]
    public partial string Copyright { get; set; }

    [ObservableProperty]
    public partial Uri CopyrightURL { get; set; }

    [ObservableProperty]
    public partial string Description { get; set; }

    [ObservableProperty]
    public partial string ReleaseNotes { get; set; }

    [ObservableProperty]
    public partial Uri ReleaseNotesUrl { get; set; }

    [ObservableProperty]
    public partial ObservableCollection<PackageTagViewModel> Tags { get; set; }

    public PackageDetailsViewModel(WingetPackageDetails wingetPackageDetails, INavigationService<NavigationItemKey> navigationService)
    {
        PackageName = wingetPackageDetails.Name;
        PackageId = wingetPackageDetails.Id;
        Moniker = wingetPackageDetails.Moniker;
        Version = wingetPackageDetails.Version;
        Publisher = wingetPackageDetails.Publisher;
        PublisherURL = !string.IsNullOrEmpty(wingetPackageDetails.Publisher_Url) ? new Uri(wingetPackageDetails.Publisher_Url) : default;
        PublisherSupportURL = !string.IsNullOrEmpty(wingetPackageDetails.Publisher_Support_Url) ? new Uri(wingetPackageDetails.Publisher_Support_Url) : default;
        PackageAuthor = wingetPackageDetails.Author;
        PackageURL = !string.IsNullOrEmpty(wingetPackageDetails.Homepage) ? new Uri(wingetPackageDetails.Homepage) : default;
        Copyright = wingetPackageDetails.Copyright;
        CopyrightURL = !string.IsNullOrEmpty(wingetPackageDetails.Copyright_Url) ? new Uri(wingetPackageDetails.Copyright_Url) : default;
        License = wingetPackageDetails.License;
        LicenseURL = !string.IsNullOrEmpty(wingetPackageDetails.License_Url) ? new Uri(wingetPackageDetails.License_Url) : default;
        PrivacyURL = !string.IsNullOrEmpty(wingetPackageDetails.Privacy_Url) ? new Uri(wingetPackageDetails.Privacy_Url) : default;
        Description = wingetPackageDetails.Description;
        ReleaseNotes = wingetPackageDetails.Release_Notes;
        ReleaseNotesUrl = !string.IsNullOrEmpty(wingetPackageDetails.Release_Notes_Url) ? new Uri(wingetPackageDetails.Release_Notes_Url) : default;
        Tags = wingetPackageDetails.Tags?.Count > 0
            ? new ObservableCollection<PackageTagViewModel>(
                wingetPackageDetails.Tags.Select(tag => new PackageTagViewModel(tag, navigationService)))
            : new ObservableCollection<PackageTagViewModel>();
    }
}
