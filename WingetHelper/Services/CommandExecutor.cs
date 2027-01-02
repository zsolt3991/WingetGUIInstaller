using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using WingetHelper.Commands;
using WingetHelper.Constants;

namespace WingetHelper.Services;

internal sealed class CommandExecutor : ICommandExecutor
{
    private readonly ILogger _logger;

    public CommandExecutor(ILogger<CommandExecutor> logger = default)
    {
        _logger = logger ?? NullLogger<CommandExecutor>.Instance;
    }

    public async Task<TResult> ExecuteCommandAsync<TResult>(WingetCommandMetadata<TResult> commandMetadata)
    {
        var commandId = Guid.NewGuid();

        ProcessStartInfo processStartInfo = BuildStartInfoFromMetadata(commandMetadata);
        if (processStartInfo.UseShellExecute)
        {
            string outputFile = Path.Combine(AppContext.BaseDirectory, commandId.ToString());
            var redirectArgs = new List<string> { ProcessConstants.PipeToFile, outputFile };
            redirectArgs.ForEach(arg => processStartInfo.ArgumentList.Add(arg));
        }

        if (commandMetadata.OutputListener != default)
        {
            string argumentsString = string.Join(" ", processStartInfo.ArgumentList.Skip(1));
            commandMetadata.OutputListener.Invoke(">>" + argumentsString);
            _logger.LogInformation("[{CommandId}] Executing command with arguments: {Arguments}", commandId, argumentsString);
        }

        try
        {
            using (var p = Process.Start(processStartInfo))
            {
                if (processStartInfo.RedirectStandardOutput)
                {
                    _logger.LogDebug("[{CommandId}] Decoding command output from stdout", commandId);
                    return await HandleOutputAsync(p.StandardOutput, commandMetadata).ConfigureAwait(false);
                }
                else
                {
                    if (!p.HasExited)
                    {
                        _logger.LogDebug("[{CommandId}] Waiting for command execution to complete", commandId);
                        p.WaitForExit(5_000);
                    }
                }
            }

            if (processStartInfo.UseShellExecute)
            {
                string outputFile = Path.Combine(AppContext.BaseDirectory, commandId.ToString());
                if (File.Exists(outputFile))
                {
                    using (StreamReader fileReader = File.OpenText(outputFile))
                    {
                        _logger.LogDebug("[{CommandId}] Decoding command output from file: {OutputFile}", commandId, outputFile);
                        return await HandleOutputAsync(fileReader, commandMetadata).ConfigureAwait(false);
                    }
                }
                else
                {
                    _logger.LogWarning("[{CommandId}] Output file: {OutputFile} is missing", commandId, outputFile);
                }
            }

            _logger.LogWarning("[{CommandId}] No response for command", commandId);
            return default;
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "[{CommandId}] Error executing command", commandId);
            return default;
        }
    }

    private static async Task<TResult> HandleOutputAsync<TResult>(StreamReader streamReader, WingetCommandMetadata<TResult> commandMetadata)
    {
        var response = new List<string>();
        while (!streamReader.EndOfStream)
        {
            string line = await streamReader.ReadLineAsync().ConfigureAwait(false);
            HandleReceivedLine(line, commandMetadata);
            response.Add(line);
        }
        if (commandMetadata.ResultDecoder != default)
        {
            return commandMetadata.ResultDecoder.Invoke(response);
        }
        else
        {
            return default;
        }
    }

    private static void HandleReceivedLine<TResult>(string line, WingetCommandMetadata<TResult> commandMetadata)
    {
        if (commandMetadata.ProgressMonitor != default)
        {
            string existingKey = DecodingConstants.ProcessStatesMap.Keys
                .FirstOrDefault(key => line.Contains(key, StringComparison.InvariantCultureIgnoreCase));
            if (existingKey != default)
            {
                commandMetadata.ProgressMonitor.Invoke(DecodingConstants.ProcessStatesMap[existingKey]);
            }
        }
        if (commandMetadata.OutputListener != default)
        {
            commandMetadata.OutputListener.Invoke(line);
        }
    }

    private static ProcessStartInfo BuildStartInfoFromMetadata<TResult>(WingetCommandMetadata<TResult> commandMetadata)
    {
        var processStartInfo = new ProcessStartInfo(ProcessConstants.ShellName)
        {
            CreateNoWindow = true,
            UseShellExecute = commandMetadata.AsAdministrator,
            RedirectStandardOutput = !commandMetadata.AsAdministrator,
            StandardOutputEncoding = commandMetadata.AsAdministrator ? default : Encoding.Default,
            Verb = commandMetadata.AsAdministrator ? ProcessConstants.RunAsUserCommand : string.Empty
        };

        processStartInfo.ArgumentList.Add(ProcessConstants.CommandPrefixArgument);
        processStartInfo.ArgumentList.Add(ProcessConstants.ExecutableName);
        foreach (string arg in commandMetadata.Arguments)
        {
            processStartInfo.ArgumentList.Add(arg);
        }
        return processStartInfo;
    }
}
