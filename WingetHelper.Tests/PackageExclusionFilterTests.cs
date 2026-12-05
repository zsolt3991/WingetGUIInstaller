using WingetGUIInstaller.Services;
using WingetHelper.Models;

namespace WingetHelper.Tests;

public class PackageExclusionFilterTests
{
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void ShouldExclude_AppliesPackageIdExclusionAfterSourceChecks(
        bool excludePackagesWithoutSource,
        bool sourceFilteringEnabled)
    {
        var excluded = PackageExclusionFilter.ShouldExclude(
            new WingetPackageEntry { Id = "Contoso.Blocked", Source = "winget" },
            CreateContext(excludePackagesWithoutSource, sourceFilteringEnabled, packageFilteringEnabled: true),
            ignoreSourceExclusion: false,
            ignorePackageExclusion: false);

        Assert.True(excluded);
    }

    [Fact]
    public void ShouldExclude_DoesNotApplyPackageIdExclusionWhenFeatureIsDisabled()
    {
        var excluded = PackageExclusionFilter.ShouldExclude(
            new WingetPackageEntry { Id = "Contoso.Blocked", Source = "winget" },
            CreateContext(excludePackagesWithoutSource: false, sourceFilteringEnabled: false, packageFilteringEnabled: false),
            ignoreSourceExclusion: false,
            ignorePackageExclusion: false);

        Assert.False(excluded);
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
