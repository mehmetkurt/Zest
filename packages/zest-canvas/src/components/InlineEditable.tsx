import {
  useEffect,
  useRef,
  useState,
  type CSSProperties,
  type KeyboardEvent,
  type MouseEvent,
} from "react";
import { findWidgetDeep } from "../lib/nestedRows";
import { useCanvasStore } from "../store/canvasStore";

export type InlineEditableProps = {
  widgetId: string;
  rowId: string;
  cellId: string;
  /** configJson alanı (text, title, headline…). */
  fieldKey: string;
  value: string;
  fallback?: string;
  as?: "h1" | "h2" | "h3" | "p" | "span" | "strong";
  className?: string;
  style?: CSSProperties;
  /** Tek satır: Enter kaydeder. Çok satır: Enter satır kırar, blur kaydeder. */
  multiline?: boolean;
  /** Seçili widget’ta Enter / F2 ile düzenlemeye gir. */
  selected?: boolean;
};

/**
 * Canvas üzerinde contenteditable — çift tık veya seçiliyken Enter → yaz.
 * History `widget:{id}` ile birleşir (Settings drawer ile aynı coalesce).
 */
export function InlineEditable({
  widgetId,
  rowId,
  cellId,
  fieldKey,
  value,
  fallback = "",
  as: Tag = "p",
  className,
  style,
  multiline = false,
  selected = false,
}: InlineEditableProps) {
  const updateWidget = useCanvasStore((s) => s.updateWidget);
  const select = useCanvasStore((s) => s.select);
  const [editing, setEditing] = useState(false);
  const ref = useRef<HTMLElement | null>(null);
  const startValue = useRef(value);

  const display = value || fallback;

  useEffect(() => {
    if (!editing || !ref.current) return;
    const el = ref.current;
    el.textContent = startValue.current || fallback;
    el.focus();
    const range = document.createRange();
    range.selectNodeContents(el);
    range.collapse(false);
    const sel = window.getSelection();
    sel?.removeAllRanges();
    sel?.addRange(range);
  }, [editing, fallback]);

  const readConfig = (): Record<string, unknown> => {
    const loc = findWidgetDeep(useCanvasStore.getState().rows, widgetId);
    if (!loc?.widget.configJson) return {};
    try {
      const parsed = JSON.parse(loc.widget.configJson) as unknown;
      return parsed && typeof parsed === "object"
        ? (parsed as Record<string, unknown>)
        : {};
    } catch {
      return {};
    }
  };

  const patchField = (nextText: string) => {
    const config = readConfig();
    if (String(config[fieldKey] ?? "") === nextText) return;
    updateWidget(rowId, cellId, widgetId, {
      configJson: JSON.stringify({ ...config, [fieldKey]: nextText }),
    });
  };

  const commit = (raw: string) => {
    const nextText = raw.replace(/\u00a0/g, " ").trimEnd();
    patchField(nextText);
    setEditing(false);
  };

  const cancel = () => {
    if (ref.current) {
      ref.current.textContent = startValue.current || fallback;
    }
    setEditing(false);
  };

  const beginEdit = (e?: MouseEvent) => {
    e?.stopPropagation();
    e?.preventDefault();
    startValue.current = value;
    select({ kind: "widget", rowId, cellId, widgetId });
    setEditing(true);
  };

  const onKeyDownHost = (e: KeyboardEvent) => {
    if (editing) {
      if (e.key === "Escape") {
        e.preventDefault();
        e.stopPropagation();
        cancel();
        return;
      }
      if (!multiline && e.key === "Enter") {
        e.preventDefault();
        e.stopPropagation();
        commit(ref.current?.innerText ?? "");
        return;
      }
      e.stopPropagation();
      return;
    }
    if (selected && (e.key === "Enter" || e.key === "F2")) {
      e.preventDefault();
      e.stopPropagation();
      beginEdit();
    }
  };

  return (
    <Tag
      ref={ref as never}
      className={`${className ?? ""}${editing ? " is-inline-editing" : ""}`.trim()}
      style={style}
      contentEditable={editing}
      suppressContentEditableWarning
      data-inline-field={fieldKey}
      data-inline-editing={editing ? "1" : "0"}
      role={editing ? "textbox" : undefined}
      aria-multiline={multiline || undefined}
      tabIndex={selected || editing ? 0 : -1}
      title={editing ? undefined : "Çift tıkla veya Enter — yaz"}
      onDoubleClick={beginEdit}
      onKeyDown={onKeyDownHost}
      onBlur={() => {
        if (editing) commit(ref.current?.innerText ?? "");
      }}
      onInput={() => {
        if (!editing || !ref.current) return;
        const nextText = (ref.current.innerText ?? "").replace(/\u00a0/g, " ");
        patchField(nextText);
      }}
      onClick={(e) => {
        if (editing) e.stopPropagation();
      }}
    >
      {editing ? null : display}
    </Tag>
  );
}
