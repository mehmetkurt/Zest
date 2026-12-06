import {
  COLUMN_PRESETS,
  matchingPresetId,
  type ColumnPreset,
} from "../lib/columnResize";
import { useCanvasStore } from "../store/canvasStore";
import type { CanvasCell } from "../types/canvas";

type ColumnPresetsBarProps = {
  rowId: string;
  cells: CanvasCell[];
  /** Dar chrome içinde kısa liste. */
  compact?: boolean;
};

const COMPACT_IDS = new Set([
  "half",
  "one-two",
  "two-one",
  "thirds",
  "full",
]);

/**
 * Oran presets — 1/2, 1/3·2/3, 1/3… Satır hücre sayısını gerekirse reshape eder.
 */
export function ColumnPresetsBar({
  rowId,
  cells,
  compact = false,
}: ColumnPresetsBarProps) {
  const applyColumnPreset = useCanvasStore((s) => s.applyColumnPreset);
  const active = matchingPresetId(cells);
  const presets: ColumnPreset[] = compact
    ? COLUMN_PRESETS.filter((p) => COMPACT_IDS.has(p.id))
    : COLUMN_PRESETS;

  return (
    <div
      className="zc-col-presets"
      role="group"
      aria-label="Sütun oranları"
      onClick={(e) => e.stopPropagation()}
    >
      {presets.map((preset) => {
        const isActive = active === preset.id;
        return (
          <button
            key={preset.id}
            type="button"
            className={`zc-col-preset${isActive ? " is-active" : ""}`}
            title={preset.title}
            aria-pressed={isActive}
            data-preset={preset.id}
            onClick={() => applyColumnPreset(rowId, preset.id)}
          >
            {preset.label}
          </button>
        );
      })}
    </div>
  );
}
