import type { WidgetDefinition } from "../widgets/types";

/**
 * FE mirror of Core `StudioDropPolicy` / `ZestWidgetPlacement`.
 * allowInAreas null → unrestricted; [] → none; else area or *.
 * allowedParents null → unrestricted; [] → cell root only.
 */

export function allowsArea(
  def: WidgetDefinition | undefined,
  area: string,
): boolean {
  if (!def) return false;
  const areas = def.allowInAreas;
  if (areas == null) return true;
  if (areas.length === 0) return false;
  const normalized = area.trim().toLowerCase();
  return areas.some(
    (a) => a === "*" || a.trim().toLowerCase() === normalized,
  );
}

export function allowsParent(
  def: WidgetDefinition | undefined,
  parentWidgetType: string | null | undefined,
): boolean {
  if (!def) return false;
  const parents = def.allowedParents;
  if (parents == null) return true;
  const isCell = !parentWidgetType?.trim();
  if (parents.length === 0) return isCell;
  if (parents.some((p) => p === "*")) return true;
  if (isCell) {
    return parents.some((p) => p.trim().toLowerCase() === "__cell__");
  }
  const parent = parentWidgetType!.trim().toLowerCase();
  return parents.some((p) => p.trim().toLowerCase() === parent);
}

/** Area × parent — palette + cell drop. */
export function canDrop(
  def: WidgetDefinition | undefined,
  area: string,
  parentWidgetType?: string | null,
): boolean {
  return allowsArea(def, area) && allowsParent(def, parentWidgetType);
}
