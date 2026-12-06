import type { CanvasWidget } from "../types/canvas";
import { widgetRegistry } from "../widgets/registry";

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

/**
 * Edit canvas canlı önizleme — public tema HTML’ine yakın WYSIWYG (yaklaşık).
 * Theme CSS inject etmez; zc-live-* token’ları public sınıf ruhunu taşır.
 */
export function WidgetLivePreview({ widget }: { widget: CanvasWidget }) {
  const config = parseConfig(widget.configJson);
  const type = widget.type;

  if (type === "heading") {
    const align = str(config, "titleAlign", "left");
    const color = str(config, "titleColor");
    return (
      <h2
        className="zc-live-heading"
        style={{
          textAlign: align as "left" | "center" | "right",
          ...(color ? { color } : null),
        }}
      >
        {str(config, "text", "Başlık")}
      </h2>
    );
  }

  if (type === "text") {
    const align = str(config, "textAlign", "left");
    const color = str(config, "textColor");
    return (
      <p
        className="zc-live-text"
        style={{
          textAlign: align as "left" | "center" | "right",
          ...(color ? { color } : null),
        }}
      >
        {str(config, "text", "Metin")}
      </p>
    );
  }

  if (type === "image") {
    const src = str(config, "src");
    const alt = str(config, "alt", "Görsel");
    if (!src) {
      return <p className="zc-live-muted">Görsel yok — medya seçin</p>;
    }
    return (
      <figure className="zc-live-figure">
        <img className="zc-live-image" src={src} alt={alt} />
      </figure>
    );
  }

  if (type === "callout") {
    return (
      <aside className="zc-live-callout">
        <strong className="zc-live-callout-title">
          {str(config, "title", "Not")}
        </strong>
        <p className="zc-live-callout-text">{str(config, "text")}</p>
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
          {str(config, "eyebrow") ? (
            <p className="zc-live-hero-eyebrow">{str(config, "eyebrow")}</p>
          ) : null}
          <h1 className="zc-live-hero-headline">
            {str(config, "headline", "Hero başlık")}
          </h1>
          {str(config, "support") ? (
            <p className="zc-live-hero-support">{str(config, "support")}</p>
          ) : null}
          <div className="zc-live-hero-actions">
            <span className="zc-live-cta zc-live-cta--primary">
              {str(config, "ctaPrimaryLabel", "CTA")}
            </span>
            {str(config, "ctaSecondaryLabel") ? (
              <span className="zc-live-cta zc-live-cta--secondary">
                {str(config, "ctaSecondaryLabel")}
              </span>
            ) : null}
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
