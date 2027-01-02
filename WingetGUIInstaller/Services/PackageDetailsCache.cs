using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using WingetHelper.Commands;
using WingetHelper.Models;
using WingetHelper.Services;

namespace WingetGUIInstaller.Services;

public sealed class PackageDetailsCache(ILogger<PackageDetailsCache> logger, ICommandExecutor commandExecutor,
    ConsoleOutputCache consoleBuffer)
{
    private const int DetailsCacheSize = 5;
    private static readonly TimeSpan CacheValidityTreshold = TimeSpan.FromMinutes(5);
    private readonly ConcurrentQueue<QueueElement> _packageDetailsCache = new ConcurrentQueue<QueueElement>();
    private readonly ILogger<PackageDetailsCache> _logger = logger;
    private readonly ICommandExecutor _commandExecutor = commandExecutor;
    private readonly ConsoleOutputCache _consoleBuffer = consoleBuffer;

    public async Task<WingetPackageDetails?> GetPackageDetails(string packageId, bool forceReload = false)
    {
        QueueElement? cachedPackage = _packageDetailsCache.FirstOrDefault(p => p.PackageId == packageId);
        if (cachedPackage is not null)
        {
            if (forceReload || DateTimeOffset.UtcNow.Subtract(CacheValidityTreshold) >= cachedPackage.LastUpdated)
            {
                _logger.LogInformation("Package details refresh required. Force: {Force}", forceReload);
                return await LoadPackageDetailsAsync(packageId);
            }
            else
            {
                return cachedPackage.PackageDetails;
            }
        }

        return await LoadPackageDetailsAsync(packageId);
    }

    private async Task<WingetPackageDetails?> LoadPackageDetailsAsync(string packageId)
    {
        WingetCommandMetadata<WingetPackageDetails?> detailsCommand = PackageCommands.GetPackageDetails(packageId)
           .ConfigureOutputListener(_consoleBuffer.IngestMessage);
        WingetPackageDetails? details = await _commandExecutor.ExecuteCommandAsync(detailsCommand);

        if (details is null)
        {
            _logger.LogWarning("No package details for packageId: {PackageId}", packageId);
           return null;
        }

        if (_packageDetailsCache.Count >= DetailsCacheSize)
        {
            QueueElement? cachedPackage = _packageDetailsCache.FirstOrDefault(p => p.PackageId == packageId);
            if (cachedPackage is not null)
            {
                _logger.LogInformation("Updating cached package details for packageId: {PackageId}", packageId);
                cachedPackage.PackageDetails = details;
                cachedPackage.LastUpdated = DateTimeOffset.UtcNow;
            }
            else
            {
                if (_packageDetailsCache.TryDequeue(out QueueElement? itemToRemove))
                {
                    _logger.LogInformation("Removed cached package details for packageId: {PackageId}", itemToRemove?.PackageId);
                }
                _packageDetailsCache.Enqueue(new QueueElement
                {
                    PackageId = packageId,
                    PackageDetails = details,
                    LastUpdated = DateTimeOffset.UtcNow
                });
                _logger.LogInformation("Added package details to cache for packageId: {PackageId}", packageId);
            }
        }
        else
        {
            _packageDetailsCache.Enqueue(new QueueElement
            {
                PackageId = packageId,
                PackageDetails = details,
                LastUpdated = DateTimeOffset.UtcNow
            });
            _logger.LogInformation("Added package details to cache for packageId: {PackageId}", packageId);
        }

        return details;
    }

    private sealed class QueueElement
    {
        public required string PackageId { get; init; }
        public DateTimeOffset LastUpdated { get; set; }
        public required WingetPackageDetails PackageDetails { get; set; }
    }
}
