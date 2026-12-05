import type { ReactNode } from "react";

export type ChromeKind = "row" | "cell" | "widget";

/**
 * Area chrome — hit-area element içinde (translateY(-100%) yok).
 * Seçiliyken sticky; hover hit-bridge CSS `::after` ile.
 */
export function ChromeBar(props: {
  kind: ChromeKind;
  label: string;
  selected: boolean;
  children?: ReactNode;
}) {
  return (
    <header
      className={`zc-chrome zc-chrome--${props.kind}${props.selected ? " is-sticky" : ""}`}
      data-chrome={props.kind}
    >
      <span className="zc-chrome-label">{props.label}</span>
      {props.children ? (
        <div className="zc-chrome-actions">{props.children}</div>
      ) : null}
    </header>
  );
}
