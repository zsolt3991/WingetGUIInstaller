using System;

namespace WingetGUIInstaller.Services;

internal static class PackageExclusionFilter
{
    internal static bool ShouldExclude(
        string packageId,
        string packageSource,
        bool ignoreSourceExclusion,
        bool ignorePackageExclusion,
        bool ignoreEmptyPackageSourcesEnabled,
        bool excludedPackageSourcesEnabled,
        bool excludedPackagesEnabled,
        Func<string, bool> isPackageSourceExcluded,
        Func<string, bool> isPackageExcluded)
    {
        // Filter packages with no source
        if (!ignoreSourceExclusion &&
            ignoreEmptyPackageSourcesEnabled &&
            string.IsNullOrWhiteSpace(packageSource))
        {
            return true;
        }

        // Filter ignored sources
        if (!ignoreSourceExclusion &&
            excludedPackageSourcesEnabled &&
            isPackageSourceExcluded(packageSource))
        {
            return true;
        }

        // Filter ignored packages
        if (!ignorePackageExclusion &&
            excludedPackagesEnabled &&
            isPackageExcluded(packageId))
        {
            return true;
        }

        return false;
    }
}
