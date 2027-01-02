using Microsoft.UI.Xaml.Media.Animation;
using WingetGUIInstaller.Enums;

namespace WingetGUIInstaller.Contracts;

public interface INavigationService<in TNavigationKey> where TNavigationKey : Enum
{
    void GoBack();
    void GoForward();
    void Navigate(TNavigationKey key, NavigationTransitionInfo? transitionInfo = null,
        object? args = null, NavigationStackMode navigationStackMode = NavigationStackMode.Add);
}
