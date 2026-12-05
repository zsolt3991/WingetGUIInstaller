using System.Collections.Generic;

namespace WingetGUIInstaller.Services;

internal sealed record PackageExclusionContext(
    bool IgnoreEmptyPackageSourcesEnabled,
    bool ExcludedPackageSourcesEnabled,
    bool ExcludedPackagesEnabled,
    IReadOnlySet<string> ExcludedPackageSources,
    IReadOnlySet<string> ExcludedPackageIds);
