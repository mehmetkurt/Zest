import type { ReactNode } from "react";

/** Studio workspace chrome — üç panel iskeleti (palette | canvas | properties). */
export function StudioShell(props: {
  toolbar: ReactNode;
  palette: ReactNode;
  board: ReactNode;
  properties: ReactNode;
  breadcrumb?: ReactNode;
  status?: ReactNode;
}) {
  return (
    <div className="zc-studio-shell" data-mode="studio">
      {props.toolbar}
      {props.breadcrumb ? (
        <nav className="zc-studio-breadcrumb" aria-label="Seçim yolu">
          {props.breadcrumb}
        </nav>
      ) : null}
      {props.status}
      <div className="zc-studio-panels">
        <div className="zc-studio-palette">{props.palette}</div>
        <div className="zc-studio-board">{props.board}</div>
        <div className="zc-studio-properties">{props.properties}</div>
      </div>
    </div>
  );
}
