import {
  DEFAULT_LAYOUT_AREA,
  LAYOUT_AREAS,
  LAYOUT_AREA_LABELS,
  LAYOUT_AREA_SHORT,
  type LayoutArea,
} from "../core/layoutAreas";
import { useCanvasStore } from "../store/canvasStore";

/** Layout Area seçici — header | main(content) | footer | pane görünürlüğü. */
export function AreaSwitcher() {
  const activeArea = useCanvasStore((s) => s.activeArea);
  const selection = useCanvasStore((s) => s.selection);
  const setActiveArea = useCanvasStore((s) => s.setActiveArea);
  const inspectingArea =
    selection?.kind === "area" ? selection.area : activeArea;

  return (
    <div
      className="zc-area-switcher"
      role="radiogroup"
      aria-label="Layout Area — header / main / footer"
      data-active-area={inspectingArea}
    >
      {LAYOUT_AREAS.map((area) => {
        const selected = inspectingArea === area;
        const primary = area === DEFAULT_LAYOUT_AREA;
        return (
          <button
            key={area}
            type="button"
            role="radio"
            aria-checked={selected}
            className={`zc-area-chip${selected ? " is-active" : ""}${
              primary ? " is-primary" : ""
            }`}
            data-area={area}
            title={
              primary
                ? "Ana (main) — birincil canvas gövde · inspect + drop"
                : `${LAYOUT_AREA_LABELS[area]} — kabuk Area · inspect + palette/drop policy`
            }
            onClick={(e) => {
              e.stopPropagation();
              setActiveArea(area as LayoutArea);
            }}
          >
            <span className="zc-area-chip-short">{LAYOUT_AREA_SHORT[area]}</span>
            <span className="zc-area-chip-label">{LAYOUT_AREA_LABELS[area]}</span>
          </button>
        );
      })}
    </div>
  );
}
