import { useState } from "react";
import { useCanvasStore } from "../store/canvasStore";
import type { AutosaveStatus } from "../hooks/useAutosave";
import type { PublisherStatus } from "../hooks/usePreviewPublisher";
import { AreaSwitcher } from "./AreaSwitcher";
import { DevicePreviewToggle } from "./DevicePreviewToggle";
import { HistoryMenu } from "./HistoryMenu";
import { PageSwitcher } from "./PageSwitcher";
import { RevisionHistory } from "./RevisionHistory";

export function Toolbar(props: {
  previewUrl?: string;
  publisherStatus: PublisherStatus;
  autosaveStatus: AutosaveStatus;
  autosaveDetail?: string;
  studioMode?: boolean;
  /** Immersive Close → liste / returnUrl (Page Studio in-context). */
  closeUrl?: string;
  immersive?: boolean;
}) {
  const pageId = useCanvasStore((s) => s.pageId);
  const dirty = useCanvasStore((s) => s.dirty);
  const latestRevisionNumber = useCanvasStore((s) => s.latestRevisionNumber);
  const pastLength = useCanvasStore((s) => s.past.length);
  const futureLength = useCanvasStore((s) => s.future.length);
  const addRow = useCanvasStore((s) => s.addRow);
  const undo = useCanvasStore((s) => s.undo);
  const redo = useCanvasStore((s) => s.redo);
  const selection = useCanvasStore((s) => s.selection);
  const structureClipboard = useCanvasStore((s) => s.structureClipboard);
  const copyStructure = useCanvasStore((s) => s.copyStructure);
  const pasteStructure = useCanvasStore((s) => s.pasteStructure);
  const duplicateStructure = useCanvasStore((s) => s.duplicateStructure);
  const [revisionsOpen, setRevisionsOpen] = useState(false);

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

  const autosaveLabel =
    props.autosaveStatus === "saving"
      ? "Kaydediliyor…"
      : props.autosaveStatus === "pending"
        ? "Autosave bekliyor"
        : props.autosaveStatus === "saved"
          ? "Taslak kaydedildi"
          : props.autosaveStatus === "error"
            ? "Autosave hata"
            : dirty
              ? "Kaydedilmedi"
              : "Taslak hazır";

  return (
    <div className="zc-toolbar-wrap">
      <div className="zc-toolbar">
        <div className="zc-toolbar-meta">
          <strong>{props.studioMode ? "Page Studio" : "Zest Canvas"}</strong>
          <PageSwitcher />
          {props.studioMode ? (
            <span className="zc-badge is-live" title="Zest.Studio (Page Studio) aktif">
              Page Studio
            </span>
          ) : (
            <span className="zc-badge" title="Düz designer fallback">
              Fallback
            </span>
          )}
          {props.studioMode ? <AreaSwitcher /> : null}
          <span className="zc-muted">pageId: {pageId || "—"}</span>
          <span
            className={
              props.autosaveStatus === "error"
                ? "zc-badge is-error"
                : props.autosaveStatus === "saved" || (!dirty && props.autosaveStatus !== "pending")
                  ? "zc-badge is-live"
                  : dirty || props.autosaveStatus === "pending"
                    ? "zc-badge is-dirty"
                    : "zc-badge"
            }
            title={props.autosaveDetail}
          >
            {autosaveLabel}
          </span>
          <span
            className={
              props.publisherStatus === "connected"
                ? "zc-badge is-live"
                : "zc-badge"
            }
          >
            {statusLabel}
          </span>
          <span className="zc-badge">Rev #{latestRevisionNumber}</span>
        </div>
        <div className="zc-toolbar-actions">
          {props.closeUrl ? (
            <button
              type="button"
              className="zc-btn zc-btn-secondary zc-toolbar-close"
              onClick={() => {
                if (
                  dirty &&
                  !window.confirm(
                    "Kaydedilmemiş değişiklikler olabilir. Page Studio’dan çıkılsın mı?",
                  )
                ) {
                  return;
                }
                window.location.assign(props.closeUrl!);
              }}
              title="Page Studio’yu kapat — liste / önceki sayfa"
              data-zest-studio-close
            >
              Close
            </button>
          ) : null}
          <DevicePreviewToggle />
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
          <HistoryMenu />
          <button
            type="button"
            className="zc-btn zc-btn-secondary"
            disabled={!selection}
            onClick={() => copyStructure()}
            title="Yapıyı kopyala (Ctrl+C)"
          >
            Kopyala
          </button>
          <button
            type="button"
            className="zc-btn zc-btn-secondary"
            disabled={!structureClipboard}
            onClick={() => pasteStructure()}
            title="Yapıştır (Ctrl+V)"
          >
            Yapıştır
          </button>
          <button
            type="button"
            className="zc-btn zc-btn-secondary"
            disabled={!selection}
            onClick={() => duplicateStructure()}
            title="Çoğalt (Ctrl+D)"
          >
            Çoğalt
          </button>
          <button
            type="button"
            className={`zc-btn zc-btn-secondary${revisionsOpen ? " is-active" : ""}`}
            onClick={() => setRevisionsOpen((v) => !v)}
          >
            Revision’lar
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
      <RevisionHistory
        open={revisionsOpen}
        onClose={() => setRevisionsOpen(false)}
      />
    </div>
  );
}
