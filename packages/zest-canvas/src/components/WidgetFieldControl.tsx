import { registerBuiltinPropertyControls } from "../controls/registerBuiltinControls";
import { propertyControls } from "../controls/registry";
import type { WidgetField } from "../widgets/types";

registerBuiltinPropertyControls();

type Config = Record<string, unknown>;

/** Şema-driven tek alan kontrolü — kind → propertyControls registry. */
export function WidgetFieldControl(props: {
  field: WidgetField;
  config: Config;
  onPatch: (next: Config) => void;
  onOpenMedia?: () => void;
}) {
  const render = propertyControls.get(props.field.kind);
  if (render) {
    return <>{render(props)}</>;
  }

  // Bilinmeyen kind → güvenli text fallback
  const key = props.field.key;
  const value =
    props.config[key] == null ? "" : String(props.config[key]);
  return (
    <label className="zc-field">
      <span>
        {props.field.label}
        <span className="zc-field-hint"> · {props.field.kind}</span>
      </span>
      <input
        value={value}
        onChange={(e) =>
          props.onPatch({ ...props.config, [key]: e.target.value })
        }
      />
    </label>
  );
}
