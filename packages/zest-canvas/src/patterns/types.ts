/** Hazır satır/blok kalıpları — marketplace yok; insert → draft. */

export interface PatternWidgetStub {
  type: string;
  /** Yoksa registry defaultConfig kullanılır. */
  config?: Record<string, unknown>;
}

export interface PatternCellStub {
  span: number;
  widgets: PatternWidgetStub[];
}

export interface PatternRowStub {
  cells: PatternCellStub[];
}

/** structure = title/cover/columns ruhu; content = hazır içerik kalıpları. */
export type CanvasPatternCategory = "structure" | "content";

export interface CanvasPatternDefinition {
  id: string;
  label: string;
  description: string;
  /** Varsayılan content — palette gruplama. */
  category?: CanvasPatternCategory;
  rows: PatternRowStub[];
}
