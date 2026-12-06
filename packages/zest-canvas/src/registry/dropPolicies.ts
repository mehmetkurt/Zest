import type { WidgetDefinition } from "../widgets/types";

/** FE mirror of Core `StudioDropPolicy` / `ZestWidgetPlacement`. */
export function allowsArea(
  def: WidgetDefinition | undefined,
  area: string,
): boolean {
  if (!def?.allowInAreas || def.allowInAreas.length === 0) return true;
  return def.allowInAreas.includes(area) || def.allowInAreas.includes("*");
}

export function allowsParent(
  def: WidgetDefinition | undefined,
  parentWidgetType: string | null | undefined,
): boolean {
  if (!def?.allowedParents || def.allowedParents.length === 0) return true;
  if (def.allowedParents.includes("*")) return true;
  if (!parentWidgetType) return def.allowedParents.length === 0;
  return def.allowedParents.includes(parentWidgetType);
}

export function canDrop(
  def: WidgetDefinition | undefined,
  area: string,
  parentWidgetType?: string | null,
): boolean {
  return allowsArea(def, area) && allowsParent(def, parentWidgetType);
}
