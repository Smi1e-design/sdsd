import { createApi, fakeBaseQuery } from "@reduxjs/toolkit/query/react";
import { runAssistantQuery } from "./localAssistant";
import { cuisineTypes, getRestaurantBySlug, searchRestaurants } from "./mockData";

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? "http://localhost:5253/api/v1";
const ALLOW_DEMO_FALLBACK = (import.meta.env.VITE_ALLOW_DEMO_FALLBACK ?? "false").toLowerCase() === "true";

export type RestaurantCoordinates = {
  lat: number;
  lng: number;
};

export type RestaurantMenuItemModel = {
  id: string;
  restaurantId?: string;
  name: string;
  description: string;
  price: number | null;
  category: string;
  portionSize?: string;
  currency?: string;
  image?: string;
  availabilityStatus?: string;
  sourceUrl?: string;
  confidenceScore?: number;
};

export type RestaurantModel = {
  id: string;
  slug: string;
  name: string;
  venueType?: string;
  cuisineType: string;
  city: string;
  address: string;
  district: string;
  phone?: string;
  telegram?: string;
  instagramUrl?: string;
  websiteUrl?: string;
  googleMapsUrl?: string;
  coordinates: RestaurantCoordinates;
  rating: number;
  reviewCount: number;
  openingHours: string;
  image: string;
  menu: RestaurantMenuItemModel[];
  venueFormat: string;
  description: string;
  features: string[];
  priceFrom?: number | null;
  priceTo?: number | null;
  dataStatus?: string;
  sourceQuality?: string;
  reviewNeeded?: boolean;
  moodTags?: string[];
  menuCategoryHints?: string[];
  sourceUrls?: string[];
  lastCheckedAt?: string;
  hasDelivery: boolean;
  hasPickup: boolean;
  supportsRamadanMode?: boolean;
  hasPrayerRoom?: boolean;
};

export type AssistantRecommendationModel = {
  restaurantId: string;
  slug: string;
  name: string;
  cuisineType: string;
  city?: string;
  address: string;
  score: number;
  reason: string;
  priceHint: string;
  bestMenuItem?: string;
};

export type AssistantResponseModel = {
  source: "catalog-ai" | "local-ai";
  summary: string;
  extractedFilters: string[];
  notice?: string | null;
  recommendations: AssistantRecommendationModel[];
};

export type VenueReviewModel = {
  id: string;
  name: string;
  avatarUrl?: string | null;
  rating: number;
  comment: string;
  createdAt: string;
};

export type VenueReviewsResponse = {
  items: VenueReviewModel[];
  averageRating: number;
  total: number;
};

export type RestaurantSearchParams = {
  query?: string;
  cuisineType?: string | null;
  city?: string | null;
  venueType?: string | null;
  district?: string | null;
  mood?: string | null;
  page?: number;
  pageSize?: number;
};

export type CatalogMetaModel = {
  categories: string[];
  cities: string[];
  dataStatuses: string[];
  venueTypes?: string[];
  sourceQualities?: string[];
};

type ApiRestaurantSummary = {
  id: string;
  name: string;
  slug: string;
  venueType: string;
  cuisineCategory: string;
  city: string;
  address: string;
  district?: string | null;
  phone?: string | null;
  rating: number;
  reviewsCount: number;
  openingHours?: string | null;
  hasDelivery: boolean;
  hasPickup: boolean;
  imageUrl?: string | null;
  coordinates: {
    latitude: number;
    longitude: number;
  };
  priceFrom?: number | null;
  priceTo?: number | null;
  dataStatus?: string;
  sourceQuality?: string;
  reviewNeeded?: boolean;
  moodTags?: string[];
  menuCategoryHints?: string[];
  sourceUrls?: string[];
  lastCheckedAt?: string;
};

type ApiRestaurantDetails = ApiRestaurantSummary & {
  whatsApp?: string | null;
  telegram?: string | null;
  instagramUrl?: string | null;
  websiteUrl?: string | null;
  googleMapsUrl?: string | null;
  menu: Array<{
    id: string;
    restaurantId: string;
    menuCategory: string;
    name: string;
    description?: string | null;
    portionSize?: string | null;
    price?: number | null;
    currency?: string | null;
    imageUrl?: string | null;
    availabilityStatus?: string | null;
    sourceUrl?: string | null;
    confidenceScore?: number;
  }>;
};

function featuresFromRecord(record: {
  hasDelivery: boolean;
  hasPickup: boolean;
  phone?: string | null;
}) {
  return [
    record.hasDelivery ? "Delivery" : null,
    record.hasPickup ? "Pickup" : null,
    record.phone ? "Call ahead" : null
  ].filter(Boolean) as string[];
}

function formatVenueFormat(cuisineType: string) {
  if (cuisineType.includes("Bar")) {
    return "Bar";
  }

  if (cuisineType.includes("Choyhona")) {
    return "Tea house";
  }

  if (cuisineType.includes("Coffee")) {
    return "Coffee shop";
  }

  if (cuisineType.includes("Desserts")) {
    return "Dessert studio";
  }

  if (cuisineType.includes("Fast food")) {
    return "Fast casual";
  }

  return "Restaurant";
}

function mapSummary(record: ApiRestaurantSummary): RestaurantModel {
  return {
    id: record.id,
    slug: record.slug,
    name: record.name,
    venueType: record.venueType,
    cuisineType: record.cuisineCategory,
    city: record.city,
    address: record.address,
    district: record.district ?? record.city,
    phone: record.phone ?? undefined,
    telegram: undefined,
    instagramUrl: undefined,
    websiteUrl: undefined,
    googleMapsUrl: undefined,
    coordinates: {
      lat: record.coordinates.latitude,
      lng: record.coordinates.longitude
    },
    rating: record.rating,
    reviewCount: record.reviewsCount,
    openingHours: record.openingHours ?? "Hours need review",
    image: record.imageUrl ?? "",
    menu: [],
    venueFormat: record.venueType ? record.venueType : formatVenueFormat(record.cuisineCategory),
    description: `${record.cuisineCategory} in ${record.city} with visible ratings, mapped coordinates, and structured contact data.`,
    features: featuresFromRecord(record),
    priceFrom: record.priceFrom ?? null,
    priceTo: record.priceTo ?? null,
    dataStatus: record.dataStatus,
    sourceQuality: record.sourceQuality,
    reviewNeeded: record.reviewNeeded,
    moodTags: record.moodTags ?? [],
    menuCategoryHints: record.menuCategoryHints ?? [],
    sourceUrls: record.sourceUrls ?? [],
    lastCheckedAt: record.lastCheckedAt,
    hasDelivery: record.hasDelivery,
    hasPickup: record.hasPickup,
    supportsRamadanMode: false,
    hasPrayerRoom: false
  };
}

function mapDetails(record: ApiRestaurantDetails): RestaurantModel {
  const summary = mapSummary(record);

  return {
    ...summary,
    telegram: record.telegram ?? undefined,
    instagramUrl: record.instagramUrl ?? undefined,
    websiteUrl: record.websiteUrl ?? undefined,
    googleMapsUrl: record.googleMapsUrl ?? undefined,
    description: `${record.cuisineCategory} spot in ${record.city}${record.district ? `, ${record.district}` : ""}.`,
    menu: record.menu.map((item) => ({
      id: item.id,
      restaurantId: item.restaurantId,
      name: item.name,
      description: item.description ?? "",
      price: item.price ?? null,
      category: item.menuCategory,
      portionSize: item.portionSize ?? undefined,
      currency: item.currency ?? "TJS",
      image: item.imageUrl ?? undefined,
      availabilityStatus: item.availabilityStatus ?? "unknown",
      sourceUrl: item.sourceUrl ?? undefined,
      confidenceScore: item.confidenceScore ?? undefined
    }))
  };
}

async function tryFetchJson<T>(path: string): Promise<T | null> {
  try {
    const response = await fetch(`${API_BASE_URL}${path}`);
    if (!response.ok) {
      return null;
    }

    return (await response.json()) as T;
  } catch {
    return null;
  }
}

export const mazaApi = createApi({
  reducerPath: "mazaApi",
  baseQuery: fakeBaseQuery(),
  tagTypes: ["Restaurant", "Meta"],
  endpoints: (builder) => ({
    getVenues: builder.query<{ items: RestaurantModel[]; source: "api" | "local"; total: number }, RestaurantSearchParams | void>({
      queryFn: async (params) => {
        const searchParams = new URLSearchParams();

        if (params?.query?.trim()) {
          searchParams.set("query", params.query.trim());
        }

        if (params?.cuisineType) {
          searchParams.set("cuisineCategory", params.cuisineType);
        }

        if (params?.city) {
          searchParams.set("city", params.city);
        }

        if (params?.venueType) {
          searchParams.set("venueType", params.venueType);
        }

        if (params?.district) {
          searchParams.set("district", params.district);
        }

        if (params?.mood) {
          searchParams.set("mood", params.mood);
        }

        searchParams.set("page", String(params?.page ?? 1));
        searchParams.set("pageSize", String(params?.pageSize ?? 50));

        const apiResponse = await tryFetchJson<{ items: ApiRestaurantSummary[]; total: number }>(`/restaurants?${searchParams.toString()}`);
        if (apiResponse) {
          return {
            data: {
              items: apiResponse.items.map(mapSummary),
              source: "api",
              total: apiResponse.total
            }
          };
        }

        if (!ALLOW_DEMO_FALLBACK) {
          return {
            data: {
              items: [],
              source: "local",
              total: 0
            }
          };
        }

        const localItems = searchRestaurants(params?.query, params?.cuisineType ?? undefined, params?.city ?? undefined);
        return {
          data: {
            items: localItems,
            source: "local",
            total: localItems.length
          }
        };
      },
      providesTags: ["Restaurant"]
    }),
    getVenue: builder.query<{ venue: RestaurantModel; source: "api" | "local" }, string>({
      queryFn: async (slug) => {
        const apiResponse = await tryFetchJson<ApiRestaurantDetails>(`/restaurants/${slug}`);
        if (apiResponse) {
          return {
            data: {
              venue: mapDetails(apiResponse),
              source: "api"
            }
          };
        }

        if (!ALLOW_DEMO_FALLBACK) {
          return {
            error: {
              status: "CUSTOM_ERROR",
              error: "Venue not found in the live catalog."
            }
          };
        }

        const venue = getRestaurantBySlug(slug);
        return {
          data: {
            venue: venue ?? searchRestaurants()[0],
            source: "local"
          }
        };
      },
      providesTags: ["Restaurant"]
    }),
    getVenueReviews: builder.query<VenueReviewsResponse, string>({
      queryFn: async (slug) => {
        const apiResponse = await tryFetchJson<VenueReviewsResponse>(`/restaurants/${slug}/reviews`);
        if (apiResponse) {
          return { data: apiResponse };
        }

        return {
          data: {
            items: [],
            averageRating: 0,
            total: 0
          }
        };
      },
      providesTags: ["Restaurant"]
    }),
    getMeta: builder.query<CatalogMetaModel, void>({
      queryFn: async () => {
        const apiResponse = await tryFetchJson<CatalogMetaModel>("/restaurants/meta");
        if (apiResponse) {
          return { data: apiResponse };
        }

        if (!ALLOW_DEMO_FALLBACK) {
          return {
            data: {
              categories: [],
              cities: [],
              dataStatuses: ["unavailable"],
              venueTypes: [],
              sourceQualities: []
            }
          };
        }

        return {
          data: {
            categories: [...cuisineTypes],
            cities: Array.from(new Set(searchRestaurants().map((item) => item.city))).sort((left, right) => left.localeCompare(right)),
            dataStatuses: ["local"],
            venueTypes: ["restaurant"],
            sourceQualities: ["unknown"]
          }
        };
      },
      providesTags: ["Meta"]
    }),
    getCatalogSnapshot: builder.query<{ items: RestaurantModel[]; source: "api" | "local"; total: number }, void>({
      queryFn: async () => {
        const firstPage = await tryFetchJson<{ items: ApiRestaurantSummary[]; total: number; page: number; pageSize: number }>("/restaurants?page=1&pageSize=100");
        if (firstPage) {
          const totalPages = Math.max(1, Math.ceil(firstPage.total / 100));
          const pages = [firstPage];

          for (let page = 2; page <= totalPages; page += 1) {
            const nextPage = await tryFetchJson<{ items: ApiRestaurantSummary[]; total: number; page: number; pageSize: number }>(`/restaurants?page=${page}&pageSize=100`);
            if (!nextPage) {
              break;
            }

            pages.push(nextPage);
          }

          return {
            data: {
              items: pages.flatMap((response) => response.items.map(mapSummary)),
              source: "api",
              total: firstPage.total
            }
          };
        }

        if (!ALLOW_DEMO_FALLBACK) {
          return {
            data: {
              items: [],
              source: "local",
              total: 0
            }
          };
        }

        const localItems = searchRestaurants();
        return {
          data: {
            items: localItems,
            source: "local",
            total: localItems.length
          }
        };
      },
      providesTags: ["Restaurant"]
    }),
    suggestAssistant: builder.mutation<AssistantResponseModel, { query: string; budget?: number }>({
      queryFn: async ({ query, budget }) => {
        try {
          const response = await fetch(`${API_BASE_URL}/assistant/suggest`, {
            method: "POST",
            headers: {
              "Content-Type": "application/json"
            },
            body: JSON.stringify({ query, budget })
          });

          if (response.ok) {
            const data = (await response.json()) as AssistantResponseModel;
            return { data };
          }
        } catch {
          // Intentionally fall back to the local assistant below.
        }

        return {
          data: ALLOW_DEMO_FALLBACK
            ? runAssistantQuery(query, budget)
            : {
                source: "local-ai",
                summary: "The live catalog assistant is unavailable right now, so I am not generating demo recommendations.",
                extractedFilters: [],
                notice: "Start the backend API or import source-backed venues to get reliable recommendations.",
                recommendations: []
              }
        };
      }
    })
  })
});

export const {
  useGetVenuesQuery,
  useGetVenueQuery,
  useGetMetaQuery,
  useGetCatalogSnapshotQuery,
  useSuggestAssistantMutation
} = mazaApi;
