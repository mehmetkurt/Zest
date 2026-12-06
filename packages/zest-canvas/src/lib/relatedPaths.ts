/** A5 — Related path önerileri (FE fallback; host `/studio/relations/paths` birincil). */

const PRODUCT_PATHS = [
  "product.title",
  "product.slug",
  "product.summary",
  "product.sku",
  "product.price",
  "product.category-slug",
  "product.image",
] as const;

const PAGE_PATHS = ["page.title", "page.slug", "page.status"] as const;

export function relatedPathSuggestions(relation: string | undefined): string[] {
  const t = (relation ?? "product").trim().toLowerCase();
  if (t === "page" || t === "pages" || t === "dynamic-page") {
    return [...PAGE_PATHS];
  }
  if (
    t === "product-category" ||
    t === "category" ||
    t === "categories"
  ) {
    return [
      "product-category.title",
      "product-category.slug",
      "product-category.summary",
      "product-category.image",
    ];
  }
  if (t === "project" || t === "projects") {
    return [
      "project.title",
      "project.slug",
      "project.summary",
      "project.image",
    ];
  }
  if (t === "article" || t === "articles") {
    return [
      "article.title",
      "article.slug",
      "article.summary",
      "article.body",
    ];
  }
  if (t === "product" || t === "products" || t === "catalog" || !t) {
    return [...PRODUCT_PATHS];
  }
  return [`${t}.title`, `${t}.slug`];
}
