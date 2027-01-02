# Agent guidance

## Format only files changed for the task

Do not run `dotnet format` in write mode over the entire solution. Pass only the files changed for the current task with `--include`; paths are relative to the workspace root.

For whitespace formatting:

```powershell
dotnet format whitespace .\WingetGUIInstaller.slnx --no-restore --include <changed-file-1> <changed-file-2>
```

For C# style and analyzer fixes, include suggestion-level diagnostics:

```powershell
dotnet format style .\WingetGUIInstaller.slnx --no-restore --severity info --include <changed-file-1> <changed-file-2>
```

Use the corresponding commands with `--verify-no-changes` to check formatting without editing files.

When changed code is behind `#if UNPACKAGED`, analyze it with `Configuration=Release_Unpackaged` and `Platform=x64`; the default formatter context may omit that code path. For example, set those environment variables in the formatter process and target only the affected files.

## Logging analyzer guidance

Do not blanket-fix CA1873 findings. For `LogDebug` calls, guard logging with `IsEnabled(LogLevel.Debug)`; do not add `IsEnabled` guards to `LogInformation` calls just to satisfy the analyzer. Do not convert all logging calls to `LoggerMessage` or source-generated logging.

## Build configurations

For app changes, validate both packaged and unpackaged configurations:

```powershell
dotnet build .\WingetGUIInstaller.slnx -c Release -p:Platform=x64 --no-restore
dotnet build .\WingetGUIInstaller.slnx -c Release_Unpackaged -p:Platform=x64 --no-restore
```

Review compiler and analyzer diagnostics from both builds in addition to `dotnet format`; formatting checks do not report every build warning (for example, CA1305). Distinguish existing warnings from those introduced by changed files.
