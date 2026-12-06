import type { LayoutArea } from "./layoutAreas";
import { LAYOUT_AREA_LABELS } from "./layoutAreas";
import type { WidgetField } from "../widgets/types";
import { ALIGN_OPTIONS } from "../widgets/types";

const SPACING_OPTIONS = [
  { value: "none", label: "Yok" },
  { value: "sm", label: "Küçük" },
  { value: "md", label: "Orta" },
  { value: "lg", label: "Büyük" },
];

/** Core `StudioStructureProperties.ForRow` mirror. */
export const ROW_STRUCTURE_FIELDS: WidgetField[] = [
  {
    key: "gap",
    label: "Boşluk",
    kind: "select",
    group: "Düzen",
    options: SPACING_OPTIONS,
  },
  {
    key: "padding",
    label: "İç boşluk",
    kind: "select",
    group: "Stil",
    options: SPACING_OPTIONS,
  },
  {
    key: "background",
    label: "Arka plan",
    kind: "color",
    group: "Stil",
    hint: "Boş = şeffaf (board zemini)",
    resetLabel: "Şeffaf",
  },
  {
    key: "align",
    label: "Hizalama",
    kind: "align",
    group: "Stil",
    options: ALIGN_OPTIONS,
  },
  {
    key: "visibility",
    label: "Görünürlük",
    kind: "select",
    group: "Düzen",
    options: [
      { value: "visible", label: "Görünür" },
      { value: "hidden", label: "Gizli" },
    ],
  },
];

/** Core `StudioStructureProperties.ForCell` mirror. */
export const CELL_STRUCTURE_FIELDS: WidgetField[] = [
  {
    key: "span",
    label: "Genişlik (span)",
    kind: "number",
    group: "Düzen",
    hint: "1–12 · canvas’ta sürükle veya oran presets (1/2, 1/3…)",
  },
  {
    key: "align",
    label: "Hizalama",
    kind: "align",
    group: "Stil",
    options: ALIGN_OPTIONS,
  },
];

/** Core `StudioStructureProperties.ForArea` mirror. */
export function areaStructureFields(area: LayoutArea): WidgetField[] {
  return [
    {
      key: "area",
      label: "Bölge",
      kind: "text",
      group: "Area",
      hint: `${LAYOUT_AREA_LABELS[area]} (${area})`,
    },
    {
      key: "label",
      label: "Etiket",
      kind: "text",
      group: "Area",
      hint: "Studio kabuk etiketi (kalıcılık B5+)",
    },
  ];
}
