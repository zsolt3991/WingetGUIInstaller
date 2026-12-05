using WingetGUIInstaller.Services;
using WingetHelper.Models;

namespace WingetHelper.Tests;

public class PackageExclusionFilterTests
{
    private const string ExcludedSource = "excluded-source";
    private const string ExcludedPackageId = "Contoso.Blocked";

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void ShouldExclude_AppliesMissingSourceFilter(bool excludePackagesWithoutSource, bool expected)
    {
        var excluded = ShouldExclude(
            new WingetPackageEntry { Id = "Contoso.Allowed", Source = string.Empty },
            CreateContext(excludePackagesWithoutSource: excludePackagesWithoutSource));

        Assert.Equal(expected, excluded);
    }

    [Theory]
    [InlineData(true, ExcludedSource, true)]
    [InlineData(true, "winget", false)]
    [InlineData(false, ExcludedSource, false)]
    public void ShouldExclude_AppliesPackageSourceFilter(
        bool sourceFilteringEnabled,
        string source,
        bool expected)
    {
        var excluded = ShouldExclude(
            new WingetPackageEntry { Id = "Contoso.Allowed", Source = source },
            CreateContext(sourceFilteringEnabled: sourceFilteringEnabled));

        Assert.Equal(expected, excluded);
    }

    [Theory]
    [InlineData(true, ExcludedPackageId, false, false, true)]
    [InlineData(true, ExcludedPackageId, true, false, true)]
    [InlineData(true, ExcludedPackageId, false, true, true)]
    [InlineData(true, "Contoso.Allowed", false, false, false)]
    [InlineData(false, ExcludedPackageId, false, false, false)]
    public void ShouldExclude_AppliesPackageIdFilter(
        bool packageFilteringEnabled,
        string packageId,
        bool excludePackagesWithoutSource,
        bool sourceFilteringEnabled,
        bool expected)
    {
        var excluded = ShouldExclude(
            new WingetPackageEntry { Id = packageId, Source = "winget" },
            CreateContext(
                excludePackagesWithoutSource,
                sourceFilteringEnabled,
                packageFilteringEnabled));

        Assert.Equal(expected, excluded);
    }

    [Theory]
    [InlineData("", true, false)]
    [InlineData(ExcludedSource, false, true)]
    public void ShouldExclude_IgnoreSourceExclusionBypassesSourceFilters(
        string source,
        bool excludePackagesWithoutSource,
        bool sourceFilteringEnabled)
    {
        var excluded = ShouldExclude(
            new WingetPackageEntry { Id = "Contoso.Allowed", Source = source },
            CreateContext(excludePackagesWithoutSource, sourceFilteringEnabled),
            ignoreSourceExclusion: true);

        Assert.False(excluded);
    }

    [Fact]
    public void ShouldExclude_IgnorePackageExclusionBypassesPackageIdFilter()
    {
        var excluded = ShouldExclude(
            new WingetPackageEntry { Id = ExcludedPackageId, Source = "winget" },
            CreateContext(packageFilteringEnabled: true),
            ignorePackageExclusion: true);

        Assert.False(excluded);
    }

    private static bool ShouldExclude(
        WingetPackageEntry package,
        PackageExclusionContext context,
        bool ignoreSourceExclusion = false,
        bool ignorePackageExclusion = false)
    {
        return PackageExclusionFilter.ShouldExclude(
            package,
            context,
            ignoreSourceExclusion,
            ignorePackageExclusion);
    }

    private static PackageExclusionContext CreateContext(
        bool excludePackagesWithoutSource = false,
        bool sourceFilteringEnabled = false,
        bool packageFilteringEnabled = false)
    {
        return new PackageExclusionContext(
            excludePackagesWithoutSource,
            sourceFilteringEnabled,
            packageFilteringEnabled,
            source => source == ExcludedSource,
            packageId => packageId == ExcludedPackageId);
    }
}
