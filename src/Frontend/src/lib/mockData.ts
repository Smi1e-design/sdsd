import type { RestaurantMenuItemModel, RestaurantModel } from "./api";

export const cuisineTypes = [
  "Tajik cuisine",
  "Choyhona / tea house",
  "Turkish cuisine",
  "Italian cuisine",
  "Japanese cuisine / sushi",
  "Chinese cuisine",
  "Korean cuisine",
  "Indian cuisine",
  "Uzbek cuisine",
  "European cuisine",
  "Russian cuisine",
  "Fast food",
  "Pizza",
  "Coffee shops",
  "Desserts / pastry",
  "Steaks / grill",
  "Fish restaurants",
  "Family restaurants",
  "Premium restaurants"
] as const;

function createPoster(title: string, left: string, right: string): string {
  const svg = `
    <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 800 520">
      <defs>
        <linearGradient id="g" x1="0%" y1="0%" x2="100%" y2="100%">
          <stop offset="0%" stop-color="${left}" />
          <stop offset="100%" stop-color="${right}" />
        </linearGradient>
      </defs>
      <rect width="800" height="520" fill="url(#g)" rx="40" />
      <circle cx="640" cy="120" r="120" fill="rgba(255,255,255,0.12)" />
      <circle cx="180" cy="410" r="150" fill="rgba(255,255,255,0.08)" />
      <text x="56" y="410" fill="white" font-family="Arial, sans-serif" font-size="58" font-weight="700">${title}</text>
    </svg>
  `;

  return `data:image/svg+xml;charset=UTF-8,${encodeURIComponent(svg)}`;
}

function cloneMenu(prefix: string, items: Array<Omit<RestaurantMenuItemModel, "id">>): RestaurantMenuItemModel[] {
  return items.map((item, index) => ({
    id: `${prefix}-${index + 1}`,
    ...item
  }));
}

const turkishMenu = cloneMenu("turkish", [
  { name: "Adana kebab", description: "Chargrilled minced lamb skewers with sumac onions and lavash.", price: 82, category: "Grill" },
  { name: "Iskender doner", description: "Thin sliced doner over toasted bread with tomato butter and yogurt.", price: 88, category: "Mains" },
  { name: "Lahmacun", description: "Crisp flatbread topped with minced beef, herbs, and chili.", price: 39, category: "Bakery" },
  { name: "Mercimek soup", description: "Velvety Turkish lentil soup with lemon and paprika oil.", price: 24, category: "Soups" },
  { name: "Baklava", description: "Layered filo pastry with pistachio and honey syrup.", price: 28, category: "Desserts" },
  { name: "Ayran", description: "Cold salted yogurt drink, perfect with kebab.", price: 12, category: "Drinks" }
]);

const italianMenu = cloneMenu("italian", [
  { name: "Margherita pizza", description: "Classic tomato, mozzarella, basil, and olive oil.", price: 58, category: "Pizza" },
  { name: "Pepperoni pizza", description: "Wood-fired pizza with spicy beef pepperoni and mozzarella.", price: 69, category: "Pizza" },
  { name: "Tagliatelle Alfredo", description: "Fresh pasta in creamy parmesan sauce.", price: 63, category: "Pasta" },
  { name: "Lasagna al forno", description: "Baked lasagna with ragu, bechamel, and mozzarella.", price: 72, category: "Pasta" },
  { name: "Tiramisu", description: "Coffee-soaked sponge layered with mascarpone cream.", price: 32, category: "Desserts" },
  { name: "Espresso", description: "Short, bold espresso shot.", price: 16, category: "Drinks" }
]);

const localMenu = cloneMenu("local", [
  { name: "Oshi palov", description: "Traditional Tajik plov with rice, carrots, chickpeas, and tender beef.", price: 46, category: "Mains" },
  { name: "Qurutob", description: "Flatbread with qurut sauce, tomatoes, herbs, and onions.", price: 34, category: "Mains" },
  { name: "Mastoba", description: "Comforting rice soup with beef and herbs.", price: 26, category: "Soups" },
  { name: "Sambusa", description: "Tandoor-baked pastry filled with meat and onions.", price: 13, category: "Bakery" },
  { name: "Chakka with herbs", description: "Thick yogurt spread with fresh dill and naan.", price: 21, category: "Cold dishes" },
  { name: "Green tea pot", description: "Large teapot of classic local green tea.", price: 18, category: "Drinks" }
]);

const fastFoodMenu = cloneMenu("fastfood", [
  { name: "Smash burger", description: "Double smashed beef patty, cheddar, pickles, and house sauce.", price: 42, category: "Burgers" },
  { name: "Chicken shawarma", description: "Juicy chicken shawarma wrap with garlic sauce and fries inside.", price: 28, category: "Wraps" },
  { name: "Loaded fries", description: "Crispy fries with cheese sauce, jalapeno, and smoky beef.", price: 24, category: "Snacks" },
  { name: "Crispy strips", description: "Buttermilk chicken strips with spicy dip.", price: 31, category: "Snacks" },
  { name: "Cola", description: "Ice-cold bottled cola.", price: 10, category: "Drinks" },
  { name: "Milkshake", description: "Vanilla milkshake with whipped topping.", price: 19, category: "Drinks" }
]);

const cafeMenu = cloneMenu("cafes", [
  { name: "Flat white", description: "Double espresso with silky milk.", price: 20, category: "Coffee" },
  { name: "V60 pour over", description: "Clean and aromatic filter coffee.", price: 24, category: "Coffee" },
  { name: "Avocado toast", description: "Sourdough toast with avocado, herbs, and poached egg.", price: 38, category: "Brunch" },
  { name: "Chicken panini", description: "Grilled panini with chicken, pesto, and mozzarella.", price: 34, category: "Brunch" },
  { name: "Basque cheesecake", description: "Creamy burnt cheesecake slice.", price: 27, category: "Desserts" },
  { name: "Iced latte", description: "Cold milk coffee with soft caramel notes.", price: 22, category: "Drinks" }
]);

const dessertsMenu = cloneMenu("desserts", [
  { name: "Honey cake", description: "Soft layered Medovik with sour cream filling.", price: 24, category: "Cakes" },
  { name: "Chocolate eclair", description: "Classic eclair with glossy chocolate glaze.", price: 16, category: "Pastry" },
  { name: "Pistachio tart", description: "Rich tart shell with pistachio cream and berries.", price: 29, category: "Pastry" },
  { name: "Gelato duo", description: "Two scoops of artisan gelato.", price: 21, category: "Ice cream" },
  { name: "Berry tea", description: "Fruity berry tea pot for two.", price: 26, category: "Drinks" },
  { name: "Hot chocolate", description: "Thick hot chocolate with cocoa and vanilla.", price: 18, category: "Drinks" }
]);

const otherMenu = cloneMenu("other", [
  { name: "Mountain grill platter", description: "Mixed grill board for sharing with vegetables and flatbread.", price: 126, category: "Sharing platters" },
  { name: "River trout", description: "Charred trout with herbs, lemon, and butter potatoes.", price: 84, category: "Mains" },
  { name: "Family salad", description: "Large herb and tomato salad for the whole table.", price: 28, category: "Salads" },
  { name: "Fruit board", description: "Seasonal fruit platter for big groups.", price: 36, category: "Desserts" },
  { name: "Black tea samovar", description: "Large tea service for groups.", price: 24, category: "Drinks" },
  { name: "Fresh compote", description: "Homestyle fruit compote served chilled.", price: 14, category: "Drinks" }
]);

function menuForCuisine(cuisineType: string): RestaurantMenuItemModel[] {
  switch (cuisineType) {
    case "Turkish cuisine":
      return turkishMenu;
    case "Italian cuisine":
      return italianMenu;
    case "Tajik cuisine":
    case "Choyhona / tea house":
      return localMenu;
    case "Fast food":
      return fastFoodMenu;
    case "Coffee shops":
      return cafeMenu;
    case "Desserts / pastry":
      return dessertsMenu;
    default:
      return otherMenu;
  }
}

function restaurant(
  id: string,
  name: string,
  cuisineType: string,
  venueFormat: string,
  address: string,
  district: string,
  coordinates: [number, number],
  rating: number,
  openingHours: string,
  description: string,
  features: string[],
  colors: [string, string],
  supportsRamadanMode = true,
  hasPrayerRoom = false
): RestaurantModel {
  return {
    id,
    slug: id,
    name,
    cuisineType,
    city: district,
    address,
    phone: undefined,
    coordinates: { lat: coordinates[0], lng: coordinates[1] },
    rating,
    reviewCount: Math.round(rating * 38),
    openingHours,
    image: createPoster(name, colors[0], colors[1]),
    menu: menuForCuisine(cuisineType),
    district,
    venueFormat,
    description,
    features,
    priceFrom: null,
    priceTo: null,
    dataStatus: "local",
    sourceUrls: [],
    lastCheckedAt: undefined,
    hasDelivery: venueFormat !== "Recreation zone",
    hasPickup: true,
    supportsRamadanMode,
    hasPrayerRoom
  };
}

export const restaurants: RestaurantModel[] = [
  restaurant(
    "anatolia-grill",
    "Anatolia Grill",
    "Turkish cuisine",
    "Restaurant",
    "Rudaki Avenue 21, Dushanbe",
    "Dushanbe",
    [38.5639, 68.787],
    4.8,
    "10:00 - 23:30",
    "A polished Turkish grill room with charcoal kebabs, airy bread, and late-evening family dinners.",
    ["Late dinner", "Charcoal grill", "Family tables"],
    ["#d47a3a", "#181f2d"],
    true,
    true
  ),
  restaurant(
    "bosphorus-table",
    "Bosphorus Table",
    "Turkish cuisine",
    "Restaurant",
    "Somoni Street 44, Khujand",
    "Khujand",
    [40.289, 69.6211],
    4.6,
    "11:00 - 22:30",
    "A more intimate Turkish spot for doner plates, tea, and comfort food with a city-center feel.",
    ["Tea service", "Indoor dining", "Dinner"],
    ["#b35f2b", "#0e1724"]
  ),
  restaurant(
    "roma-pasta-bar",
    "Roma Pasta Bar",
    "Italian cuisine",
    "Restaurant",
    "Ayni Street 13, Dushanbe",
    "Dushanbe",
    [38.5712, 68.7791],
    4.7,
    "09:00 - 23:00",
    "Casual Italian room with bright pasta, reliable pizza, and a clean modern dining pace.",
    ["Pizza oven", "Date night", "Central location"],
    ["#5b7c52", "#151d2c"]
  ),
  restaurant(
    "dolce-via",
    "Dolce Via",
    "Italian cuisine",
    "Restaurant",
    "Ismoili Somoni 8, Bokhtar",
    "Bokhtar",
    [37.8364, 68.7777],
    4.5,
    "10:30 - 22:00",
    "An Italian-style dining room in Bokhtar built around pizza, pasta, espresso, and dessert rounds.",
    ["Espresso", "Pasta", "Family dining"],
    ["#406a55", "#172637"]
  ),
  restaurant(
    "rohat-courtyard",
    "Rohat Courtyard",
    "Tajik cuisine",
    "Choykhona",
    "Rudaki 28, Dushanbe",
    "Dushanbe",
    [38.5671, 68.7862],
    4.9,
    "08:00 - 23:00",
    "A local courtyard choykhona with strong plov, qurutob, tea service, and all-day city energy.",
    ["Plov", "Courtyard", "Group seating"],
    ["#a87f31", "#1a2230"],
    true,
    true
  ),
  restaurant(
    "navruz-choykhona",
    "Navruz Choykhona",
    "Choyhona / tea house",
    "Choykhona",
    "Panjshanbe Quarter, Khujand",
    "Khujand",
    [40.2868, 69.6232],
    4.7,
    "08:00 - 22:30",
    "A dependable local favorite with sambusa, mastoba, and long tea sessions for families and friends.",
    ["Local classics", "Tea", "Family cabins"],
    ["#8d6d2b", "#131a28"],
    true,
    false
  ),
  restaurant(
    "city-burger-lab",
    "City Burger Lab",
    "Fast food",
    "Fast casual",
    "Sino Street 12, Dushanbe",
    "Dushanbe",
    [38.5768, 68.7604],
    4.4,
    "11:00 - 01:00",
    "Fast, loud, and useful for burger cravings, loaded fries, and post-work bites.",
    ["Burgers", "Late night", "Quick service"],
    ["#8f3b2c", "#161b26"],
    false,
    false
  ),
  restaurant(
    "express-shawarma",
    "Express Shawarma",
    "Fast food",
    "Street food",
    "Market line 4, Tursunzade",
    "Tursunzade",
    [38.5123, 68.2331],
    4.3,
    "09:00 - 00:00",
    "A fast-food stop built around shawarma wraps, quick combos, and high-volume city traffic.",
    ["Shawarma", "Quick bite", "Takeaway"],
    ["#7a3425", "#0f1722"],
    false,
    false
  ),
  restaurant(
    "kand-coffee-room",
    "Kand Coffee Room",
    "Coffee shops",
    "Cafe",
    "City center, Khujand",
    "Khujand",
    [40.2841, 69.6384],
    4.6,
    "08:30 - 22:00",
    "A calm all-day cafe for coffee meetings, soft brunches, and clean dessert pairings.",
    ["Coffee", "Brunch", "Work-friendly"],
    ["#6c4f3d", "#141b29"],
    false,
    false
  ),
  restaurant(
    "atelier-91",
    "Atelier 91",
    "Coffee shops",
    "Cafe",
    "Bukhoro Street 91, Dushanbe",
    "Dushanbe",
    [38.5544, 68.7932],
    4.7,
    "08:00 - 23:00",
    "A darker modern cafe with better coffee, stronger typography, and a slower urban rhythm.",
    ["Coffee", "Design-forward", "Dessert counter"],
    ["#564238", "#101823"],
    false,
    false
  ),
  restaurant(
    "guliston-sweets",
    "Guliston Sweets",
    "Desserts / pastry",
    "Dessert studio",
    "Main promenade, Guliston",
    "Guliston",
    [40.2837, 69.0048],
    4.5,
    "09:00 - 21:30",
    "A dessert-first room with cakes, pastry, tea, and gift-box energy for family visits.",
    ["Cakes", "Pastry", "Gift boxes"],
    ["#9b5f71", "#1c1725"],
    false,
    false
  ),
  restaurant(
    "cacao-house",
    "Cacao House",
    "Desserts / pastry",
    "Dessert cafe",
    "University quarter, Dushanbe",
    "Dushanbe",
    [38.5791, 68.7957],
    4.6,
    "10:00 - 23:00",
    "A richer dessert cafe with hot chocolate, tart slices, and date-night sweetness.",
    ["Chocolate", "Pastry", "Dessert nights"],
    ["#7c4d60", "#191621"],
    false,
    false
  ),
  restaurant(
    "safed-dara-escape",
    "Safed Dara Escape",
    "Family restaurants",
    "Recreation zone",
    "Mountain road, Varzob",
    "Varzob",
    [38.7772, 68.8442],
    4.9,
    "09:00 - 22:00",
    "A mountain recreation zone with grill platters, family seating, and cooler air outside the city.",
    ["Mountains", "Family trips", "Large groups"],
    ["#39586d", "#0d1217"],
    false,
    true
  ),
  restaurant(
    "regar-banquet-hall",
    "Regar Banquet Hall",
    "Premium restaurants",
    "Toykhona",
    "Central avenue, Tursunzade",
    "Tursunzade",
    [38.5101, 68.2322],
    4.6,
    "10:00 - 23:30",
    "A full-scale toykhona for weddings, family banquets, and larger cultural gatherings.",
    ["Toykhona", "Banquets", "Parking"],
    ["#7b5a2c", "#171c29"],
    true,
    true
  )
];

export function getRestaurantBySlug(slug: string): RestaurantModel | undefined {
  return restaurants.find((restaurant) => restaurant.slug === slug);
}

export function getRestaurantPriceRange(restaurant: RestaurantModel): { min: number; max: number } {
  const prices = restaurant.menu.map((item) => item.price).filter((price): price is number => typeof price === "number");
  return {
    min: prices.length > 0 ? Math.min(...prices) : restaurant.priceFrom ?? 0,
    max: prices.length > 0 ? Math.max(...prices) : restaurant.priceTo ?? restaurant.priceFrom ?? 0
  };
}

export function searchRestaurants(query?: string, cuisineType?: string, city?: string): RestaurantModel[] {
  const normalizedQuery = query?.trim().toLowerCase();

  return restaurants
    .filter((restaurant) => {
      const matchesCuisine = cuisineType ? restaurant.cuisineType === cuisineType : true;
      const matchesCity = city ? restaurant.city.toLowerCase() === city.toLowerCase() : true;

      if (!normalizedQuery) {
        return matchesCuisine && matchesCity;
      }

      const haystack = [
        restaurant.name,
        restaurant.cuisineType,
        restaurant.venueFormat,
        restaurant.address,
        restaurant.district,
        restaurant.description,
        ...restaurant.features,
        ...restaurant.menu.flatMap((item) => [item.name, item.description, item.category])
      ]
        .join(" ")
        .toLowerCase();

      return matchesCuisine && matchesCity && haystack.includes(normalizedQuery);
    })
    .sort((left, right) => right.rating - left.rating || left.name.localeCompare(right.name));
}
