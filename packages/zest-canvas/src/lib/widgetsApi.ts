import type { WidgetDefinition, WidgetField, WidgetFieldKind } from "../widgets/types";

export type HostWidgetDto = {
  type: string;
  label: string;
  version?: string;
  description?: string;
  fields?: WidgetField[];
  defaultConfig?: Record<string, unknown>;
  allowedParents?: string[] | null;
  allowInAreas?: string[] | null;
  enabled?: boolean;
};

const KIND_SET = new Set<WidgetFieldKind>([
  "text",
  "textarea",
  "media",
  "select",
  "boolean",
  "color",
  "align",
  "icon",
  "number",
  "url",
  "relation",
  "related",
  "list",
]);

export function normalizeFieldKind(raw: string | undefined): WidgetFieldKind {
  const k = (raw ?? "text").trim().toLowerCase() as WidgetFieldKind;
  return KIND_SET.has(k) ? k : "text";
}

export async function fetchHostWidgets(): Promise<HostWidgetDto[]> {
  const res = await fetch("/admin/api/settings/widgets", {
    credentials: "same-origin",
    headers: { Accept: "application/json" },
  });
  if (!res.ok) throw new Error(`Widgets HTTP ${res.status}`);
  const data = (await res.json()) as HostWidgetDto[];
  return Array.isArray(data) ? data : [];
}

/** Host DTO → FE registry tanımı (preview stub). */
export function hostWidgetToDefinition(dto: HostWidgetDto): WidgetDefinition {
  const fields = (dto.fields ?? []).map((f) => ({
    ...f,
    kind: normalizeFieldKind(f.kind),
  }));
  return {
    type: dto.type,
    label: dto.label,
    description: dto.description,
    defaultConfig: dto.defaultConfig ?? {},
    fields,
    allowedParents: dto.allowedParents,
    allowInAreas: dto.allowInAreas,
    preview: (config) => {
      const first = fields[0];
      if (!first) return dto.label;
      const v = config[first.key];
      return v == null || v === "" ? dto.label : String(v);
    },
  };
}
