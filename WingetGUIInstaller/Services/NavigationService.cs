using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using WingetGUIInstaller.Contracts;
using WingetGUIInstaller.Enums;

namespace WingetGUIInstaller.Services;

internal sealed class NavigationService<TNavigationKey>(IPageLocatorService<TNavigationKey> pageLocator, ILogger<NavigationService<TNavigationKey>> logger) : IMultiLevelNavigationService<TNavigationKey> where TNavigationKey : Enum
{
    private readonly IPageLocatorService<TNavigationKey> _pageLocator = pageLocator;
    private readonly ConcurrentStack<Frame> _frameStack = new ConcurrentStack<Frame>();
    private Frame? _currentFrame;
    private readonly ILogger _logger = logger;

    public int NavigationDepth => _frameStack.Count;

    public bool CanGoBack => _currentFrame?.CanGoBack ?? false;

    public bool CanGoForward => _currentFrame?.CanGoForward ?? false;

    public void AddNavigationLevel(Frame containerFrame)
    {
        ArgumentNullException.ThrowIfNull(containerFrame);
        if (_currentFrame == default || _currentFrame.GetHashCode() != containerFrame.GetHashCode())
        {
            if (_currentFrame is not null && _frameStack.TryPeek(out Frame? lastFrame) && lastFrame is not null &&
                lastFrame.GetHashCode() != _currentFrame.GetHashCode())
            {
                _currentFrame.Navigated -= ActiveFrameNavigated;
                _currentFrame.Navigating -= ActiveFrameNavigating;
                _frameStack.Push(_currentFrame);
                _logger.LogDebug("Added new level to navigation stack");
            }
            _currentFrame = containerFrame;
            _currentFrame.Navigated += ActiveFrameNavigated;
            _currentFrame.Navigating += ActiveFrameNavigating;
        }
        else
        {
            _logger.LogError("Frame is already in the navigation stack");
            throw new InvalidOperationException("Frame is already in the navigation stack.");
        }
    }

    private void ActiveFrameNavigated(object sender, NavigationEventArgs e)
    {
        if (sender is not Frame frame)
        {
            return;
        }
        DispatchNavigatedTo(frame, e.Parameter);
    }

    private void ActiveFrameNavigating(object sender, NavigatingCancelEventArgs e)
    {
        if (sender is not Frame frame)
        {
            return;
        }
        DispatchNavigatedFrom(frame, e.NavigationMode);
    }

    public void RemoveNavigationLevel(Frame containerFrame)
    {
        ArgumentNullException.ThrowIfNull(containerFrame);

        if (NavigationDepth >= 1)
        {
            if (_currentFrame is null)
            {
                _logger.LogWarning("Cannot remove a navigation level without an active frame");
                return;
            }

            if (_currentFrame.GetHashCode() == containerFrame.GetHashCode())
            {
                _logger.LogDebug("Removing a level from navigation stack");
                _currentFrame.Navigated -= ActiveFrameNavigated;
                _currentFrame.Navigating -= ActiveFrameNavigating;
                if (_frameStack.TryPop(out Frame? previousFrame) && previousFrame is not null)
                {
                    _currentFrame = previousFrame;
                    _currentFrame.Navigated += ActiveFrameNavigated;
                    _currentFrame.Navigating += ActiveFrameNavigating;
                }
                else
                {
                    _currentFrame = null;
                }
            }
            else
            {
                _logger.LogError("Trying to remove a different frame from navigation stack");
                throw new InvalidOperationException("Trying to remove a different frame from navigation stack.");
            }
        }
        else
        {
            _logger.LogWarning("Frame stack is empty");
        }
    }

    public void GoBack()
    {
        if (_currentFrame is null)
        {
            throw new InvalidOperationException("No active navigation frame is registered.");
        }
        _currentFrame.GoBack();
    }

    public void GoForward()
    {
        if (_currentFrame is null)
        {
            throw new InvalidOperationException("No active navigation frame is registered.");
        }
        _currentFrame.GoForward();
    }

    public void Navigate(TNavigationKey key, NavigationTransitionInfo? transitionInfo = null, object? args = null, NavigationStackMode navigationStackMode = NavigationStackMode.Add)
    {
        if (_currentFrame is null)
        {
            throw new InvalidOperationException("No active navigation frame is registered.");
        }

        Type pageType = _pageLocator.GetPageTypeForKey(key);
        _currentFrame.Navigate(pageType, args, transitionInfo);

        if (navigationStackMode == NavigationStackMode.Skip)
        {
            RemoveLastNavigationStackItem(_currentFrame);
        }

        if (navigationStackMode == NavigationStackMode.Clear)
        {
            ClearNavigationStack(_currentFrame);
        }
    }

    public void ClearNavigationStack()
    {
        _frameStack.Clear();
    }

    private void DispatchNavigatedFrom(Frame frame, NavigationMode navigationMode = NavigationMode.New)
    {
        if (frame.Content is not Page sourcePage)
        {
            return;
        }
        _logger.LogDebug("Navigating from: {Page} Mode: {NavigationMode}", sourcePage.GetType().Name, navigationMode);
        if (sourcePage.DataContext is not INavigationAware navigationAware)
        {
            return;
        }
        navigationAware.OnNavigatedFrom(navigationMode);
    }

    private void DispatchNavigatedTo(Frame frame, object? parameter)
    {
        if (frame.Content is not Page targetPage)
        {
            return;
        }
        _logger.LogDebug("Navigating to: {Page}", targetPage.GetType().Name);
        if (targetPage.DataContext is not INavigationAware navigationAware)
        {
            return;
        }
        navigationAware.OnNavigatedTo(parameter);
    }

    private void RemoveLastNavigationStackItem(Frame frame)
    {
        if (frame.BackStackDepth > 0)
        {
            frame.BackStack.RemoveAt(frame.BackStack.Count - 1);
            _logger.LogDebug("Removed the last navigation stack item");
        }
    }

    private void ClearNavigationStack(Frame frame)
    {
        if (frame.BackStackDepth > 0)
        {
            frame.BackStack.Clear();
            _logger.LogDebug("Navigation stack was cleared");
        }
    }
}
