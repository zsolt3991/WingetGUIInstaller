using System.Reflection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml.Controls;
using WingetGUIInstaller.Contracts;
using WingetGUIInstaller.Utils;

namespace WingetGUIInstaller.Services;

public sealed class PageLocatorService<TNavigationKey> : IPageLocatorService<TNavigationKey> where TNavigationKey : Enum
{
    private IReadOnlyDictionary<TNavigationKey, Type> _pageMap;
    private readonly ILogger _logger;

    public PageLocatorService(ILogger<PageLocatorService<TNavigationKey>> logger)
    {
        _logger = logger;
        RegisterPagesInCurrentAssembly();
    }

    private void RegisterPagesInCurrentAssembly()
    {
        Type pageType = typeof(Page);
        var currentAssembly = Assembly.GetExecutingAssembly();
        var discoveredPages = new Dictionary<TNavigationKey, Type>();

        // Get instances of types decorated with a Key Attribute
        foreach (TypeInfo type in currentAssembly.DefinedTypes.Where(type => type.BaseType == pageType))
        {
            NavigationKeyAttribute keyAttribute = type.GetCustomAttribute<NavigationKeyAttribute>();
            if (keyAttribute != default)
            {
                object pageKey = keyAttribute.NavigationItemKey;
                discoveredPages.Add((TNavigationKey)pageKey, type);
                _logger.LogInformation("Registering Page: {PageType} for Key: {Key}", type.Name, pageKey.ToString());
            }
        }
        _pageMap = discoveredPages;
    }

    public Type GetPageTypeForKey(TNavigationKey key)
    {
        if (!_pageMap.ContainsKey(key))
        {
            _logger.LogError("Unknown Key: {Key}", key.ToString());
            throw new Exception("No Page registered for the given key");
        }

        return _pageMap[key];
    }
}
