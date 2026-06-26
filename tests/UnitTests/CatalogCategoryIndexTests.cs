using Maza.API.Catalog.Persistence;
using Maza.API.Catalog.Services;

namespace Maza.UnitTests;

public sealed class CatalogCategoryIndexTests
{
    [Fact]
    public void GetVisibleCategories_HidesEmptyTaxonomyCategories()
    {
        var restaurants = new[]
        {
            BuildRestaurant("The Bar", "bar", "Bar"),
            BuildRestaurant("Resident's Lounge", "cafe", "Coffee shops", menuHints: ["Coffee", "Tea"]),
            BuildRestaurant("Focaccia Grill", "restaurant", "European cuisine", moodTags: ["premium"], menuHints: ["Grill", "Mediterranean"])
        };

        var visible = CatalogCategoryIndex.GetVisibleCategories(
            restaurants,
            ["Bar", "Coffee shops", "Cafe", "Steaks / grill", "Fish restaurants", "Chinese cuisine", "Premium restaurants"]);

        Assert.Contains("Bar", visible);
        Assert.Contains("Coffee shops", visible);
        Assert.Contains("Cafe", visible);
        Assert.Contains("Steaks / grill", visible);
        Assert.Contains("Premium restaurants", visible);
        Assert.DoesNotContain("Fish restaurants", visible);
        Assert.DoesNotContain("Chinese cuisine", visible);
    }

    [Theory]
    [InlineData("bar", "Bar", true)]
    [InlineData("cafe", "Cafe", true)]
    [InlineData("cafe", "Coffee shops", true)]
    [InlineData("restaurant", "Steaks / grill", true)]
    [InlineData("restaurant", "Fish restaurants", false)]
    public void MatchesCategory_UsesDerivedCategoryRules(string venueType, string category, bool expected)
    {
        var restaurant = BuildRestaurant(
            "Focaccia Grill",
            venueType,
            venueType == "bar" ? "Bar" : venueType == "cafe" ? "Coffee shops" : "European cuisine",
            moodTags: ["premium"],
            menuHints: ["Grill", "Coffee", "Tea"]);

        Assert.Equal(expected, CatalogCategoryIndex.MatchesCategory(restaurant, category));
    }

    private static CatalogRestaurant BuildRestaurant(
        string name,
        string venueType,
        string cuisineCategory,
        string[]? moodTags = null,
        string[]? menuHints = null)
        => new()
        {
            Name = name,
            Slug = name.ToLowerInvariant().Replace(' ', '-'),
            VenueType = venueType,
            CuisineCategory = cuisineCategory,
            City = "Dushanbe",
            Address = "Address",
            MoodTagsJson = System.Text.Json.JsonSerializer.Serialize(moodTags ?? []),
            MenuCategoryHintsJson = System.Text.Json.JsonSerializer.Serialize(menuHints ?? [])
        };
}
