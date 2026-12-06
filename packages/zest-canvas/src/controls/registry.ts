import type { WidgetFieldKind } from "../widgets/types";
import type { PropertyControlRenderer } from "./types";

const byKind = new Map<WidgetFieldKind, PropertyControlRenderer>();

export const propertyControls = {
  register(kind: WidgetFieldKind, render: PropertyControlRenderer): void {
    byKind.set(kind, render);
  },
  get(kind: WidgetFieldKind): PropertyControlRenderer | undefined {
    return byKind.get(kind);
  },
  has(kind: WidgetFieldKind): boolean {
    return byKind.has(kind);
  },
};
