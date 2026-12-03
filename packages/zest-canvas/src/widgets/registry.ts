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

export function listWidgetOptions(): { type: WidgetType; label: string }[] {
  return widgetRegistry.list().map((d) => ({ type: d.type, label: d.label }));
}
