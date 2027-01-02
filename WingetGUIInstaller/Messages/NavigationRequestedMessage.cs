using CommunityToolkit.Mvvm.Messaging.Messages;
using WingetGUIInstaller.Enums;

namespace WingetGUIInstaller.Messages;

internal sealed class NavigationRequestedMessage(NavigationItemKey value) : ValueChangedMessage<NavigationItemKey>(value)
{
}
