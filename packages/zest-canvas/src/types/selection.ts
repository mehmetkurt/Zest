/** Canvas seçim — row / cell / widget. */
export type Selection =
  | { kind: "row"; rowId: string }
  | { kind: "cell"; rowId: string; cellId: string }
  | { kind: "widget"; rowId: string; cellId: string; widgetId: string }
  | null;
