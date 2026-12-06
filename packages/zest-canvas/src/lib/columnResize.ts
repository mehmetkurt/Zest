import { createId } from "./ids";
import type { CanvasCell, CanvasRow } from "../types/canvas";

/** 12 birimli grid — hücre `span` ile uyumlu. */
export const COLUMN_GRID = 12;

export type ColumnPreset = {
  id: string;
  /** Kısa chip etiketi (TR). */
  label: string;
  /** Oran açıklaması (title). */
  title: string;
  spans: number[];
};

/** Oran presets — Website Edit sütun jesti (Odoo ilhamı ≠ parity). */
export const COLUMN_PRESETS: ColumnPreset[] = [
  { id: "full", label: "1/1", title: "Tam genişlik", spans: [12] },
  { id: "half", label: "1/2", title: "İki eşit sütun", spans: [6, 6] },
  { id: "one-two", label: "1/3·2/3", title: "1/3 + 2/3", spans: [4, 8] },
  { id: "two-one", label: "2/3·1/3", title: "2/3 + 1/3", spans: [8, 4] },
  { id: "thirds", label: "1/3", title: "Üç eşit sütun", spans: [4, 4, 4] },
  { id: "quarter-three", label: "1/4·3/4", title: "1/4 + 3/4", spans: [3, 9] },
  { id: "three-quarter", label: "3/4·1/4", title: "3/4 + 1/4", spans: [9, 3] },
  { id: "quarters", label: "1/4", title: "Dört eşit sütun", spans: [3, 3, 3, 3] },
];

export function clampSpan(value: number): number {
  if (!Number.isFinite(value)) return 1;
  return Math.min(COLUMN_GRID, Math.max(1, Math.round(value)));
}

/** Span listesini 1–12 aralığına sıkıştır; boşsa [12]. */
export function normalizeSpans(spans: number[]): number[] {
  if (spans.length === 0) return [COLUMN_GRID];
  return spans.map(clampSpan);
}

/**
 * İki komşu hücrenin span’ini pointer Δx ile yeniden dağıtır.
 * Toplam korunur; her biri en az 1.
 */
export function resizeAdjacent(
  leftSpan: number,
  rightSpan: number,
  deltaPx: number,
  rowWidthPx: number,
): { left: number; right: number } {
  const left0 = clampSpan(leftSpan);
  const right0 = clampSpan(rightSpan);
  const total = left0 + right0;
  if (rowWidthPx <= 0 || total < 2) {
    return { left: left0, right: right0 };
  }

  const deltaUnits = Math.round((deltaPx / rowWidthPx) * COLUMN_GRID);
  let nextLeft = clampSpan(left0 + deltaUnits);
  // Sağ en az 1 kalsın; sol da en az 1
  nextLeft = Math.min(total - 1, Math.max(1, nextLeft));
  const nextRight = total - nextLeft;
  return { left: nextLeft, right: nextRight };
}

export function emptyCell(span = COLUMN_GRID): CanvasCell {
  return {
    id: createId("cell"),
    span: clampSpan(span),
    widgets: [],
  };
}

/**
 * Satır hücrelerini preset span’lerine uyarlar.
 * Fazla hücre widget’ları son kalan hücreye birleşir; eksik hücre boş eklenir.
 */
export function applySpansToRow(row: CanvasRow, spans: number[]): CanvasRow {
  const normalized = normalizeSpans(spans);
  const cells = row.cells;

  if (normalized.length === cells.length) {
    return {
      ...row,
      cells: cells.map((cell, i) => ({
        ...cell,
        span: normalized[i]!,
      })),
    };
  }

  if (normalized.length > cells.length) {
    const next = cells.map((cell, i) => ({
      ...cell,
      span: normalized[i]!,
    }));
    for (let i = cells.length; i < normalized.length; i++) {
      next.push(emptyCell(normalized[i]));
    }
    return { ...row, cells: next };
  }

  const keep = normalized.length;
  const kept = cells.slice(0, keep).map((cell, i) => ({
    ...cell,
    span: normalized[i]!,
  }));
  const overflow = cells.slice(keep).flatMap((c) => c.widgets);
  const last = kept[kept.length - 1]!;
  kept[kept.length - 1] = {
    ...last,
    widgets: [...last.widgets, ...overflow],
  };
  return { ...row, cells: kept };
}

/** Mevcut hücre sayısına uyan preset’ler (+ reshape olanlar hepsi listelenir). */
export function presetsForCellCount(count: number): ColumnPreset[] {
  if (count <= 0) return COLUMN_PRESETS;
  // Hepsi sunulur; aktif olan vurgulanır
  return COLUMN_PRESETS;
}

export function matchingPresetId(cells: CanvasCell[]): string | null {
  const spans = cells.map((c) => clampSpan(c.span > 0 ? c.span : COLUMN_GRID));
  const hit = COLUMN_PRESETS.find(
    (p) =>
      p.spans.length === spans.length &&
      p.spans.every((s, i) => s === spans[i]),
  );
  return hit?.id ?? null;
}

/** Eşit paylaştırılmış N sütun (max 4). */
export function equalSpans(count: number): number[] {
  const n = Math.min(4, Math.max(1, Math.round(count)));
  const base = Math.floor(COLUMN_GRID / n);
  const rem = COLUMN_GRID - base * n;
  return Array.from({ length: n }, (_, i) => base + (i < rem ? 1 : 0));
}
