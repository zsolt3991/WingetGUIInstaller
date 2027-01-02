using CommunityToolkit.Mvvm.Messaging.Messages;

namespace WingetGUIInstaller.Messages;

internal sealed class FilterSourcesStatusChangedMessage(bool value) : ValueChangedMessage<bool>(value)
{
}
