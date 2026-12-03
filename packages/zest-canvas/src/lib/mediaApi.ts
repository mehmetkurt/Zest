/** Admin Media API — `/admin/api/media` (canvas island ↔ Admin medya). */

export type MediaAssetDto = {
  id: string;
  fileName: string;
  contentType: string;
  sizeBytes: number;
  contentUrl: string;
  /** Grid/picker önizleme — thumb varyant; yoksa contentUrl. */
  thumbUrl?: string;
  altText?: string | null;
  title?: string | null;
};

const apiBase = "/admin/api/media";

export function formatMediaSize(bytes: number): string {
  if (bytes < 1024) return `${bytes} B`;
  if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
  return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
}

export function isImageContentType(contentType: string): boolean {
  return contentType.toLowerCase().startsWith("image/");
}

export async function fetchMediaAssets(): Promise<MediaAssetDto[]> {
  const response = await fetch(apiBase, {
    headers: { Accept: "application/json" },
    credentials: "same-origin",
  });
  if (!response.ok) {
    throw new Error(`Medya listesi alınamadı (${response.status})`);
  }
  return (await response.json()) as MediaAssetDto[];
}
