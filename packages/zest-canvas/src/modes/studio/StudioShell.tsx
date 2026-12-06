import type { ReactNode } from "react";

/** Studio workspace — Topbar + Palette | Canvas | Properties (üç panel). */
export function StudioShell(props: {
  toolbar: ReactNode;
  palette: ReactNode;
  board: ReactNode;
  properties: ReactNode;
  breadcrumb?: ReactNode;
  status?: ReactNode;
}) {
  return (
    <div className="zc-studio-shell" data-mode="studio" data-layout="three-panel">
      <div className="zc-studio-top">{props.toolbar}</div>
      {props.breadcrumb ? (
        <nav className="zc-studio-breadcrumb" aria-label="Seçim yolu">
          {props.breadcrumb}
        </nav>
      ) : null}
      {props.status}
      <div className="zc-studio-panels" role="group" aria-label="Studio panelleri">
        <section
          className="zc-studio-palette"
          aria-label="Palette"
          data-panel="palette"
        >
          {props.palette}
        </section>
        <section
          className="zc-studio-board"
          aria-label="Canvas"
          data-panel="canvas"
        >
          {props.board}
        </section>
        <section
          className="zc-studio-properties"
          aria-label="Properties"
          data-panel="properties"
        >
          {props.properties}
        </section>
      </div>
    </div>
  );
}
