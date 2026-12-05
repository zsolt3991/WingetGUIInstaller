using System;
using WingetHelper.Models;

namespace WingetGUIInstaller.Services;

internal static class PackageExclusionFilter
{
    internal static bool ShouldExclude(
        WingetPackageEntry package,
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
            string.IsNullOrWhiteSpace(package.Source))
        {
            return true;
        }

        // Filter ignored sources
        if (!ignoreSourceExclusion &&
            excludedPackageSourcesEnabled &&
            isPackageSourceExcluded(package.Source))
        {
            return true;
        }

        // Filter ignored packages
        if (!ignorePackageExclusion &&
            excludedPackagesEnabled &&
            isPackageExcluded(package.Id))
        {
            return true;
        }

        return false;
    }
}
