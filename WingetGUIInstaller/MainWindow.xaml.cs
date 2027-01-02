using CommunityToolkit.Common.Extensions;
using CommunityToolkit.Helpers;
using CommunityToolkit.Mvvm.DependencyInjection;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
#if !UNPACKAGED
using Windows.ApplicationModel;
#endif
using WingetGUIInstaller.Constants;
using WingetGUIInstaller.Contracts;
using WingetGUIInstaller.Enums;
using WingetGUIInstaller.Messages;
using WingetGUIInstaller.Utils;

namespace WingetGUIInstaller;

public sealed partial class MainWindow : Window
{
    private readonly IMultiLevelNavigationService<NavigationItemKey> _navigationService;
    private readonly ISettingsStorageHelper<string> _applicationDataStorageHelper;
    private readonly ThemeListenerWithWindow _themeListener;

    public MainWindow()
    {
        InitializeComponent();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);

        _themeListener = new ThemeListenerWithWindow(this);
        _navigationService = Ioc.Default.GetRequiredService<IMultiLevelNavigationService<NavigationItemKey>>();
        _applicationDataStorageHelper = Ioc.Default.GetRequiredService<ISettingsStorageHelper<string>>();
        AppTitleBar.IsBackButtonEnabled = false;
        _navigationService.AddNavigationLevel(RootFrame);
        WeakReferenceMessenger.Default.Register<NavigationBackStateChangedMessage>(this, (recipient, message) =>
        {
            AppTitleBar.IsBackButtonEnabled = message.Value;
        });
        _navigationService.Navigate(NavigationItemKey.Home, null);
        _themeListener.ThemeChanged += ThemeListener_ThemeChanged;
#if UNPACKAGED
        AppWindow.Title = "Winget GUI Installer";
#else
        AppWindow.Title = Package.Current.DisplayName;
#endif
        AppWindow.SetIcon("icon.ico");

        if (WindowInteropUtils.IsWindowsBuildGreater(22000))
        {
            SystemBackdrop = new MicaBackdrop();
        }

        if (UserTheme == ElementTheme.Default)
        {
            ApplicationTheme currentPreference = _themeListener.CurrentTheme;
            RootFrame.RequestedTheme = currentPreference.ToElementTheme();
            WindowInteropUtils.SetWin32ApplicationTheme(currentPreference, this);
        }
        else
        {
            RootFrame.RequestedTheme = UserTheme;
            WindowInteropUtils.SetWin32ApplicationTheme(UserTheme.ToApplicationTheme(), this);
        }

        WeakReferenceMessenger.Default.Register<ThemeChangedMessage>(this, OnThemeChangeRequestedByUser);

        Closed += (sender, args) =>
        {
            WeakReferenceMessenger.Default.UnregisterAll(this);
            RootFrame = null;
            _themeListener.Dispose();
            _navigationService.ClearNavigationStack();
        };
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0051:Remove unused private members", Justification = "Referenced by XAML event handler.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "Parameters are required by the event handler delegate.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "XAML event handlers must be instance methods.")]
    private void AppTitleBar_BackRequested(Microsoft.UI.Xaml.Controls.TitleBar sender, object args)
    {
        WeakReferenceMessenger.Default.Send(new NavigationBackRequestedMessage());
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0051:Remove unused private members", Justification = "Referenced by XAML event handler.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "Parameters are required by the event handler delegate.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "XAML event handlers must be instance methods.")]
    private void AppTitleBar_PaneToggleRequested(Microsoft.UI.Xaml.Controls.TitleBar sender, object args)
    {
        WeakReferenceMessenger.Default.Send(new NavigationPaneToggleRequestedMessage());
    }

    private ElementTheme UserTheme => (ElementTheme)_applicationDataStorageHelper
        .GetValueOrDefault(ConfigurationPropertyKeys.SelectedTheme, ConfigurationPropertyKeys.SelectedThemeDefaultValue);

    private void OnThemeChangeRequestedByUser(object recipient, ThemeChangedMessage message)
    {
        ElementTheme newTheme = message.Value;
        if (newTheme != RootFrame.ActualTheme)
        {
            if (newTheme == ElementTheme.Default)
            {
                ApplicationTheme currentPreference = WindowInteropUtils.GetUserThemePreference();
                RootFrame.RequestedTheme = currentPreference.ToElementTheme();
                WindowInteropUtils.SetWin32ApplicationTheme(currentPreference, this);
            }
            else
            {
                RootFrame.RequestedTheme = newTheme;
                WindowInteropUtils.SetWin32ApplicationTheme(newTheme.ToApplicationTheme(), this);
            }
        }
    }

    private void ThemeListener_ThemeChanged(ThemeListenerWithWindow sender)
    {
        var newTheme = sender.CurrentTheme.ToElementTheme();
        if (UserTheme == ElementTheme.Default && newTheme != RootFrame.ActualTheme)
        {
            RootFrame.RequestedTheme = newTheme;
            WindowInteropUtils.SetWin32ApplicationTheme(newTheme.ToApplicationTheme(), this);
        }
    }
}
