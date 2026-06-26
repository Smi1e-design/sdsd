export function formatPrice(value: number): string {
  return new Intl.NumberFormat("en-US", {
    style: "currency",
    currency: "TJS",
    maximumFractionDigits: 0
  }).format(value);
}

export function formatRating(value: number): string {
  return value.toFixed(1);
}

export function formatCatalogStatus(value?: string | null): string {
  if (!value) {
    return "Unknown";
  }

  switch (value) {
    case "needs_manual_review":
      return "Needs manual review";
    case "verified":
      return "Verified";
    case "partial":
      return "Partial";
    case "seeded":
      return "Seeded";
    case "draft":
      return "Draft";
    default:
      return value
        .split(/[_-]/g)
        .filter(Boolean)
        .map((part) => part.charAt(0).toUpperCase() + part.slice(1))
        .join(" ");
  }
}
