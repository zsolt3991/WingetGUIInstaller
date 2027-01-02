using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using CommunityToolkit.Helpers;
using Microsoft.Windows.Storage;

namespace WingetGUIInstaller.Services;

internal sealed class AppDataSettingsStorageHelper(IApplicationDataProvider applicationDataProvider) : ISettingsStorageHelper<string>
{
    private readonly ApplicationDataContainer _container = applicationDataProvider.GetApplicationData().LocalSettings.CreateContainer(
            "settings",
            ApplicationDataCreateDisposition.Always);

    public void Clear()
    {
        _container.Values.Clear();
    }

    public void Save<TValue>(string key, TValue value)
    {
        _container.Values[key] = JsonSerializer.Serialize(value);
    }

    public bool TryDelete(string key)
    {
        if (!_container.Values.ContainsKey(key))
        {
            return false;
        }
        _container.Values.Remove(key);
        return true;
    }

    public bool TryRead<TValue>(string key, [MaybeNullWhen(false)] out TValue value)
    {
        if (!_container.Values.TryGetValue(key, out object? serializedValue)
            || serializedValue is not string serializedText)
        {
            value = default;
            return false;
        }

        TValue? deserializedValue = JsonSerializer.Deserialize<TValue>(serializedText);
        if (deserializedValue is null)
        {
            value = default;
            return false;
        }

        value = deserializedValue;
        return true;
    }
}
