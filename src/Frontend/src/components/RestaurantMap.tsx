import { useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";
import maplibregl from "maplibre-gl";
import type { RestaurantModel } from "../lib/api";

type Props = {
  restaurants: RestaurantModel[];
  heightClassName?: string;
};

const mapStyle: maplibregl.StyleSpecification = {
  version: 8,
  sources: {
    osm: {
      type: "raster",
      tiles: ["https://tile.openstreetmap.org/{z}/{x}/{y}.png"],
      tileSize: 256,
      attribution: "© OpenStreetMap contributors"
    }
  },
  layers: [
    {
      id: "osm",
      type: "raster",
      source: "osm"
    }
  ]
} as const;

export function RestaurantMap({ restaurants, heightClassName = "h-[420px]" }: Props) {
  const navigate = useNavigate();
  const containerRef = useRef<HTMLDivElement | null>(null);
  const mapRef = useRef<maplibregl.Map | null>(null);
  const markersRef = useRef<maplibregl.Marker[]>([]);
  const userMarkerRef = useRef<maplibregl.Marker | null>(null);
  const [locationMessage, setLocationMessage] = useState("Trying to detect your location.");

  useEffect(() => {
    if (!containerRef.current || mapRef.current) {
      return;
    }

    const map = new maplibregl.Map({
      container: containerRef.current,
      style: mapStyle,
      center: [69.0, 38.7],
      zoom: 5.5
    });

    map.addControl(new maplibregl.NavigationControl({ visualizePitch: false }), "top-right");
    mapRef.current = map;

    return () => {
      markersRef.current.forEach((marker) => marker.remove());
      userMarkerRef.current?.remove();
      map.remove();
      mapRef.current = null;
    };
  }, []);

  useEffect(() => {
    const map = mapRef.current;
    if (!map || restaurants.length === 0) {
      return;
    }

    markersRef.current.forEach((marker) => marker.remove());
    markersRef.current = [];

    const bounds = new maplibregl.LngLatBounds();

    restaurants.forEach((restaurant) => {
      bounds.extend([restaurant.coordinates.lng, restaurant.coordinates.lat]);

      const markerElement = document.createElement("button");
      markerElement.type = "button";
      markerElement.className = "map-marker";
      markerElement.title = restaurant.name;
      markerElement.setAttribute("aria-label", restaurant.name);
      markerElement.addEventListener("click", () => navigate(`/venue/${restaurant.slug}`));

      const marker = new maplibregl.Marker({ element: markerElement, anchor: "bottom" })
        .setLngLat([restaurant.coordinates.lng, restaurant.coordinates.lat])
        .setPopup(
          new maplibregl.Popup({ offset: 14 }).setHTML(
            `<div class="map-popup"><strong>${restaurant.name}</strong><span>${restaurant.cuisineType}</span></div>`
          )
        )
        .addTo(map);

      markersRef.current.push(marker);
    });

    map.fitBounds(bounds, { padding: 60, duration: 0 });
  }, [navigate, restaurants]);

  useEffect(() => {
    const map = mapRef.current;
    if (!map) {
      return;
    }

    if (!navigator.geolocation) {
      setLocationMessage("Location is unavailable on this device. Showing the general map.");
      return;
    }

    navigator.geolocation.getCurrentPosition(
      (position) => {
        const coordinates: [number, number] = [position.coords.longitude, position.coords.latitude];
        userMarkerRef.current?.remove();

        const markerElement = document.createElement("div");
        markerElement.className = "map-user-marker";

        userMarkerRef.current = new maplibregl.Marker({ element: markerElement, anchor: "center" })
          .setLngLat(coordinates)
          .addTo(map);

        setLocationMessage("Using your location to orient the map.");
      },
      (error) => {
        if (error.code === error.PERMISSION_DENIED) {
          setLocationMessage("Location permission was denied. Showing the citywide map instead.");
        } else {
          setLocationMessage("Could not get your location. Showing the general restaurant map.");
        }
      },
      {
        enableHighAccuracy: true,
        timeout: 6000,
        maximumAge: 120000
      }
    );
  }, []);

  return (
    <div className="overflow-hidden rounded-[32px] border border-white/10 bg-[#0e1620] shadow-card">
      <div ref={containerRef} className={heightClassName} />
      <div className="border-t border-white/10 px-4 py-3 text-sm text-white/70">{locationMessage}</div>
    </div>
  );
}
