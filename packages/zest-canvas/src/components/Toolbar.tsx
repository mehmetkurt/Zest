import { useCanvasStore } from "../store/canvasStore";
import type { PublisherStatus } from "../hooks/usePreviewPublisher";

export function Toolbar(props: {
  previewUrl?: string;
  publisherStatus: PublisherStatus;
}) {
  const pageId = useCanvasStore((s) => s.pageId);
  const dirty = useCanvasStore((s) => s.dirty);
  const pastLength = useCanvasStore((s) => s.past.length);
  const futureLength = useCanvasStore((s) => s.future.length);
  const addRow = useCanvasStore((s) => s.addRow);
  const undo = useCanvasStore((s) => s.undo);
  const redo = useCanvasStore((s) => s.redo);

  const statusLabel =
    props.publisherStatus === "connected"
      ? "Preview bağlı"
      : props.publisherStatus === "connecting"
        ? "Preview bağlanıyor"
        : props.publisherStatus === "error"
          ? "Preview hata"
          : props.publisherStatus === "disconnected"
            ? "Preview kopuk"
            : "Preview kapalı";

  return (
    <div className="zc-toolbar">
      <div className="zc-toolbar-meta">
        <strong>Zest Canvas</strong>
        <span className="zc-muted">pageId: {pageId || "—"}</span>
        {dirty ? (
          <span className="zc-badge is-dirty">Yerel değişiklik</span>
        ) : (
          <span className="zc-badge">Hazır</span>
        )}
        <span
          className={
            props.publisherStatus === "connected"
              ? "zc-badge is-live"
              : "zc-badge"
          }
        >
          {statusLabel}
        </span>
      </div>
      <div className="zc-toolbar-actions">
        <button
          type="button"
          className="zc-btn zc-btn-secondary"
          disabled={pastLength === 0}
          onClick={undo}
          title="Geri al (Ctrl+Z)"
        >
          Geri al
        </button>
        <button
          type="button"
          className="zc-btn zc-btn-secondary"
          disabled={futureLength === 0}
          onClick={redo}
          title="Yinele (Ctrl+Shift+Z)"
        >
          Yinele
        </button>
        {props.previewUrl ? (
          <a
            className="zc-btn zc-btn-secondary"
            href={props.previewUrl}
            target="zest-preview"
            rel="noreferrer"
          >
            Önizleme
          </a>
        ) : null}
        <button type="button" className="zc-btn" onClick={addRow}>
          + Satır
        </button>
      </div>
    </div>
  );
}
