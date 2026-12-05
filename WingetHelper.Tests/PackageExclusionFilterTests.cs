using WingetGUIInstaller.Services;
using WingetHelper.Models;

namespace WingetHelper.Tests;

public class PackageExclusionFilterTests
{
    [Fact]
    public void ShouldExclude_AppliesPackageIdExclusionWhenIgnoringEmptySources()
    {
        var excluded = PackageExclusionFilter.ShouldExclude(
            new WingetPackageEntry { Id = "Contoso.Blocked", Source = "winget" },
            CreateContext(ignoreEmptySourcesEnabled: true, sourceFilteringEnabled: false, packageFilteringEnabled: true),
            ignoreSourceExclusion: false,
            ignorePackageExclusion: false);

        Assert.True(excluded);
    }

    [Fact]
    public void ShouldExclude_AppliesPackageIdExclusionAfterNonMatchingSourceFilter()
    {
        var excluded = PackageExclusionFilter.ShouldExclude(
            new WingetPackageEntry { Id = "Contoso.Blocked", Source = "winget" },
            CreateContext(ignoreEmptySourcesEnabled: false, sourceFilteringEnabled: true, packageFilteringEnabled: true),
            ignoreSourceExclusion: false,
            ignorePackageExclusion: false);

        Assert.True(excluded);
    }

    [Fact]
    public void ShouldExclude_DoesNotApplyPackageIdExclusionWhenFeatureIsDisabled()
    {
        var excluded = PackageExclusionFilter.ShouldExclude(
            new WingetPackageEntry { Id = "Contoso.Blocked", Source = "winget" },
            CreateContext(ignoreEmptySourcesEnabled: false, sourceFilteringEnabled: false, packageFilteringEnabled: false),
            ignoreSourceExclusion: false,
            ignorePackageExclusion: false);

        Assert.False(excluded);
    }

    private static PackageExclusionContext CreateContext(
        bool ignoreEmptySourcesEnabled,
        bool sourceFilteringEnabled,
        bool packageFilteringEnabled)
    {
        return new PackageExclusionContext(
            ignoreEmptySourcesEnabled,
            sourceFilteringEnabled,
            packageFilteringEnabled,
            new HashSet<string> { "other-source" },
            new HashSet<string> { "Contoso.Blocked" });
    }
}
