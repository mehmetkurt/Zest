import { useCanvasStore } from "../store/canvasStore";

export function Toolbar() {
  const pageId = useCanvasStore((s) => s.pageId);
  const dirty = useCanvasStore((s) => s.dirty);
  const addRow = useCanvasStore((s) => s.addRow);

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
      </div>
      <div className="zc-toolbar-actions">
        <button type="button" className="zc-btn" onClick={addRow}>
          + Satır
        </button>
      </div>
    </div>
  );
}
