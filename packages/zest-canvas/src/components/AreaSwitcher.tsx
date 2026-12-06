import {
  DEFAULT_LAYOUT_AREA,
  LAYOUT_AREAS,
  LAYOUT_AREA_LABELS,
  type LayoutArea,
} from "../core/layoutAreas";
import { useCanvasStore } from "../store/canvasStore";

/** Layout Area seçici — header|content|footer|pane (MVC Area değil). */
export function AreaSwitcher() {
  const activeArea = useCanvasStore((s) => s.activeArea);
  const setActiveArea = useCanvasStore((s) => s.setActiveArea);

  return (
    <div
      className="zc-area-switcher"
      role="radiogroup"
      aria-label="Layout Area"
    >
      {LAYOUT_AREAS.map((area) => {
        const selected = activeArea === area;
        return (
          <button
            key={area}
            type="button"
            role="radio"
            aria-checked={selected}
            className={`zc-area-chip${selected ? " is-active" : ""}`}
            data-area={area}
            title={
              area === DEFAULT_LAYOUT_AREA
                ? "Birincil canvas gövde"
                : "Kabuk Area — palette / drop policy"
            }
            onClick={(e) => {
              e.stopPropagation();
              setActiveArea(area as LayoutArea);
            }}
          >
            {LAYOUT_AREA_LABELS[area]}
          </button>
        );
      })}
    </div>
  );
}
