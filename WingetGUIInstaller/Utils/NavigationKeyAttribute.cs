namespace WingetGUIInstaller.Utils;

[AttributeUsage(AttributeTargets.Class)]
public class NavigationKeyAttribute(object navigationItemKey) : Attribute
{
    public object NavigationItemKey { get; } = navigationItemKey;
}
