import { useDraggable } from "@dnd-kit/core";
import { LAYOUT_AREA_LABELS } from "../core/layoutAreas";
import { useCanvasStore } from "../store/canvasStore";
import { widgetRegistry } from "../widgets/registry";
import type { WidgetDefinition } from "../widgets/types";
import { PatternInserter } from "./PatternInserter";

export const PALETTE_PREFIX = "palette:";

export function paletteDragId(type: string): string {
  return `${PALETTE_PREFIX}${type}`;
}

export function parsePaletteType(id: string): string | null {
  if (!id.startsWith(PALETTE_PREFIX)) return null;
  const type = id.slice(PALETTE_PREFIX.length);
  return type || null;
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

export function WidgetPalette() {
  const activeArea = useCanvasStore((s) => s.activeArea);
  const widgets = widgetRegistry.listForArea(activeArea);

  return (
    <aside className="zc-palette" aria-label="Widget paleti">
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
      <p className="zc-palette-footer">
        Marketplace yok — allowInAreas/allowedParents.
      </p>
      {activeArea === "content" ? <PatternInserter /> : null}
    </aside>
  );
}
