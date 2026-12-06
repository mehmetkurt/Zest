import { useState, type CSSProperties } from "react";
import type { CanvasWidget } from "../types/canvas";
import type { MediaAssetDto } from "../lib/mediaApi";
import { useCanvasStore } from "../store/canvasStore";
import { widgetRegistry } from "../widgets/registry";
import { InlineEditable } from "./InlineEditable";
import { MediaPicker } from "./MediaPicker";

function parseConfig(configJson?: string | null): Record<string, unknown> {
  if (!configJson) return {};
  try {
    const value = JSON.parse(configJson) as unknown;
    return value && typeof value === "object"
      ? (value as Record<string, unknown>)
      : {};
  } catch {
    return {};
  }
}

function str(config: Record<string, unknown>, key: string, fallback = ""): string {
  const v = config[key];
  return v == null ? fallback : String(v);
}

export type WidgetLivePreviewProps = {
  widget: CanvasWidget;
  rowId?: string;
  cellId?: string;
  selected?: boolean;
};

/**
 * Edit canvas canlı önizleme — public Default tema ruhuna yakın WYSIWYG.
 * Theme CSS inject etmez; zc-live-* token’ları public sınıf ruhunu taşır.
 * Metin alanları: çift tık / Enter → contenteditable (inline).
 */
export function WidgetLivePreview({
  widget,
  rowId,
  cellId,
  selected = false,
}: WidgetLivePreviewProps) {
  const config = parseConfig(widget.configJson);
  const type = widget.type;
  const canInline = Boolean(rowId && cellId);

  const inline = (
    fieldKey: string,
    opts: {
      as: "h1" | "h2" | "h3" | "p" | "span" | "strong";
      className: string;
      fallback?: string;
      multiline?: boolean;
      style?: CSSProperties;
      /** Boş değerde hiç render etme (hero secondary CTA). */
      hideIfEmpty?: boolean;
    },
  ) => {
    const value = str(config, fieldKey);
    if (opts.hideIfEmpty && !value) return null;
    if (!canInline || !rowId || !cellId) {
      const Tag = opts.as;
      const text = value || opts.fallback || "";
      if (!text && opts.hideIfEmpty) return null;
      return (
        <Tag className={opts.className} style={opts.style}>
          {text || opts.fallback}
        </Tag>
      );
    }
    return (
      <InlineEditable
        widgetId={widget.id}
        rowId={rowId}
        cellId={cellId}
        fieldKey={fieldKey}
        value={value}
        fallback={opts.fallback}
        as={opts.as}
        className={opts.className}
        style={opts.style}
        multiline={opts.multiline}
        selected={selected}
      />
    );
  };

  if (type === "heading") {
    const align = str(config, "titleAlign", "left");
    const color = str(config, "titleColor");
    return inline("text", {
      as: "h2",
      className: "zc-live-heading",
      fallback: "Başlık",
      style: {
        textAlign: align as "left" | "center" | "right",
        ...(color ? { color } : null),
      },
    });
  }

  if (type === "text") {
    const align = str(config, "textAlign", "left");
    const color = str(config, "textColor");
    return inline("text", {
      as: "p",
      className: "zc-live-text",
      fallback: "Metin",
      multiline: true,
      style: {
        textAlign: align as "left" | "center" | "right",
        ...(color ? { color } : null),
      },
    });
  }

  if (type === "image") {
    return (
      <ImageLivePreview
        widget={widget}
        rowId={rowId}
        cellId={cellId}
        config={config}
        selected={selected}
        canInline={canInline}
      />
    );
  }

  if (type === "callout") {
    return (
      <aside className="zc-live-callout">
        {inline("title", {
          as: "strong",
          className: "zc-live-callout-title",
          fallback: "Not",
        })}
        {inline("text", {
          as: "p",
          className: "zc-live-callout-text",
          fallback: "",
          multiline: true,
        })}
      </aside>
    );
  }

  if (type === "hero-slideshow") {
    const src = str(config, "src");
    return (
      <section
        className="zc-live-hero"
        style={src ? { backgroundImage: `url(${src})` } : undefined}
        data-has-media={src ? "1" : "0"}
      >
        <div className="zc-live-hero-inner">
          {inline("eyebrow", {
            as: "p",
            className: "zc-live-hero-eyebrow",
            hideIfEmpty: true,
          })}
          {inline("headline", {
            as: "h1",
            className: "zc-live-hero-headline",
            fallback: "Hero başlık",
          })}
          {inline("support", {
            as: "p",
            className: "zc-live-hero-support",
            hideIfEmpty: true,
            multiline: true,
          })}
          <div className="zc-live-hero-actions">
            {inline("ctaPrimaryLabel", {
              as: "span",
              className: "zc-live-cta zc-live-cta--primary",
              fallback: "CTA",
            })}
            {inline("ctaSecondaryLabel", {
              as: "span",
              className: "zc-live-cta zc-live-cta--secondary",
              hideIfEmpty: true,
            })}
          </div>
        </div>
      </section>
    );
  }

  // Diğer widget’lar — etiket + önizleme metni (tema HTML’si host’ta)
  const label = widgetRegistry.labelFor(type);
  const preview = widgetRegistry.previewText(type, widget.configJson);
  return (
    <div className="zc-live-fallback" data-widget-type={type}>
      <span className="zc-live-fallback-label">{label}</span>
      <p className="zc-live-fallback-preview">{preview}</p>
    </div>
  );
}

function ImageLivePreview(props: {
  widget: CanvasWidget;
  rowId?: string;
  cellId?: string;
  config: Record<string, unknown>;
  selected: boolean;
  canInline: boolean;
}) {
  const { widget, rowId, cellId, config, selected, canInline } = props;
  const updateWidget = useCanvasStore((s) => s.updateWidget);
  const [pickerOpen, setPickerOpen] = useState(false);
  const src = str(config, "src");
  const alt = str(config, "alt", "Görsel");

  const applyAsset = (asset: MediaAssetDto) => {
    if (!rowId || !cellId) return;
    updateWidget(rowId, cellId, widget.id, {
      configJson: JSON.stringify({
        ...config,
        src: asset.contentUrl,
        mediaId: asset.id,
        alt: asset.altText || asset.fileName || alt,
      }),
    });
  };

  if (!src) {
    return (
      <div className="zc-live-image-empty" data-selected={selected ? "1" : "0"}>
        <p className="zc-live-muted">Görsel yok</p>
        {canInline ? (
          <>
            <button
              type="button"
              className="zc-btn zc-btn-secondary"
              onClick={(e) => {
                e.stopPropagation();
                setPickerOpen(true);
              }}
            >
              Medyadan seç
            </button>
            <p className="zc-field-hint">veya sağ panelde URL / alt</p>
            <MediaPicker
              open={pickerOpen}
              onClose={() => setPickerOpen(false)}
              onSelect={applyAsset}
            />
          </>
        ) : (
          <p className="zc-field-hint">Özelliklerden medya seçin</p>
        )}
      </div>
    );
  }

  return (
    <figure className="zc-live-figure">
      <img className="zc-live-image" src={src} alt={alt} />
      {selected && canInline ? (
        <figcaption className="zc-live-image-meta">
          <span className="zc-field-hint">{alt}</span>
          <button
            type="button"
            className="zc-chip"
            onClick={(e) => {
              e.stopPropagation();
              setPickerOpen(true);
            }}
          >
            Değiştir
          </button>
          <MediaPicker
            open={pickerOpen}
            onClose={() => setPickerOpen(false)}
            onSelect={applyAsset}
          />
        </figcaption>
      ) : null}
    </figure>
  );
}
