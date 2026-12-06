/** A5 — Studio Relation/Related lookup (`GET /admin/api/studio/relations`). */

export type StudioRelationLookupItem = {
  id: string;
  label: string;
  value: string;
  secondary?: string | null;
  kind: string;
};

export type StudioRelationLookupResponse = {
  target: string;
  items: StudioRelationLookupItem[];
};

export type StudioRelatedPathsResponse = {
  target: string;
  paths: string[];
};

const apiBase = "/admin/api/studio/relations";

async function readJson<T>(response: Response, fallback: string): Promise<T> {
  if (!response.ok) {
    let detail = fallback;
    try {
      const body = (await response.json()) as { error?: string };
      if (body.error) detail = body.error;
    } catch {
      /* ignore */
    }
    throw new Error(`${detail} (${response.status})`);
  }
  return (await response.json()) as T;
}

export async function fetchRelationLookup(
  target: string,
  signal?: AbortSignal,
): Promise<StudioRelationLookupItem[]> {
  const url = `${apiBase}?target=${encodeURIComponent(target || "catalog")}`;
  try {
    const response = await fetch(url, {
      headers: { Accept: "application/json" },
      credentials: "same-origin",
      signal,
    });
    if (signal?.aborted) return [];
    const body = await readJson<StudioRelationLookupResponse>(
      response,
      "Relation listesi alınamadı",
    );
    return body.items ?? [];
  } catch (error) {
    if (
      signal?.aborted ||
      (error instanceof DOMException && error.name === "AbortError")
    ) {
      return [];
    }
    throw error;
  }
}

export async function fetchRelatedPaths(
  target: string,
  signal?: AbortSignal,
): Promise<string[]> {
  const url = `${apiBase}/paths?target=${encodeURIComponent(target || "product")}`;
  try {
    const response = await fetch(url, {
      headers: { Accept: "application/json" },
      credentials: "same-origin",
      signal,
    });
    if (signal?.aborted) return [];
    const body = await readJson<StudioRelatedPathsResponse>(
      response,
      "Related path listesi alınamadı",
    );
    return body.paths ?? [];
  } catch (error) {
    if (
      signal?.aborted ||
      (error instanceof DOMException && error.name === "AbortError")
    ) {
      return [];
    }
    throw error;
  }
}
