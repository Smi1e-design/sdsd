import i18n from "i18next";
import { initReactI18next } from "react-i18next";

const resources = {
  en: {
    translation: {
      heroTitle: "Find your next meal in Tajikistan",
      heroSubtitle: "Restaurants, choykhonas, toykhonas, bakeries, and mountain escapes in one place.",
      searchCta: "Start exploring"
    }
  },
  ru: {
    translation: {
      heroTitle: "Найдите, куда пойти в Таджикистане",
      heroSubtitle: "Рестораны, чайханы, тойхоны, пекарни и зоны отдыха в одном месте.",
      searchCta: "Начать поиск"
    }
  },
  tg: {
    translation: {
      heroTitle: "Дар Тоҷикистон ҷои хуб барои таом ёбед",
      heroSubtitle: "Ресторанҳо, чойхонаҳо, тӯйхонаҳо, нонвойхонаҳо ва маконҳои истироҳатӣ дар як ҷо.",
      searchCta: "Ҷустуҷӯро оғоз кунед"
    }
  }
};

i18n.use(initReactI18next).init({
  resources,
  lng: "ru",
  fallbackLng: "en",
  interpolation: { escapeValue: false }
});

export default i18n;
