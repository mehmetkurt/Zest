import type { CanvasPatternDefinition } from "./types";

/**
 * Pattern contribution registry — paketler `registerCanvasPattern` ile ekler.
 * Marketplace / store yok; kör recipe auto-apply yok.
 */
class CanvasPatternRegistry {
  private readonly byId = new Map<string, CanvasPatternDefinition>();

  register(definition: CanvasPatternDefinition): void {
    if (!definition.id.trim()) {
      throw new Error("Pattern id boş olamaz.");
    }
    this.byId.set(definition.id, definition);
  }

  get(id: string): CanvasPatternDefinition | undefined {
    return this.byId.get(id);
  }

  list(): CanvasPatternDefinition[] {
    return [...this.byId.values()];
  }

  ids(): string[] {
    return this.list().map((p) => p.id);
  }
}

export const patternRegistry = new CanvasPatternRegistry();

/** Paket contribution girişi — FE iskelet; host JSON marketplace yok. */
export function registerCanvasPattern(
  definition: CanvasPatternDefinition,
): void {
  patternRegistry.register(definition);
}

export function getCanvasPattern(
  id: string,
): CanvasPatternDefinition | undefined {
  return patternRegistry.get(id);
}

export function listCanvasPatterns(): CanvasPatternDefinition[] {
  return patternRegistry.list();
}

export function listCanvasPatternsByCategory(
  category: "structure" | "content",
): CanvasPatternDefinition[] {
  return patternRegistry.list().filter((p) => (p.category ?? "content") === category);
}
