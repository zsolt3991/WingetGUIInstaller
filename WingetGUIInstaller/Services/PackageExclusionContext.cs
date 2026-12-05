using System;
using System.Collections.Generic;

namespace WingetGUIInstaller.Services;

internal sealed record PackageExclusionContext(
    bool IgnoreEmptyPackageSourcesEnabled,
    bool ExcludedPackageSourcesEnabled,
    bool ExcludedPackagesEnabled,
    Func<string, bool> IsPackageSourceExcluded,
    Func<string, bool> IsPackageExcluded);
