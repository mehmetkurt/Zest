import { useEffect, useId, useMemo, useRef, useState } from "react";
import {
  fetchPagesLookup,
  type AdminPageSummaryDto,
} from "../lib/pagesApi";
import { useCanvasStore } from "../store/canvasStore";

function editUrl(pageId: string): string {
  return `/admin/pages/${encodeURIComponent(pageId)}/edit`;
}

/**
 * Topbar sayfa geçiş dropdown — aranabilir.
 * Dirty ise «Geç (sil)» onayı; Save ≠ Publish (yalnızca kaydedilmemiş draft kaybı).
 */
export function PageSwitcher() {
  const listId = useId();
  const pageId = useCanvasStore((s) => s.pageId);
  const title = useCanvasStore((s) => s.title);
  const slug = useCanvasStore((s) => s.slug);
  const dirty = useCanvasStore((s) => s.dirty);

  const [open, setOpen] = useState(false);
  const [query, setQuery] = useState("");
  const [pages, setPages] = useState<AdminPageSummaryDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | undefined>();
  const [confirmTarget, setConfirmTarget] = useState<AdminPageSummaryDto | null>(
    null,
  );
  const anchorRef = useRef<HTMLDivElement>(null);
  const abortRef = useRef<AbortController | null>(null);

  useEffect(() => {
    if (!open) return;

    abortRef.current?.abort();
    const ac = new AbortController();
    abortRef.current = ac;
    setLoading(true);
    setError(undefined);

    void fetchPagesLookup(ac.signal)
      .then((list) => {
        if (ac.signal.aborted) return;
        setPages(list);
        setLoading(false);
      })
      .catch((err: unknown) => {
        if (ac.signal.aborted) return;
        setLoading(false);
        setError(err instanceof Error ? err.message : "Liste alınamadı");
      });

    return () => ac.abort();
  }, [open]);

  useEffect(() => {
    if (!open) return;
    const onDoc = (event: MouseEvent) => {
      if (
        anchorRef.current &&
        event.target instanceof Node &&
        !anchorRef.current.contains(event.target)
      ) {
        setOpen(false);
        setConfirmTarget(null);
      }
    };
    document.addEventListener("mousedown", onDoc);
    return () => document.removeEventListener("mousedown", onDoc);
  }, [open]);

  const filtered = useMemo(() => {
    const q = query.trim().toLocaleLowerCase("tr");
    if (!q) return pages;
    return pages.filter(
      (p) =>
        p.title.toLocaleLowerCase("tr").includes(q) ||
        p.slug.toLocaleLowerCase("tr").includes(q),
    );
  }, [pages, query]);

  const navigate = (target: AdminPageSummaryDto) => {
    if (target.id === pageId) {
      setOpen(false);
      setConfirmTarget(null);
      return;
    }
    window.location.assign(editUrl(target.id));
  };

  const onPick = (target: AdminPageSummaryDto) => {
    if (target.id === pageId) {
      setOpen(false);
      return;
    }
    if (dirty) {
      setConfirmTarget(target);
      return;
    }
    navigate(target);
  };

  return (
    <div className="zc-page-switcher-anchor" ref={anchorRef}>
      <button
        type="button"
        className={`zc-page-switcher-trigger${open ? " is-open" : ""}`}
        aria-expanded={open}
        aria-controls={listId}
        onClick={() => {
          setOpen((v) => !v);
          setConfirmTarget(null);
        }}
        title="Sayfa değiştir"
      >
        <span className="zc-page-switcher-title">{title || "Sayfa"}</span>
        <span className="zc-page-switcher-slug">/{slug || "—"}</span>
        <span className="zc-page-switcher-caret" aria-hidden>
          ▾
        </span>
      </button>

      {open ? (
        <div
          className="zc-page-switcher-panel"
          id={listId}
          role="listbox"
          aria-label="Sayfalar"
        >
          {confirmTarget ? (
            <div className="zc-page-switcher-confirm">
              <p className="zc-page-switcher-confirm-text">
                Kaydedilmemiş değişiklikler var. «{confirmTarget.title}»
                sayfasına geçilsin mi? (Geç = sil)
              </p>
              <div className="zc-page-switcher-confirm-actions">
                <button
                  type="button"
                  className="zc-btn zc-btn-secondary"
                  onClick={() => setConfirmTarget(null)}
                >
                  Vazgeç
                </button>
                <button
                  type="button"
                  className="zc-btn"
                  onClick={() => navigate(confirmTarget)}
                >
                  Geç (sil)
                </button>
              </div>
            </div>
          ) : (
            <>
              <input
                type="search"
                className="zc-page-switcher-search"
                placeholder="Sayfa ara…"
                value={query}
                onChange={(e) => setQuery(e.target.value)}
                autoFocus
              />
              {loading ? (
                <p className="zc-muted zc-page-switcher-status">Yükleniyor…</p>
              ) : error ? (
                <p className="zc-page-switcher-status is-error">{error}</p>
              ) : filtered.length === 0 ? (
                <p className="zc-muted zc-page-switcher-status">Sonuç yok</p>
              ) : (
                <ul className="zc-page-switcher-list">
                  {filtered.map((p) => (
                    <li key={p.id}>
                      <button
                        type="button"
                        role="option"
                        aria-selected={p.id === pageId}
                        className={`zc-page-switcher-item${p.id === pageId ? " is-current" : ""}`}
                        onClick={() => onPick(p)}
                      >
                        <span className="zc-page-switcher-item-title">
                          {p.title}
                        </span>
                        <span className="zc-page-switcher-item-meta">
                          /{p.slug} · {p.status}
                          {p.hasUnpublishedChanges ? " · taslak farkı" : ""}
                        </span>
                      </button>
                    </li>
                  ))}
                </ul>
              )}
            </>
          )}
        </div>
      ) : null}
    </div>
  );
}
