import { useEffect, useId, useState } from "react";
import {
  fetchMediaAssets,
  formatMediaSize,
  isImageContentType,
  type MediaAssetDto,
} from "../lib/mediaApi";

export interface MediaPickerProps {
  open: boolean;
  onClose: () => void;
  onSelect: (asset: MediaAssetDto) => void;
}

export function MediaPicker({ open, onClose, onSelect }: MediaPickerProps) {
  const titleId = useId();
  const [assets, setAssets] = useState<MediaAssetDto[]>([]);
  const [status, setStatus] = useState<"idle" | "loading" | "error">("idle");
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    if (!open) return;

    let cancelled = false;
    setStatus("loading");
    setError(null);

    void fetchMediaAssets()
      .then((list) => {
        if (cancelled) return;
        setAssets(list);
        setStatus("idle");
      })
      .catch((err: unknown) => {
        if (cancelled) return;
        setStatus("error");
        setError(err instanceof Error ? err.message : "Picker açılamadı.");
      });

    return () => {
      cancelled = true;
    };
  }, [open]);

  useEffect(() => {
    if (!open) return;
    const onKey = (event: KeyboardEvent) => {
      if (event.key === "Escape") onClose();
    };
    window.addEventListener("keydown", onKey);
    return () => window.removeEventListener("keydown", onKey);
  }, [open, onClose]);

  if (!open) return null;

  return (
    <div
      className="zc-media-backdrop"
      role="presentation"
      onClick={onClose}
    >
      <div
        className="zc-media-dialog"
        role="dialog"
        aria-modal="true"
        aria-labelledby={titleId}
        onClick={(e) => e.stopPropagation()}
      >
        <header className="zc-media-dialog-head">
          <h2 id={titleId}>Medya seç</h2>
          <button
            type="button"
            className="zc-icon-btn"
            aria-label="Kapat"
            onClick={onClose}
          >
            ×
          </button>
        </header>
        <div className="zc-media-dialog-body">
          {status === "loading" ? (
            <p className="zc-muted">Yükleniyor…</p>
          ) : null}
          {status === "error" ? (
            <p className="zc-muted">{error}</p>
          ) : null}
          {status === "idle" && assets.length === 0 ? (
            <p className="zc-muted">
              Kütüphanede medya yok.{" "}
              <a href="/admin/media">/admin/media</a> üzerinden yükleyin.
            </p>
          ) : null}
          {status === "idle" && assets.length > 0 ? (
            <ul className="zc-media-grid">
              {assets.map((asset) => (
                <li key={asset.id}>
                  <button
                    type="button"
                    className="zc-media-card"
                    onClick={() => {
                      onSelect(asset);
                      onClose();
                    }}
                  >
                    <div className="zc-media-thumb">
                      {isImageContentType(asset.contentType) ? (
                        <img
                          src={asset.thumbUrl || asset.contentUrl}
                          alt={asset.altText || asset.fileName}
                          loading="lazy"
                        />
                      ) : (
                        <span className="zc-media-file" aria-hidden="true">
                          DOC
                        </span>
                      )}
                    </div>
                    <strong className="zc-media-name">{asset.fileName}</strong>
                    <span className="zc-media-size">
                      {formatMediaSize(asset.sizeBytes)}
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
