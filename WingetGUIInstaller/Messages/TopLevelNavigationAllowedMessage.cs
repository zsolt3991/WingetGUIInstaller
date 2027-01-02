using CommunityToolkit.Mvvm.Messaging.Messages;

namespace WingetGUIInstaller.Messages;

internal sealed class TopLevelNavigationAllowedMessage(bool value) : ValueChangedMessage<bool>(value)
{
}
