import { useCallback, useEffect, useState } from "react";
import {
  fetchPageRevisions,
  restorePageRevision,
  type PageRevisionSummaryDto,
} from "../lib/pagesApi";
import { useCanvasStore } from "../store/canvasStore";

function formatRevisionTime(iso: string): string {
  try {
    return new Intl.DateTimeFormat("tr-TR", {
      dateStyle: "short",
      timeStyle: "short",
      timeZone: "Europe/Istanbul",
    }).format(new Date(iso));
  } catch {
    return iso;
  }
}

/** Yayın revision listesi + draft’a geri yükle (Restore ≠ Publish). */
export function RevisionHistory(props: {
  open: boolean;
  onClose: () => void;
  onRestored?: () => void;
}) {
  const pageId = useCanvasStore((s) => s.pageId);
  const applyServerDraft = useCanvasStore((s) => s.applyServerDraft);
  const [items, setItems] = useState<PageRevisionSummaryDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [busyId, setBusyId] = useState<string | null>(null);
  const [error, setError] = useState<string | undefined>();

  const reload = useCallback(async () => {
    if (!pageId) return;
    setLoading(true);
    setError(undefined);
    try {
      const list = await fetchPageRevisions(pageId);
      setItems(list);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Liste alınamadı");
    } finally {
      setLoading(false);
    }
  }, [pageId]);

  useEffect(() => {
    if (!props.open) return;
    void reload();
  }, [props.open, reload]);

  const onRestore = async (revisionId: string) => {
    if (!pageId) return;
    setBusyId(revisionId);
    setError(undefined);
    try {
      const page = await restorePageRevision(pageId, revisionId);
      applyServerDraft({
        title: page.title,
        slug: page.slug,
        rows: page.draftRows ?? [],
        latestRevisionNumber: page.latestRevisionNumber,
        hasUnpublishedChanges: page.hasUnpublishedChanges,
        updatedAtUtc: page.updatedAtUtc,
      });
      props.onRestored?.();
      await reload();
    } catch (err) {
      setError(err instanceof Error ? err.message : "Geri yükleme başarısız");
    } finally {
      setBusyId(null);
    }
  };

  if (!props.open) return null;

  return (
    <div className="zc-revisions" role="dialog" aria-label="Revision geçmişi">
      <div className="zc-revisions-head">
        <h2 className="zc-revisions-title">Revision geçmişi</h2>
        <button
          type="button"
          className="zc-icon-btn"
          onClick={props.onClose}
          aria-label="Kapat"
        >
          ×
        </button>
      </div>
      <p className="zc-revisions-hint">
        Yayın anlık görüntüleri. Geri yükleme yalnızca taslağı değiştirir — Publish
        değildir.
      </p>
      {error ? <p className="zc-revisions-error">{error}</p> : null}
      {loading ? (
        <p className="zc-muted">Yükleniyor…</p>
      ) : items.length === 0 ? (
        <p className="zc-muted">Henüz yayın revision’ı yok.</p>
      ) : (
        <ul className="zc-revisions-list">
          {items.map((item) => (
            <li key={item.id} className="zc-revisions-item">
              <div className="zc-revisions-item-meta">
                <strong>#{item.number}</strong>
                <span className="zc-muted">
                  {formatRevisionTime(item.createdAtUtc)}
                </span>
                {item.note ? (
                  <span className="zc-revisions-note">{item.note}</span>
                ) : null}
              </div>
              <button
                type="button"
                className="zc-btn zc-btn-secondary"
                disabled={busyId === item.id}
                onClick={() => void onRestore(item.id)}
              >
                {busyId === item.id ? "Yükleniyor…" : "Taslağa yükle"}
              </button>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
