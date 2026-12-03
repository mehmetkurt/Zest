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

export interface CanvasPatternDefinition {
  id: string;
  label: string;
  description: string;
  rows: PatternRowStub[];
}
