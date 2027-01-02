#if !UNPACKAGED
using WingetGUIInstaller.Contracts;

namespace WingetGUIInstaller.Models;

internal sealed class GithubUpdateResponse(
    Version? updateVersion = null,
    string? changeLog = null,
    Uri? updateUri = null) : IUpdateResponse
{
    public Version? UpdateVersion { get; } = updateVersion;
    public string ChangeLog { get; } = changeLog ?? string.Empty;
    public bool IsUpdateAvailable { get; } = updateVersion != null && updateUri != null;
    public Uri? UpdateUri { get; } = updateUri;
}

#endif
