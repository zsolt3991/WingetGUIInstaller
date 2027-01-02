using System.Text.Json;
using CommunityToolkit.Common.Extensions;
using CommunityToolkit.Helpers;
using Microsoft.Extensions.Logging;
using WingetGUIInstaller.Constants;

namespace WingetGUIInstaller.Services;

public class ExclusionsManager(ISettingsStorageHelper<string> configurationStore, ILogger<ExclusionsManager> logger)
{
    private readonly ISettingsStorageHelper<string> _configurationStore = configurationStore;
    private readonly ILogger<ExclusionsManager> _logger = logger;
    private List<string>? _excludedPackageIds;
    private List<string>? _excludedPackageSources;

    public bool ExcludedPackagesEnabled => _configurationStore
        .GetValueOrDefault(ConfigurationPropertyKeys.ExcludedPackagesEnabled, ConfigurationPropertyKeys.ExcludedPackagesEnabledDefaultValue);

    public bool ExcludePackagesWithoutSourceEnabled => _configurationStore
        .GetValueOrDefault(ConfigurationPropertyKeys.ExcludePackagesWithoutSource, ConfigurationPropertyKeys.ExcludePackagesWithoutSourceDefaultValue);

    public bool ExcludedPackageSourcesEnabled => _configurationStore
        .GetValueOrDefault(ConfigurationPropertyKeys.PackageSourceFilteringEnabled, ConfigurationPropertyKeys.PackageSourceFilteringEnabledDefaultValue);

    internal PackageExclusionContext CreatePackageExclusionContext()
    {
        return new PackageExclusionContext(
            ExcludePackagesWithoutSourceEnabled,
            ExcludedPackageSourcesEnabled,
            ExcludedPackagesEnabled,
            source => IsPackageSourceExcluded(source, true),
            packageId => IsPackageExcluded(packageId, true));
    }

    public bool AddPackageExclusion(string exclusionId)
    {
        List<string> excludedPackageIds = _excludedPackageIds ??= LoadPackageExclusionList();
        if (!excludedPackageIds.Contains(exclusionId))
        {
            _logger.LogInformation("Excluding package: {PackageId}", exclusionId);
            excludedPackageIds.Add(exclusionId);
            SavePackageExclusionList(excludedPackageIds);
            return true;
        }
        return false;
    }

    public bool RemovePackageExclusion(string exclusionId)
    {
        List<string> excludedPackageIds = _excludedPackageIds ??= LoadPackageExclusionList();
        if (excludedPackageIds.Contains(exclusionId))
        {
            _logger.LogInformation("Removing exclusion for package: {PackageId}", exclusionId);
            excludedPackageIds.Remove(exclusionId);
            SavePackageExclusionList(excludedPackageIds);
            return true;
        }
        return false;
    }

    public bool IsPackageExcluded(string exclusionId, bool overrideFeatureEnabled = false)
    {
        List<string> excludedPackageIds = _excludedPackageIds ??= LoadPackageExclusionList();
        if (excludedPackageIds.Contains(exclusionId))
        {
            return overrideFeatureEnabled || ExcludedPackagesEnabled;
        }
        return false;
    }

    public bool AddPackageSourceExclusion(string packageSourceName)
    {
        List<string> excludedPackageSources = _excludedPackageSources ??= LoadPackageSourceExclusionList();
        if (!excludedPackageSources.Contains(packageSourceName))
        {
            _logger.LogInformation("Excluding package source: {PackageSource}", packageSourceName);
            excludedPackageSources.Add(packageSourceName);
            SavePackageSourceExclusionList(excludedPackageSources);
            return true;
        }
        return false;
    }

    public bool RemovePackageSourceExclusion(string packageSourceName)
    {
        List<string> excludedPackageSources = _excludedPackageSources ??= LoadPackageSourceExclusionList();
        if (excludedPackageSources.Contains(packageSourceName))
        {
            _logger.LogInformation("Removing exclusion for package source: {PackageSource}", packageSourceName);
            excludedPackageSources.Remove(packageSourceName);
            SavePackageSourceExclusionList(excludedPackageSources);
            return true;
        }
        return false;
    }

    public bool IsPackageSourceExcluded(string packageSourceName, bool overrideFeatureEnabled = false)
    {
        List<string> excludedPackageSources = _excludedPackageSources ??= LoadPackageSourceExclusionList();
        if (excludedPackageSources.Contains(packageSourceName))
        {
            return overrideFeatureEnabled || ExcludedPackageSourcesEnabled;
        }
        return false;
    }

    private List<string> LoadPackageExclusionList()
    {
        string? storedIds = _configurationStore.GetValueOrDefault(ConfigurationPropertyKeys.ExcludedPackageIds,
            ConfigurationPropertyKeys.ExcludedPackageIdsDefaultValue);

        if (string.IsNullOrEmpty(storedIds))
        {
            return new List<string>();
        }

        return JsonSerializer.Deserialize<List<string>>(storedIds) ?? [];
    }

    private void SavePackageExclusionList(List<string> exclusionList)
    {
        string idsToStore = JsonSerializer.Serialize(exclusionList);
        _configurationStore.Save(ConfigurationPropertyKeys.ExcludedPackageIds, idsToStore);
    }

    private List<string> LoadPackageSourceExclusionList()
    {
        string? storedSources = _configurationStore.GetValueOrDefault(ConfigurationPropertyKeys.DisabledPackageSources,
            ConfigurationPropertyKeys.DisabledPackageSourcesDefaultValue);

        if (string.IsNullOrEmpty(storedSources))
        {
            return new List<string>();
        }

        return JsonSerializer.Deserialize<List<string>>(storedSources) ?? [];
    }

    private void SavePackageSourceExclusionList(List<string> packageSources)
    {
        string sourcesToStore = JsonSerializer.Serialize(packageSources);
        _configurationStore.Save(ConfigurationPropertyKeys.DisabledPackageSources, sourcesToStore);
    }
}
