import { useEffect, useState } from "react";
import { useCanvasStore } from "../store/canvasStore";
import type { AutosaveStatus } from "../hooks/useAutosave";
import type { PublisherStatus } from "../hooks/usePreviewPublisher";
import { withDraftQueryIfNeeded } from "../lib/publicReturnUrl";
import { AreaSwitcher } from "./AreaSwitcher";
import { DevicePreviewToggle } from "./DevicePreviewToggle";
import { HistoryMenu } from "./HistoryMenu";
import { PageSwitcher } from "./PageSwitcher";
import { RevisionHistory } from "./RevisionHistory";

const CLIPBOARD_KIND_LABEL: Record<"row" | "cell" | "widget", string> = {
  row: "satır",
  cell: "hücre",
  widget: "widget",
};

export function Toolbar(props: {
  previewUrl?: string;
  publisherStatus: PublisherStatus;
  autosaveStatus: AutosaveStatus;
  autosaveDetail?: string;
  studioMode?: boolean;
  /** Immersive Close → liste / returnUrl (Page Studio in-context). */
  closeUrl?: string;
  immersive?: boolean;
  /** Debounce beklemeden taslak kaydet (Save ≠ Publish). */
  onSaveDraft?: () => Promise<void>;
}) {
  const pageId = useCanvasStore((s) => s.pageId);
  const dirty = useCanvasStore((s) => s.dirty);
  const hasUnpublishedChanges = useCanvasStore((s) => s.hasUnpublishedChanges);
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
  const [savingManual, setSavingManual] = useState(false);
  const [clipHint, setClipHint] = useState<string | null>(null);

  const canCopy =
    selection != null &&
    (selection.kind === "row" || selection.kind === "widget");

  useEffect(() => {
    if (!clipHint) return;
    const t = window.setTimeout(() => setClipHint(null), 1800);
    return () => window.clearTimeout(t);
  }, [clipHint]);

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
    props.autosaveStatus === "saving" || savingManual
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

  const dirtyBadgeClass =
    props.autosaveStatus === "error"
      ? "zc-badge is-error"
      : props.autosaveStatus === "saved" ||
          (!dirty && props.autosaveStatus !== "pending")
        ? "zc-badge is-live"
        : dirty || props.autosaveStatus === "pending"
          ? "zc-badge is-dirty"
          : "zc-badge";

  const saveDraft = async () => {
    if (!props.onSaveDraft || savingManual) return;
    setSavingManual(true);
    try {
      await props.onSaveDraft();
    } finally {
      setSavingManual(false);
    }
  };

  const focusPublish = async () => {
    // Yayınlamadan önce pending autosave flush — aksi halde eski draft live’a gider.
    if (props.onSaveDraft && (dirty || props.autosaveStatus === "pending")) {
      setSavingManual(true);
      try {
        await props.onSaveDraft();
      } finally {
        setSavingManual(false);
      }
    }

    const form =
      document.querySelector<HTMLFormElement>(".zest-pages-publish") ??
      document.querySelector<HTMLFormElement>(
        'form[action*="/publish"]',
      );
    if (!form) {
      window.alert(
        "Yayınla zorunlu (Kaydet ≠ Yayınla). Host şeridindeki Yayınla’yı kullanın — Kaydet yalnız taslak yazar; canlı site değişmez.",
      );
      return;
    }
    form.scrollIntoView({ behavior: "smooth", block: "nearest" });
    const btn =
      form.querySelector<HTMLButtonElement>('button[type="submit"]') ??
      form.querySelector<HTMLButtonElement>("button");
    btn?.focus();
    window.alert(
      "Taslak kaydedildi. Canlıya almak için host şeridindeki Yayınla’ya basın.\n(Public’te taslak önizleme: ?zest_draft=1)",
    );
  };

  const closeStudio = () => {
    if (!props.closeUrl) return;
    const target = withDraftQueryIfNeeded(
      props.closeUrl,
      hasUnpublishedChanges,
      dirty,
    );
    const draftHint =
      target.includes("zest_draft=") && target !== props.closeUrl
        ? "\nYayınlanmamış taslak → Public ?zest_draft=1 (canlı için Yayınla zorunlu)."
        : "";
    if (
      dirty &&
      !window.confirm(
        "Kaydedilmemiş değişiklikler var. Çıkarsanız kaybolabilir. Page Studio’dan çıkılsın mı?\n(Kaydet ≠ Yayınla — önce Kaydet’e basabilirsiniz.)" +
          draftHint,
      )
    ) {
      return;
    }
    if (
      !dirty &&
      draftHint &&
      !window.confirm(
        "Yayınlanmamış taslak var. Public taslak önizlemeye (?zest_draft=1) dönülsün mü?\nCanlı site değişmez — Yayınla zorunlu.",
      )
    ) {
      window.location.assign(props.closeUrl);
      return;
    }
    window.location.assign(target);
  };

  const onCopy = () => {
    if (!canCopy) return;
    if (copyStructure()) {
      const kind = selection?.kind;
      setClipHint(
        kind === "row" || kind === "widget"
          ? `Kopyalandı (${CLIPBOARD_KIND_LABEL[kind]})`
          : "Kopyalandı",
      );
    }
  };

  const onPaste = () => {
    if (!structureClipboard) return;
    if (pasteStructure()) {
      setClipHint(
        `Yapıştırıldı (${CLIPBOARD_KIND_LABEL[structureClipboard.kind]})`,
      );
    }
  };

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
          <span className={dirtyBadgeClass} title={props.autosaveDetail}>
            {autosaveLabel}
          </span>
          {dirty ? (
            <span
              className="zc-badge is-dirty"
              title="Yerel değişiklik henüz taslağa yazılmadı"
              data-zest-dirty="1"
            >
              Kaydedilmedi
            </span>
          ) : null}
          {hasUnpublishedChanges && !dirty ? (
            <span
              className="zc-badge is-unpublished"
              title="Taslak canlıdan farklı — Yayınla ayrı adımdır"
              data-zest-unpublished="1"
            >
              Yayınlanmamış
            </span>
          ) : null}
          <span
            className="zc-toolbar-sep-hint"
            title="Kaydet taslağı yazar; Yayınla canlıya alır"
          >
            Kaydet ≠ Yayınla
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
          {clipHint ? (
            <span className="zc-badge is-live" role="status" data-zest-clip-hint>
              {clipHint}
            </span>
          ) : null}
        </div>
        <div className="zc-toolbar-actions">
          {props.closeUrl ? (
            <button
              type="button"
              className="zc-btn zc-btn-secondary zc-toolbar-close"
              onClick={closeStudio}
              title="Page Studio’yu kapat — liste / önceki sayfa (?zest_draft ile taslak)"
              data-zest-studio-close
            >
              Close
            </button>
          ) : null}
          <button
            type="button"
            className="zc-btn zc-btn-secondary"
            disabled={!dirty || savingManual || !props.onSaveDraft}
            onClick={() => void saveDraft()}
            title="Taslağı şimdi kaydet (Save ≠ Publish)"
            data-zest-save-draft
          >
            Kaydet
          </button>
          <button
            type="button"
            className="zc-btn zc-btn-secondary"
            onClick={() => void focusPublish()}
            title="Önce taslak flush, sonra host Yayınla (Save ≠ Publish)"
            data-zest-focus-publish
          >
            Yayınla…
          </button>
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
            disabled={!canCopy}
            onClick={onCopy}
            title="Satır veya widget kopyala (Ctrl/Cmd+C)"
          >
            Kopyala
          </button>
          <button
            type="button"
            className="zc-btn zc-btn-secondary"
            disabled={!structureClipboard}
            onClick={onPaste}
            title="Yapıştır (Ctrl/Cmd+V)"
          >
            Yapıştır
          </button>
          <button
            type="button"
            className="zc-btn zc-btn-secondary"
            disabled={!canCopy}
            onClick={() => {
              if (duplicateStructure()) {
                setClipHint("Çoğaltıldı");
              }
            }}
            title="Çoğalt (Ctrl/Cmd+D)"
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
