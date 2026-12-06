import type { WidgetDefinition, WidgetType } from "./types";

/** Canvas widget registry — tip → tanım; marketplace yok, builtin kayıt. */
class WidgetRegistry {
  private readonly byType = new Map<string, WidgetDefinition>();

  register(definition: WidgetDefinition): void {
    if (!definition.type.trim()) {
      throw new Error("Widget type boş olamaz.");
    }
    this.byType.set(definition.type, definition);
  }

  get(type: string): WidgetDefinition | undefined {
    return this.byType.get(type);
  }

  require(type: string): WidgetDefinition {
    const found = this.get(type);
    if (!found) {
      throw new Error(`Widget kayıtlı değil: ${type}`);
    }
    return found;
  }

  list(): WidgetDefinition[] {
    return [...this.byType.values()];
  }

  /** Canvas gövde = content area; allowInAreas null/* /content geçer. */
  listForArea(area: string): WidgetDefinition[] {
    const normalized = area.trim().toLowerCase();
    return this.list().filter((d) => allowsArea(d, normalized));
  }

  types(): WidgetType[] {
    return this.list().map((d) => d.type);
  }

  labelFor(type: string): string {
    return this.get(type)?.label ?? type;
  }

  defaultConfigJson(type: string): string {
    const def = this.require(type);
    return JSON.stringify(def.defaultConfig);
  }

  previewText(type: string, configJson?: string | null): string {
    const def = this.get(type);
    if (!def) return "—";
    try {
      const config = configJson
        ? (JSON.parse(configJson) as Record<string, unknown>)
        : {};
      return def.preview(config);
    } catch {
      return "—";
    }
  }
}

export const widgetRegistry = new WidgetRegistry();

export function allowsArea(
  definition: WidgetDefinition,
  area: string,
): boolean {
  const areas = definition.allowInAreas;
  if (areas == null) return true;
  if (areas.length === 0) return false;
  return areas.some(
    (a) => a === "*" || a.trim().toLowerCase() === area.toLowerCase(),
  );
}

export function allowsParent(
  definition: WidgetDefinition,
  parentWidgetType: string | null | undefined,
): boolean {
  const parents = definition.allowedParents;
  if (parents == null) return true;
  const isCell = !parentWidgetType?.trim();
  if (parents.length === 0) return isCell;
  if (parents.some((p) => p === "*")) return true;
  if (isCell) return parents.some((p) => p === "__cell__");
  const parent = parentWidgetType!.trim();
  return parents.some(
    (p) => p.trim().toLowerCase() === parent.toLowerCase(),
  );
}

export function listWidgetOptions(area = "content"): {
  type: WidgetType;
  label: string;
}[] {
  return widgetRegistry.listForArea(area).map((d) => ({
    type: d.type,
    label: d.label,
  }));
}
