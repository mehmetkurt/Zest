/** C# `StudioElementDocument` / `StudioPageDocument` mirror (camelCase JSON). */

export type StudioElementKind = "area" | "row" | "cell" | "widget";

export interface StudioPropertyField {
  key: string;
  label: string;
  kind: string;
  options?: { value: string; label: string }[];
  group?: string;
  resetLabel?: string;
  hint?: string;
  relation?: string;
}

export interface StudioElementDocument {
  kind: StudioElementKind;
  id: string;
  type?: string;
  path: string;
  label: string;
  config?: unknown;
  properties: StudioPropertyField[];
  placement?: {
    allowedParents?: string[] | null;
    allowInAreas?: string[] | null;
  };
  children?: StudioElementDocument[];
}

export interface StudioPageDocument {
  pageId: string;
  title: string;
  slug: string;
  studioActive: boolean;
  areas: StudioElementDocument[];
}
