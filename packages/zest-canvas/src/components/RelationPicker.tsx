import { useEffect, useId, useMemo, useState } from "react";
import {
  fetchRelationLookup,
  type StudioRelationLookupItem,
} from "../lib/relationApi";

export type RelationPickerProps = {
  open: boolean;
  target: string;
  title?: string;
  onClose: () => void;
  onSelect: (item: StudioRelationLookupItem) => void;
};

/** A5 — Relation hedef seçici (sayfa / katalog slug). */
export function RelationPicker({
  open,
  target,
  title,
  onClose,
  onSelect,
}: RelationPickerProps) {
  const titleId = useId();
  const [items, setItems] = useState<StudioRelationLookupItem[]>([]);
  const [query, setQuery] = useState("");
  const [status, setStatus] = useState<"idle" | "loading" | "error">("idle");
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!open) return;
    const ac = new AbortController();
    setStatus("loading");
    setError(null);
    setQuery("");
    void fetchRelationLookup(target, ac.signal)
      .then((list) => {
        if (ac.signal.aborted) return;
        setItems(list);
        setStatus("idle");
      })
      .catch((err: unknown) => {
        if (ac.signal.aborted) return;
        setStatus("error");
        setError(err instanceof Error ? err.message : "Picker açılamadı.");
      });
    return () => ac.abort();
  }, [open, target]);

  useEffect(() => {
    if (!open) return;
    const onKey = (event: KeyboardEvent) => {
      if (event.key === "Escape") onClose();
    };
    window.addEventListener("keydown", onKey);
    return () => window.removeEventListener("keydown", onKey);
  }, [open, onClose]);

  const filtered = useMemo(() => {
    const q = query.trim().toLowerCase();
    if (!q) return items;
    return items.filter(
      (item) =>
        item.label.toLowerCase().includes(q) ||
        item.value.toLowerCase().includes(q) ||
        (item.secondary ?? "").toLowerCase().includes(q),
    );
  }, [items, query]);

  if (!open) return null;

  return (
    <div
      className="zc-media-backdrop"
      role="presentation"
      onClick={onClose}
    >
      <div
        className="zc-media-dialog zc-relation-dialog"
        role="dialog"
        aria-modal="true"
        aria-labelledby={titleId}
        onClick={(e) => e.stopPropagation()}
      >
        <header className="zc-media-dialog-head">
          <h2 id={titleId}>{title ?? `Seç · ${target}`}</h2>
          <button
            type="button"
            className="zc-icon-btn"
            aria-label="Kapat"
            onClick={onClose}
          >
            ×
          </button>
        </header>
        <div className="zc-relation-toolbar">
          <input
            type="search"
            className="zc-relation-search"
            placeholder="Ara (başlık / slug)…"
            value={query}
            onChange={(e) => setQuery(e.target.value)}
            autoFocus
          />
        </div>
        <div className="zc-media-dialog-body">
          {status === "loading" ? (
            <p className="zc-muted">Yükleniyor…</p>
          ) : null}
          {status === "error" ? <p className="zc-muted">{error}</p> : null}
          {status === "idle" && filtered.length === 0 ? (
            <p className="zc-muted">
              Sonuç yok. Katalog/sayfa kaydı ekleyin veya aramayı temizleyin.
            </p>
          ) : null}
          {status === "idle" && filtered.length > 0 ? (
            <ul className="zc-relation-list">
              {filtered.map((item) => (
                <li key={item.id}>
                  <button
                    type="button"
                    className="zc-relation-row"
                    onClick={() => {
                      onSelect(item);
                      onClose();
                    }}
                  >
                    <span className="zc-relation-label">{item.label}</span>
                    <span className="zc-muted">
                      {item.value}
                      {item.secondary ? ` · ${item.secondary}` : ""}
                    </span>
                  </button>
                </li>
              ))}
            </ul>
          ) : null}
        </div>
      </div>
    </div>
  );
}
