using WingetGUIInstaller.Services;
using WingetHelper.Models;

namespace WingetHelper.Tests;

public class PackageExclusionFilterTests
{
    private const string ExcludedSource = "excluded-source";
    private const string ExcludedPackageId = "Contoso.Blocked";

    public static IEnumerable<object[]> ExclusionCases
    {
        get
        {
            var sources = new[] { string.Empty, "   ", ExcludedSource, "winget" };
            var packageIds = new[] { ExcludedPackageId, "Contoso.Allowed" };
            var flags = new[] { false, true };

            foreach (var source in sources)
            foreach (var packageId in packageIds)
            foreach (var ignoreSourceExclusion in flags)
            foreach (var ignorePackageExclusion in flags)
            foreach (var excludePackagesWithoutSource in flags)
            foreach (var sourceFilteringEnabled in flags)
            foreach (var packageFilteringEnabled in flags)
            {
                var expected =
                    (!ignoreSourceExclusion &&
                     ((excludePackagesWithoutSource && string.IsNullOrWhiteSpace(source)) ||
                      (sourceFilteringEnabled && source == ExcludedSource))) ||
                    (!ignorePackageExclusion &&
                     packageFilteringEnabled &&
                     packageId == ExcludedPackageId);

                yield return new object[]
                {
                    source,
                    packageId,
                    ignoreSourceExclusion,
                    ignorePackageExclusion,
                    excludePackagesWithoutSource,
                    sourceFilteringEnabled,
                    packageFilteringEnabled,
                    expected
                };
            }
        }
    }

    [Theory]
    [MemberData(nameof(ExclusionCases))]
    public void ShouldExclude_RespectsAllFilterCombinations(
        string source,
        string packageId,
        bool ignoreSourceExclusion,
        bool ignorePackageExclusion,
        bool excludePackagesWithoutSource,
        bool sourceFilteringEnabled,
        bool packageFilteringEnabled,
        bool expected)
    {
        var context = new PackageExclusionContext(
            excludePackagesWithoutSource,
            sourceFilteringEnabled,
            packageFilteringEnabled,
            candidateSource => candidateSource == ExcludedSource,
            candidateId => candidateId == ExcludedPackageId);
        var package = new WingetPackageEntry { Id = packageId, Source = source };

        var excluded = PackageExclusionFilter.ShouldExclude(
            package,
            context,
            ignoreSourceExclusion,
            ignorePackageExclusion);

        Assert.Equal(expected, excluded);
    }
}
