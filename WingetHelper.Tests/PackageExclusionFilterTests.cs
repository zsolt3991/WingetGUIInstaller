using WingetHelper.Models;
using WingetGUIInstaller.Services;

namespace WingetHelper.Tests;

public class PackageExclusionFilterTests
{
    [Fact]
    public void ShouldExclude_AppliesPackageIdExclusionWhenIgnoringEmptySources()
    {
        var excluded = PackageExclusionFilter.ShouldExclude(
            new WingetPackageEntry { Id = "Contoso.Blocked", Source = "winget" },
            ignoreSourceExclusion: false,
            ignorePackageExclusion: false,
            ignoreEmptyPackageSourcesEnabled: true,
            excludedPackageSourcesEnabled: false,
            excludedPackagesEnabled: true,
            isPackageSourceExcluded: _ => false,
            isPackageExcluded: _ => true);

        Assert.True(excluded);
    }

    [Fact]
    public void ShouldExclude_AppliesPackageIdExclusionAfterNonMatchingSourceFilter()
    {
        var excluded = PackageExclusionFilter.ShouldExclude(
            new WingetPackageEntry { Id = "Contoso.Blocked", Source = "winget" },
            ignoreSourceExclusion: false,
            ignorePackageExclusion: false,
            ignoreEmptyPackageSourcesEnabled: false,
            excludedPackageSourcesEnabled: true,
            excludedPackagesEnabled: true,
            isPackageSourceExcluded: _ => false,
            isPackageExcluded: _ => true);

        Assert.True(excluded);
    }

    [Fact]
    public void ShouldExclude_DoesNotApplyPackageIdExclusionWhenFeatureIsDisabled()
    {
        var excluded = PackageExclusionFilter.ShouldExclude(
            new WingetPackageEntry { Id = "Contoso.Blocked", Source = "winget" },
            ignoreSourceExclusion: false,
            ignorePackageExclusion: false,
            ignoreEmptyPackageSourcesEnabled: false,
            excludedPackageSourcesEnabled: false,
            excludedPackagesEnabled: false,
            isPackageSourceExcluded: _ => false,
            isPackageExcluded: _ => true);

        Assert.False(excluded);
    }
}
