using CommunityToolkit.Mvvm.Messaging.Messages;

namespace WingetGUIInstaller.Messages;

internal sealed class ExclusionStatusChangedMessage(bool value) : ValueChangedMessage<bool>(value)
{
}
