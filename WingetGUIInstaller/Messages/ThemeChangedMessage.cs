using CommunityToolkit.Mvvm.Messaging.Messages;
using Microsoft.UI.Xaml;

namespace WingetGUIInstaller.Messages;

internal sealed class ThemeChangedMessage(ElementTheme value) : ValueChangedMessage<ElementTheme>(value)
{
}
