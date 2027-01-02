using CommunityToolkit.Mvvm.Messaging.Messages;

namespace WingetGUIInstaller.Messages;

internal sealed class FilterSourcesListUpdatedMessage(bool value) : ValueChangedMessage<bool>(value)
{
}
