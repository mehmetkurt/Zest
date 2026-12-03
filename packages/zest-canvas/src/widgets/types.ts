/** Widget tanımları — `zest.widget.json` şeması ile uyumlu runtime kayıt. */

export type WidgetFieldKind = "text" | "textarea" | "media";

export interface WidgetField {
  key: string;
  label: string;
  kind: WidgetFieldKind;
}

export interface WidgetDefinition {
  type: string;
  label: string;
  description?: string;
  defaultConfig: Record<string, unknown>;
  fields: WidgetField[];
  preview: (config: Record<string, unknown>) => string;
}

export type WidgetType = string;
