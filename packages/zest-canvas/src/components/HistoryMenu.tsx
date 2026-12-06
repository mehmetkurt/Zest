import { useState } from "react";
import { useCanvasStore } from "../store/canvasStore";

/** Anlamlı undo geçmişi — etiketli adımlar (RevisionHistory ≠ publish). */
export function HistoryMenu() {
  const past = useCanvasStore((s) => s.past);
  const undoTo = useCanvasStore((s) => s.undoTo);
  const [open, setOpen] = useState(false);

  if (past.length === 0) {
    return (
      <button
        type="button"
        className="zc-btn zc-btn-secondary"
        disabled
        title="Henüz geri alınacak adım yok"
      >
        Geçmiş
      </button>
    );
  }

  const recent = [...past].reverse().slice(0, 12);

  return (
    <div className="zc-history-menu">
      <button
        type="button"
        className={`zc-btn zc-btn-secondary${open ? " is-active" : ""}`}
        aria-expanded={open}
        aria-haspopup="listbox"
        onClick={() => setOpen((v) => !v)}
        title="Anlamlı undo geçmişi"
        data-zest-history-menu
      >
        Geçmiş ({past.length})
      </button>
      {open ? (
        <ul className="zc-history-list" role="listbox" aria-label="Undo geçmişi">
          {recent.map((entry, i) => {
            const steps = i + 1;
            return (
              <li key={`${entry.at}-${i}`}>
                <button
                  type="button"
                  className="zc-history-item"
                  onClick={() => {
                    undoTo(steps);
                    setOpen(false);
                  }}
                >
                  <span className="zc-history-label">{entry.label}</span>
                  <span className="zc-history-meta">−{steps}</span>
                </button>
              </li>
            );
          })}
        </ul>
      ) : null}
    </div>
  );
}
