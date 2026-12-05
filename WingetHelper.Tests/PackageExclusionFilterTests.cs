using WingetGUIInstaller.Services;
using WingetHelper.Models;

namespace WingetHelper.Tests;

public class PackageExclusionFilterTests
{
    [Theory]
    [InlineData(true, false, true, true)]
    [InlineData(false, true, true, true)]
    [InlineData(false, false, false, false)]
    public void ShouldExclude_AppliesPackageIdExclusionAfterSourceChecks(
        bool excludePackagesWithoutSource,
        bool sourceFilteringEnabled,
        bool packageFilteringEnabled,
        bool expected)
    {
        var excluded = PackageExclusionFilter.ShouldExclude(
            new WingetPackageEntry { Id = "Contoso.Blocked", Source = "winget" },
            CreateContext(excludePackagesWithoutSource, sourceFilteringEnabled, packageFilteringEnabled),
            ignoreSourceExclusion: false,
            ignorePackageExclusion: false);

        Assert.Equal(expected, excluded);
    }

    private static PackageExclusionContext CreateContext(
        bool excludePackagesWithoutSource,
        bool sourceFilteringEnabled,
        bool packageFilteringEnabled)
    {
        return new PackageExclusionContext(
            excludePackagesWithoutSource,
            sourceFilteringEnabled,
            packageFilteringEnabled,
            source => source == "other-source",
            packageId => packageId == "Contoso.Blocked");
    }
}
