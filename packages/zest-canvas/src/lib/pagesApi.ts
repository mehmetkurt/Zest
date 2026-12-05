/** Admin Pages API — `/admin/api/pages` (draft autosave + revision; Content API değil). */

import type { CanvasRow } from "../types/canvas";

const apiBase = "/admin/api/pages";

export type AdminPageDto = {
  id: string;
  title: string;
  slug: string;
  status: string;
  hasUnpublishedChanges: boolean;
  draftRows: CanvasRow[];
  liveRows?: CanvasRow[] | null;
  latestRevisionNumber: number;
  createdAtUtc: string;
  updatedAtUtc: string;
  publishedAtUtc?: string | null;
};

/** Liste/lookup — draft gövdesi yok (page switcher). */
export type AdminPageSummaryDto = {
  id: string;
  title: string;
  slug: string;
  status: string;
  hasUnpublishedChanges: boolean;
  latestRevisionNumber: number;
  updatedAtUtc: string;
  publishedAtUtc?: string | null;
};

export type PageRevisionSummaryDto = {
  id: string;
  pageId: string;
  number: number;
  title: string;
  slug: string;
  note?: string | null;
  createdAtUtc: string;
};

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

export async function fetchPageDraft(pageId: string): Promise<AdminPageDto> {
  const response = await fetch(`${apiBase}/${encodeURIComponent(pageId)}`, {
    headers: { Accept: "application/json" },
    credentials: "same-origin",
  });
  return readJson<AdminPageDto>(response, "Sayfa taslağı alınamadı");
}

/** Tüm sayfalar (id/title/slug/status) — page switcher; AbortSignal destekler. */
export async function fetchPagesLookup(
  signal?: AbortSignal,
): Promise<AdminPageSummaryDto[]> {
  try {
    const response = await fetch(apiBase, {
      headers: { Accept: "application/json" },
      credentials: "same-origin",
      signal,
    });
    if (signal?.aborted) return [];
    return readJson<AdminPageSummaryDto[]>(response, "Sayfa listesi alınamadı");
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

export async function savePageDraft(input: {
  pageId: string;
  title: string;
  slug: string;
  rows: CanvasRow[];
}): Promise<AdminPageDto> {
  const response = await fetch(
    `${apiBase}/${encodeURIComponent(input.pageId)}/draft`,
    {
      method: "PUT",
      headers: {
        Accept: "application/json",
        "Content-Type": "application/json",
      },
      credentials: "same-origin",
      body: JSON.stringify({
        title: input.title,
        slug: input.slug,
        rows: input.rows,
      }),
    },
  );
  return readJson<AdminPageDto>(response, "Taslak kaydedilemedi");
}

export async function fetchPageRevisions(
  pageId: string,
): Promise<PageRevisionSummaryDto[]> {
  const response = await fetch(
    `${apiBase}/${encodeURIComponent(pageId)}/revisions`,
    {
      headers: { Accept: "application/json" },
      credentials: "same-origin",
    },
  );
  return readJson<PageRevisionSummaryDto[]>(
    response,
    "Revision listesi alınamadı",
  );
}

export async function restorePageRevision(
  pageId: string,
  revisionId: string,
): Promise<AdminPageDto> {
  const response = await fetch(
    `${apiBase}/${encodeURIComponent(pageId)}/revisions/${encodeURIComponent(revisionId)}/restore`,
    {
      method: "POST",
      headers: { Accept: "application/json" },
      credentials: "same-origin",
    },
  );
  return readJson<AdminPageDto>(response, "Revision geri yüklenemedi");
}
