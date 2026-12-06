import type { StudioPageDocument } from "../core/studioTypes";

export async function fetchStudioDescriptor(
  pageId: string,
): Promise<StudioPageDocument | null> {
  const res = await fetch(`/admin/api/studio/pages/${pageId}/descriptor`, {
    credentials: "same-origin",
    headers: { Accept: "application/json" },
  });
  if (res.status === 404) return null;
  if (!res.ok) throw new Error(`Studio descriptor HTTP ${res.status}`);
  return (await res.json()) as StudioPageDocument;
}
