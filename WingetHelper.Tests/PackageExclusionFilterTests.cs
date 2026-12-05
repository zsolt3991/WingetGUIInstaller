using WingetGUIInstaller.Services;
using WingetHelper.Models;

namespace WingetHelper.Tests;

public class PackageExclusionFilterTests
{
    [Theory]
    // Empty-source filtering is on; a non-empty source must not skip the matching package ID.
    [InlineData(true, false, true, true)]
    // Source filtering is on but this package's source is not excluded; its ID still matches.
    [InlineData(false, true, true, true)]
    // Package ID filtering is off, so the matching ID does not exclude the package.
    [InlineData(false, false, false, false)]
    public void ShouldExclude_RespectsEnabledFilters(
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
