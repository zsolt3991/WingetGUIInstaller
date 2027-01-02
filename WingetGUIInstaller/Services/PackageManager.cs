using Microsoft.Extensions.Logging;
using Windows.Storage;
using WingetHelper.Commands;
using WingetHelper.Enums;
using WingetHelper.Services;

namespace WingetGUIInstaller.Services;

public sealed class PackageManager
{
    private readonly ConsoleOutputCache _consoleBuffer;
    private readonly PackageCache _packageCache;
    private readonly ICommandExecutor _commandExecutor;
    private readonly ILogger<PackageManager> _logger;

    public PackageManager(ConsoleOutputCache consoleBuffer, PackageCache packageCache, ICommandExecutor commandExecutor,
        ILogger<PackageManager> logger)
    {
        _consoleBuffer = consoleBuffer;
        _packageCache = packageCache;
        _commandExecutor = commandExecutor;
        _logger = logger;
    }

    public async Task<bool> InstallPacakge(string packageId, Action<WingetProcessState> progressListener = default)
    {
        WingetCommandMetadata<bool> command = PackageCommands.InstallPackage(packageId)
            .ConfigureOutputListener(_consoleBuffer.IngestMessage);

        if (progressListener != default)
        {
            command.ConfigureProgressListener(progressListener);
        }

        _logger.LogInformation("Installing package: {PackageId}", packageId);
        bool result = await _commandExecutor.ExecuteCommandAsync(command);
        if (result)
        {
            _packageCache.InvalidateCache();
        }
        return result;
    }

    public async Task<bool> UpgradePackage(string packageId, Action<WingetProcessState> progressListener = default)
    {
        WingetCommandMetadata<bool> command = PackageCommands.UpgradePackage(packageId)
            .ConfigureOutputListener(_consoleBuffer.IngestMessage);

        if (progressListener != default)
        {
            command.ConfigureProgressListener(progressListener);
        }

        _logger.LogInformation("Upgrading package: {PackageId}", packageId);
        bool result = await _commandExecutor.ExecuteCommandAsync(command);
        if (result)
        {
            _packageCache.InvalidateCache();
        }
        return result;
    }

    public async Task<bool> RemovePackage(string packageId, Action<WingetProcessState> progressListener = default)
    {
        WingetCommandMetadata<bool> command = PackageCommands.UninstallPackage(packageId)
            .ConfigureOutputListener(_consoleBuffer.IngestMessage);

        if (progressListener != default)
        {
            command.ConfigureProgressListener(progressListener);
        }

        _logger.LogInformation("Removing package: {PackageId}", packageId);
        bool result = await _commandExecutor.ExecuteCommandAsync(command);
        if (result)
        {
            _packageCache.InvalidateCache();
        }
        return result;
    }

    public async Task ExportPackageList(StorageFile outputFile, bool exportVersions, string packageSourceFilter)
    {
        _logger.LogInformation("Exporting package list to: {OutputFile}", outputFile.Path);
        string sourceToExport = !string.IsNullOrEmpty(packageSourceFilter) ? packageSourceFilter : null;
        WingetCommandMetadata<object> command = PackageListCommands.ExportPackagesToFile(outputFile.Path, exportVersions, false, sourceToExport)
            .ConfigureOutputListener(_consoleBuffer.IngestMessage);
        await _commandExecutor.ExecuteCommandAsync(command);

    }

    public async Task ImportPackageList(StorageFile inputFile, bool importVersions, bool ignoreMissing)
    {
        _logger.LogInformation("Importing package list from: {InputFile}", inputFile.Path);
        WingetCommandMetadata<object> command = PackageListCommands.ImportPackagesFromFile(inputFile.Path, ignoreMissing, importVersions)
            .ConfigureOutputListener(_consoleBuffer.IngestMessage);
        await _commandExecutor.ExecuteCommandAsync(command);
    }
}
