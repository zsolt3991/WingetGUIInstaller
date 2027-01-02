using Microsoft.UI.Xaml.Controls;

namespace WingetGUIInstaller.Contracts;

public interface IMultiLevelNavigationService<in TNavigationKey> : INavigationService<TNavigationKey> where TNavigationKey : Enum
{
    void AddNavigationLevel(Frame containerFrame);
    void RemoveNavigationLevel(Frame containerFrame);
    void ClearNavigationStack();
}
