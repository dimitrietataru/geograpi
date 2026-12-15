using Ace.Geograpi.Domain.Symbols;

namespace Ace.Geograpi.Domain.Extensions;

public static class PlaceCategoryExtensions
{
    public static PlaceCategories ToCategory(this string? category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return PlaceCategories.None;
        }

        if (!Enum.TryParse<PlaceCategories>(category, ignoreCase: true, out var result))
        {
            return PlaceCategories.None;
        }

        return result;
    }
}
