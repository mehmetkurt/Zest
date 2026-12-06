import { useDraggable } from "@dnd-kit/core";
import { LAYOUT_AREA_LABELS } from "../core/layoutAreas";
import {
  listCanvasPatternsByCategory,
  type CanvasPatternDefinition,
} from "../patterns";
import { useCanvasStore } from "../store/canvasStore";
import { widgetRegistry } from "../widgets/registry";
import type { WidgetDefinition } from "../widgets/types";

export const PALETTE_PREFIX = "palette:";

export function paletteDragId(type: string): string {
  return `${PALETTE_PREFIX}${type}`;
}

export function parsePaletteType(id: string): string | null {
  if (!id.startsWith(PALETTE_PREFIX)) return null;
  const type = id.slice(PALETTE_PREFIX.length);
  return type || null;
}

function structureIcon(id: string): string {
  if (id.includes("columns")) return "▥";
  if (id.includes("cover")) return "▣";
  if (id.includes("media-text") || id.includes("text-media")) return "▣☰";
  if (id.includes("callout")) return "✉";
  if (id.includes("cta")) return "→";
  if (id.includes("faq")) return "?";
  if (id.includes("trust")) return "◆";
  if (id.includes("quote")) return "❝";
  return "☰";
}

function PaletteItem({ definition }: { definition: WidgetDefinition }) {
  const { attributes, listeners, setNodeRef, isDragging } = useDraggable({
    id: paletteDragId(definition.type),
    data: {
      source: "palette" as const,
      widgetType: definition.type,
    },
  });

  return (
    <li>
      <button
        type="button"
        ref={setNodeRef}
        className={`zc-palette-item${isDragging ? " is-dragging" : ""}`}
        title={`${definition.label} — sürükleyip hücreye bırak`}
        {...attributes}
        {...listeners}
      >
        <span className="zc-palette-grip" aria-hidden>
          ⋮⋮
        </span>
        <span className="zc-palette-item-body">
          <span className="zc-palette-item-label">{definition.label}</span>
          {definition.description ? (
            <span className="zc-palette-item-desc">{definition.description}</span>
          ) : null}
        </span>
      </button>
    </li>
  );
}

function PatternButton({
  pattern,
  icon,
}: {
  pattern: CanvasPatternDefinition;
  icon: string;
}) {
  const insertPattern = useCanvasStore((s) => s.insertPattern);
  return (
    <li>
      <button
        type="button"
        className="zc-palette-item zc-pattern-item"
        title={`${pattern.label} — draft sonuna ekle`}
        onClick={() => insertPattern(pattern.id)}
      >
        <span className="zc-palette-grip" aria-hidden>
          {icon}
        </span>
        <span className="zc-palette-item-body">
          <span className="zc-palette-item-label">{pattern.label}</span>
          <span className="zc-palette-item-desc">{pattern.description}</span>
        </span>
      </button>
    </li>
  );
}

export function WidgetPalette() {
  const activeArea = useCanvasStore((s) => s.activeArea);
  const widgets = widgetRegistry.listForArea(activeArea);
  const structure =
    activeArea === "content" ? listCanvasPatternsByCategory("structure") : [];
  const contentPatterns =
    activeArea === "content" ? listCanvasPatternsByCategory("content") : [];

  return (
    <aside className="zc-palette" aria-label="Widget paleti">
      {structure.length > 0 ? (
        <section className="zc-palette-section" aria-label="Yapı blokları">
          <h2 className="zc-palette-title">Yapı</h2>
          <p className="zc-palette-hint">
            Title / Cover / Columns / Media / CTA / FAQ — mevcut widget’larla
          </p>
          <ul className="zc-palette-list">
            {structure.map((pattern) => (
              <PatternButton
                key={pattern.id}
                pattern={pattern}
                icon={structureIcon(pattern.id)}
              />
            ))}
          </ul>
        </section>
      ) : null}

      <section className="zc-palette-section" aria-label="Widget’lar">
        <h2 className="zc-palette-title">Widget’lar</h2>
        <p className="zc-palette-hint">
          {LAYOUT_AREA_LABELS[activeArea]} Area — StudioDropPolicy filtreli
        </p>
        <ul className="zc-palette-list">
          {widgets.map((definition) => (
            <PaletteItem key={definition.type} definition={definition} />
          ))}
        </ul>
        {widgets.length === 0 ? (
          <p className="zc-muted">Bu Area için uygun widget yok.</p>
        ) : null}
      </section>

      {contentPatterns.length > 0 ? (
        <section className="zc-palette-section" aria-label="İçerik kalıpları">
          <h2 className="zc-palette-title">Kalıplar</h2>
          <p className="zc-palette-hint">Hazır satır ekle — draft’a append</p>
          <ul className="zc-palette-list">
            {contentPatterns.map((pattern) => (
              <PatternButton key={pattern.id} pattern={pattern} icon="⊞" />
            ))}
          </ul>
          <p className="zc-palette-footer">
            Marketplace yok — contribution:{" "}
            <code>registerCanvasPattern</code> · {structure.length + contentPatterns.length}{" "}
            kalıp.
          </p>
        </section>
      ) : (
        <p className="zc-palette-footer">
          Marketplace yok — allowInAreas/allowedParents.
        </p>
      )}
    </aside>
  );
}
