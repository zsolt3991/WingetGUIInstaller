using CommunityToolkit.Mvvm.Messaging.Messages;

namespace WingetGUIInstaller.Messages;

internal sealed class CommandlineOutputMessage(string value) : ValueChangedMessage<string>(value)
{
}
