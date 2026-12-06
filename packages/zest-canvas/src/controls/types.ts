import type { ReactNode } from "react";
import type { WidgetField } from "../widgets/types";

export type Config = Record<string, unknown>;

export type PropertyControlProps = {
  field: WidgetField;
  config: Config;
  onPatch: (next: Config) => void;
  onOpenMedia?: () => void;
};

export type PropertyControlRenderer = (props: PropertyControlProps) => ReactNode;
