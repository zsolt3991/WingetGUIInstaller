using CommunityToolkit.Mvvm.Messaging.Messages;

namespace WingetGUIInstaller.Messages;

internal sealed class ExclusionListUpdatedMessage(bool exclusionAdded) : ValueChangedMessage<bool>(exclusionAdded)
{
}
