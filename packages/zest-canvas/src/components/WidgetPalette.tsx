import { useDraggable } from "@dnd-kit/core";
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
  const widgets = widgetRegistry.listForArea("content");

  return (
    <aside className="zc-palette" aria-label="Widget paleti">
      <h2 className="zc-palette-title">Widget’lar</h2>
      <p className="zc-palette-hint">
        Sürükleyip hücreye bırakın — content area + parent kısıtları
      </p>
      <ul className="zc-palette-list">
        {widgets.map((definition) => (
          <PaletteItem key={definition.type} definition={definition} />
        ))}
      </ul>
      <p className="zc-palette-footer">
        Marketplace yok — allowInAreas/allowedParents filtreli.
      </p>
      <PatternInserter />
    </aside>
  );
}
