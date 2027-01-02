using WingetGUIInstaller.Enums;

namespace WingetGUIInstaller.Models;

public sealed class RecommendedItem
{
    public required string Name { get; init; }
    public required string Id { get; init; }
    public RecommendationGroupType Group { get; set; }
}
