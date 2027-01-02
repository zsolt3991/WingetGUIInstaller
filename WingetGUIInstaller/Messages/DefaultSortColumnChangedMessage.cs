using CommunityToolkit.Mvvm.Messaging.Messages;
using WingetGUIInstaller.Enums;

namespace WingetGUIInstaller.Messages;

internal sealed class DefaultSortColumnChangedMessage(PackageSortColumn value) : ValueChangedMessage<PackageSortColumn>(value)
{
}
