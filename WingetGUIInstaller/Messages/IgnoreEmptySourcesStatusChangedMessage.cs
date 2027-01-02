using CommunityToolkit.Mvvm.Messaging.Messages;

namespace WingetGUIInstaller.Messages;

internal sealed class IgnoreEmptySourcesStatusChangedMessage(bool value) : ValueChangedMessage<bool>(value)
{
}
