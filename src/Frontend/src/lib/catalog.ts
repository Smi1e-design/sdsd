import type { RestaurantModel } from "./api";

export type VenueCategoryCount = {
  name: string;
  count: number;
};

export function getVenueCategories(venue: RestaurantModel): string[] {
  const categories = new Set<string>();

  if (venue.cuisineType) {
    categories.add(venue.cuisineType);
  }

  switch ((venue.venueType ?? "").trim().toLowerCase()) {
    case "bar":
      categories.add("Bar");
      break;
    case "cafe":
      categories.add("Cafe");
      break;
    case "coffee shop":
      categories.add("Coffee shops");
      categories.add("Cafe");
      break;
    case "tea house":
      categories.add("Choyhona / tea house");
      break;
    case "fast food":
      categories.add("Fast food");
      break;
    case "pizzeria":
      categories.add("Pizza");
      break;
    case "dessert shop":
      categories.add("Desserts / pastry");
      break;
    case "family venue":
      categories.add("Family restaurants");
      break;
    case "premium venue":
      categories.add("Premium restaurants");
      break;
  }

  const name = venue.name.toLowerCase();
  const hintText = (venue.menuCategoryHints ?? []).join(" ").toLowerCase();
  const moodTags = venue.moodTags ?? [];

  if (moodTags.some((tag) => tag.toLowerCase() === "premium")) {
    categories.add("Premium restaurants");
  }

  if (name.includes("grill") || hintText.includes("grill") || hintText.includes("steak")) {
    categories.add("Steaks / grill");
  }

  if ((venue.venueType?.toLowerCase() === "cafe" || venue.venueType?.toLowerCase() === "coffee shop") &&
      (hintText.includes("coffee") || hintText.includes("tea"))) {
    categories.add("Coffee shops");
    categories.add("Cafe");
  }

  return Array.from(categories);
}

export function getCategoryCounts(venues: RestaurantModel[], taxonomyCategories: string[]): VenueCategoryCount[] {
  const counts = new Map<string, number>();

  venues.forEach((venue) => {
    getVenueCategories(venue).forEach((category) => {
      counts.set(category, (counts.get(category) ?? 0) + 1);
    });
  });

  return taxonomyCategories
    .map((name) => ({ name, count: counts.get(name) ?? 0 }))
    .filter((entry) => entry.count > 0);
}

export function getLivePriceRange(venue: RestaurantModel): { min: number; max: number } | null {
  const menuPrices = venue.menu
    .map((item) => item.price)
    .filter((price): price is number => typeof price === "number" && price > 0);

  if (menuPrices.length > 0) {
    return {
      min: Math.min(...menuPrices),
      max: Math.max(...menuPrices)
    };
  }

  if (typeof venue.priceFrom === "number" && venue.priceFrom > 0 && typeof venue.priceTo === "number" && venue.priceTo > 0) {
    return {
      min: venue.priceFrom,
      max: venue.priceTo
    };
  }

  return null;
}
