#if UNPACKAGED
using System.Diagnostics;
#endif
#if !UNPACKAGED
using Windows.Storage;
using Windows.System;
#endif
using WingetGUIInstaller.Constants;

namespace WingetGUIInstaller.Services;

internal static class LogStorageHelper
{
    private static readonly IApplicationDataProvider DataProvider = new ApplicationDataProvider();

    public static string GetLogFileDirectory()
    {
        return Path.Combine(DataProvider.GetApplicationData().LocalPath,
            LoggingConstants.AppLogsFolderName);
    }

    public static async Task OpenLogFileDirectory()
#if UNPACKAGED
    {
        await Task.Run(() =>
        {
            Process.Start("explorer.exe", GetLogFileDirectory());
        });
    }
#else
    {
        await Launcher.LaunchFolderAsync(await StorageFolder.GetFolderFromPathAsync(GetLogFileDirectory()));
    }
#endif
}
