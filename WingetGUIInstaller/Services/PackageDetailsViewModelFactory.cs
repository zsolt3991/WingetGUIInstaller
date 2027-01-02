using Microsoft.Extensions.DependencyInjection;
using WingetGUIInstaller.Contracts;
using WingetGUIInstaller.ViewModels;
using WingetHelper.Models;

namespace WingetGUIInstaller.Services;

internal sealed class PackageDetailsViewModelFactory(IServiceProvider serviceProvider) : IPackageDetailsViewModelFactory
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    public PackageDetailsViewModel GetPackageDetailsViewModel(WingetPackageDetails packageDetails)
    {
        return ActivatorUtilities.CreateInstance<PackageDetailsViewModel>(_serviceProvider, packageDetails);
    }
}
