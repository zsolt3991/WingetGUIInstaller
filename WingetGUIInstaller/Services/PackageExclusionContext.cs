using System;
using System.Collections.Generic;

namespace WingetGUIInstaller.Services;

internal sealed record PackageExclusionContext(
    bool ExcludePackagesWithoutSourceEnabled,
    bool ExcludedPackageSourcesEnabled,
    bool ExcludedPackagesEnabled,
    Func<string, bool> IsPackageSourceExcluded,
    Func<string, bool> IsPackageExcluded);
