using CommunityToolkit.Mvvm.Messaging.Messages;

namespace WingetGUIInstaller.Messages;

internal sealed class ConsoleEnabledChangeMessage(bool value) : ValueChangedMessage<bool>(value)
{
}
