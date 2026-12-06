import {
  LAYOUT_AREA_HINTS,
  LAYOUT_AREA_LABELS,
  LAYOUT_AREA_SHORT,
  type LayoutArea,
} from "../core/layoutAreas";

/** Board üstü Area bağlamı — switcher + boş state ile hizalı. */
export function AreaBanner(props: {
  area: LayoutArea;
  empty?: boolean;
  rowCount?: number;
}) {
  const short = LAYOUT_AREA_SHORT[props.area];
  const label = LAYOUT_AREA_LABELS[props.area];
  return (
    <div
      className={`zc-area-banner${props.empty ? " is-empty" : ""}`}
      data-area={props.area}
      role="status"
    >
      <div className="zc-area-banner-title">
        <span className="zc-area-banner-code">{short}</span>
        <strong>{label}</strong>
        {props.area === "content" && props.rowCount != null ? (
          <span className="zc-muted">
            · {props.rowCount} satır
          </span>
        ) : null}
      </div>
      <p className="zc-area-banner-hint">{LAYOUT_AREA_HINTS[props.area]}</p>
    </div>
  );
}
