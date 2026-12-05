using System;
using WingetHelper.Models;

namespace WingetGUIInstaller.Services;

internal static class PackageExclusionFilter
{
    internal static bool ShouldExclude(
        WingetPackageEntry package,
        PackageExclusionContext context,
        bool ignoreSourceExclusion,
        bool ignorePackageExclusion)
    {
        // Filter packages with no source
        if (!ignoreSourceExclusion &&
            context.ExcludePackagesWithoutSourceEnabled &&
            string.IsNullOrWhiteSpace(package.Source))
        {
            return true;
        }

        // Filter ignored sources
        if (!ignoreSourceExclusion &&
            context.ExcludedPackageSourcesEnabled &&
            context.IsPackageSourceExcluded(package.Source))
        {
            return true;
        }

        // Filter ignored packages
        if (!ignorePackageExclusion &&
            context.ExcludedPackagesEnabled &&
            context.IsPackageExcluded(package.Id))
        {
            return true;
        }

        return false;
    }
}
