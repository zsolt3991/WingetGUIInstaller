using CommunityToolkit.Mvvm.Messaging.Messages;
using WingetGUIInstaller.Contracts;

namespace WingetGUIInstaller.Messages;

/// <summary>
/// Creates message with unified IUpdateResponse interface.
/// Works with both GitHub (via adapter) and VeloPack responses.
/// </summary>
internal sealed class UpdateAvailableMessage(IUpdateResponse value) : ValueChangedMessage<IUpdateResponse>(value)
{
}
