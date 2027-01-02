using CommunityToolkit.Mvvm.Messaging.Messages;

namespace WingetGUIInstaller.Messages
{
    internal sealed class NavigationBackStateChangedMessage : ValueChangedMessage<bool>
    {
        public NavigationBackStateChangedMessage(bool canGoBack) : base(canGoBack)
        {
        }
    }
}
