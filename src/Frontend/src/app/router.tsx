import { createBrowserRouter } from "react-router-dom";
import { OfflineBanner } from "../components/OfflineBanner";
import { AssistantPage } from "../features/assistant/AssistantPage";
import { HomePage } from "../features/home/HomePage";
import { MapPage } from "../features/map/MapPage";
import { ProfilePage } from "../features/profile/ProfilePage";
import { SearchPage } from "../features/search/SearchPage";
import { VenuePage } from "../features/venue/VenuePage";

function withBanner(element: React.ReactNode) {
  return (
    <>
      <OfflineBanner />
      {element}
    </>
  );
}

export const router = createBrowserRouter([
  { path: "/", element: withBanner(<HomePage />) },
  { path: "/search", element: withBanner(<SearchPage />) },
  { path: "/map", element: withBanner(<MapPage />) },
  { path: "/venue/:id", element: withBanner(<VenuePage />) },
  { path: "/venue/:id/booking", element: withBanner(<VenuePage />) },
  { path: "/assistant", element: withBanner(<AssistantPage />) },
  { path: "/collections/:id", element: withBanner(<SearchPage />) },
  { path: "/voting/:code", element: withBanner(<SearchPage />) },
  { path: "/profile", element: withBanner(<ProfilePage />) },
  { path: "/favorites", element: withBanner(<ProfilePage />) },
  { path: "/auth", element: withBanner(<ProfilePage />) },
  { path: "/manage/*", element: withBanner(<ProfilePage />) },
  { path: "/admin/*", element: withBanner(<ProfilePage />) }
]);
