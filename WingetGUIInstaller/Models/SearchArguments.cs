namespace WingetGUIInstaller.Models;

internal sealed class SearchArguments(string tagName)
{
    public string TagName { get; private set; } = tagName;
}
