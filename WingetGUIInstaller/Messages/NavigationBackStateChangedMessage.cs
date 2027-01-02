using CommunityToolkit.Mvvm.Messaging.Messages;

namespace WingetGUIInstaller.Messages;

internal sealed class NavigationBackStateChangedMessage(bool canGoBack) : ValueChangedMessage<bool>(canGoBack)
{
}
