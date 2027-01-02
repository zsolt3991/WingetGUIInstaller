using System.Reflection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml.Controls;
using WingetGUIInstaller.Contracts;
using WingetGUIInstaller.Utils;

namespace WingetGUIInstaller.Services;

public sealed class PageLocatorService<TNavigationKey> : IPageLocatorService<TNavigationKey> where TNavigationKey : Enum
{
    private readonly IReadOnlyDictionary<TNavigationKey, Type> _pageMap;
    private readonly ILogger _logger;

    public PageLocatorService(ILogger<PageLocatorService<TNavigationKey>> logger)
    {
        _logger = logger;
        _pageMap = RegisterPagesInCurrentAssembly();
    }

    private IReadOnlyDictionary<TNavigationKey, Type> RegisterPagesInCurrentAssembly()
    {
        Type pageType = typeof(Page);
        var currentAssembly = Assembly.GetExecutingAssembly();
        var discoveredPages = new Dictionary<TNavigationKey, Type>();

        // Get instances of types decorated with a Key Attribute
        foreach (TypeInfo type in currentAssembly.DefinedTypes.Where(type => type.BaseType == pageType))
        {
            NavigationKeyAttribute? keyAttribute = type.GetCustomAttribute<NavigationKeyAttribute>();
            if (keyAttribute is not null)
            {
                object pageKey = keyAttribute.NavigationItemKey;
                discoveredPages.Add((TNavigationKey)pageKey, type);
                _logger.LogInformation("Registering Page: {PageType} for Key: {Key}", type.Name, pageKey.ToString());
            }
        }
        return discoveredPages;
    }

    public Type GetPageTypeForKey(TNavigationKey key)
    {
        if (!_pageMap.TryGetValue(key, out Type? pageType))
        {
            _logger.LogError("Unknown Key: {Key}", key.ToString());
            throw new KeyNotFoundException("No page is registered for the given key.");
        }

        return pageType;
    }
}
