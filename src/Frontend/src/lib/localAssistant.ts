import type { AssistantResponseModel, RestaurantModel } from "./api";
import { formatPrice } from "./format";
import { getRestaurantPriceRange, restaurants } from "./mockData";

type AssistantFilters = {
  cuisineType?: string;
  city?: string;
  menuKeyword?: string;
  budget?: number;
};

const cuisineMatchers = [
  { cuisineType: "Tajik cuisine", keywords: ["tajik", "local", "national", "плов", "qurutob"] },
  { cuisineType: "Choyhona / tea house", keywords: ["choyhona", "tea house", "чайхана", "чай"] },
  { cuisineType: "Turkish cuisine", keywords: ["turkish", "kebab", "doner", "baklava", "adana"] },
  { cuisineType: "Italian cuisine", keywords: ["italian", "pizza", "pasta", "lasagna", "tiramisu"] },
  { cuisineType: "Japanese cuisine / sushi", keywords: ["japanese", "sushi", "roll", "miso"] },
  { cuisineType: "Fast food", keywords: ["fast food", "burger", "shawarma", "fries"] },
  { cuisineType: "Coffee shops", keywords: ["coffee", "cafe", "latte", "flat white", "brunch"] },
  { cuisineType: "Desserts / pastry", keywords: ["dessert", "cake", "sweet", "eclair", "gelato"] },
  { cuisineType: "Family restaurants", keywords: ["family", "banquet", "outdoor"] },
  { cuisineType: "Premium restaurants", keywords: ["premium", "wedding", "toykhona"] }
] as const;

function extractBudget(query: string, explicitBudget?: number): number | undefined {
  if (explicitBudget) {
    return explicitBudget;
  }

  const match = query.match(/(\d{2,4})/);
  return match ? Number(match[1]) : undefined;
}

function extractFilters(query: string, explicitBudget?: number): AssistantFilters {
  const normalized = query.toLowerCase();
  const cuisine = cuisineMatchers.find((entry) => entry.keywords.some((keyword) => normalized.includes(keyword)));
  const city = Array.from(new Set(restaurants.map((restaurant) => restaurant.city)))
    .find((candidate) => normalized.includes(candidate.toLowerCase()));
  const menuKeyword = restaurants
    .flatMap((restaurant) => restaurant.menu.map((item) => item.name))
    .find((item) => normalized.includes(item.toLowerCase()));

  return {
    cuisineType: cuisine?.cuisineType,
    city,
    menuKeyword,
    budget: extractBudget(query, explicitBudget)
  };
}

function scoreRestaurant(restaurant: RestaurantModel, filters: AssistantFilters): number {
  let score = restaurant.rating * 20;

  if (filters.cuisineType && restaurant.cuisineType === filters.cuisineType) {
    score += 32;
  }

  if (filters.city && restaurant.city.toLowerCase() === filters.city.toLowerCase()) {
    score += 22;
  }

  if (filters.menuKeyword && restaurant.menu.some((item) => item.name.toLowerCase() === filters.menuKeyword?.toLowerCase())) {
    score += 18;
  }

  if (filters.budget) {
    const priceRange = getRestaurantPriceRange(restaurant);
    if (priceRange.min <= filters.budget) {
      score += 12;
    }
    if (priceRange.max <= filters.budget) {
      score += 8;
    }
  }

  return score;
}

function buildReason(restaurant: RestaurantModel, filters: AssistantFilters): string {
  const reasons: string[] = [];
  const priceRange = getRestaurantPriceRange(restaurant);

  if (filters.cuisineType && restaurant.cuisineType === filters.cuisineType) {
    reasons.push(`matches ${filters.cuisineType.toLowerCase()}`);
  }

  if (filters.city && restaurant.city.toLowerCase() === filters.city.toLowerCase()) {
    reasons.push(`is in ${restaurant.city}`);
  }

  if (filters.menuKeyword && restaurant.menu.some((item) => item.name.toLowerCase() === filters.menuKeyword?.toLowerCase())) {
    reasons.push(`has ${filters.menuKeyword} on the menu`);
  }

  if (filters.budget) {
    reasons.push(`starts from ${formatPrice(priceRange.min)}`);
  }

  if (reasons.length === 0) {
    reasons.push("is one of the strongest local fallback options");
  }

  return `${restaurant.name} ${reasons.join(", ")}.`;
}

export function runAssistantQuery(query: string, budget?: number): AssistantResponseModel {
  const trimmed = query.trim();

  if (!trimmed) {
    const curated = restaurants
      .slice()
      .sort((left, right) => right.rating - left.rating)
      .slice(0, 3);

    return {
      source: "local-ai",
      summary: "Try a cuisine, city, dish, or budget and I will rank the strongest local matches.",
      extractedFilters: ["top rated"],
      notice: "Example: \"Turkish in Dushanbe under 90\" or \"desserts in Khujand\".",
      recommendations: curated.map((restaurant) => {
        const priceRange = getRestaurantPriceRange(restaurant);
        return {
          restaurantId: restaurant.id,
          slug: restaurant.slug,
          name: restaurant.name,
          cuisineType: restaurant.cuisineType,
          city: restaurant.city,
          address: restaurant.address,
          score: Math.round(restaurant.rating * 20),
          reason: `${restaurant.name} is a strong fallback with clear menu data and a stable rating.`,
          priceHint: `${formatPrice(priceRange.min)} - ${formatPrice(priceRange.max)}`,
          bestMenuItem: restaurant.menu[0]?.name
        };
      })
    };
  }

  const filters = extractFilters(trimmed, budget);
  const recommendations = restaurants
    .map((restaurant) => ({
      restaurant,
      score: scoreRestaurant(restaurant, filters)
    }))
    .sort((left, right) => right.score - left.score || right.restaurant.rating - left.restaurant.rating)
    .slice(0, 3)
    .map(({ restaurant, score }) => {
      const priceRange = getRestaurantPriceRange(restaurant);
      return {
        restaurantId: restaurant.id,
        slug: restaurant.slug,
        name: restaurant.name,
        cuisineType: restaurant.cuisineType,
        city: restaurant.city,
        address: restaurant.address,
        score: Math.round(score),
        reason: buildReason(restaurant, filters),
        priceHint: `${formatPrice(priceRange.min)} - ${formatPrice(priceRange.max)}`,
        bestMenuItem: restaurant.menu[0]?.name
      };
    });

  const extractedFilters = [
    filters.cuisineType,
    filters.city,
    filters.menuKeyword,
    filters.budget ? `budget <= ${filters.budget}` : undefined
  ].filter(Boolean) as string[];

  return {
    source: "local-ai",
    summary: "Local fallback ranked the results by cuisine fit, city match, menu relevance, and budget compatibility.",
    extractedFilters,
    notice: recommendations.length === 0 ? "Try adding a city or cuisine for a tighter match." : undefined,
    recommendations
  };
}
