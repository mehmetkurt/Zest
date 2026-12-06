import type { ReactNode } from "react";

/** İnce fallback designer — Feature yokken WP blok ruhu. */
export function FallbackShell(props: {
  toolbar: ReactNode;
  children: ReactNode;
}) {
  return (
    <div className="zc-fallback-shell" data-mode="fallback">
      {props.toolbar}
      {props.children}
    </div>
  );
}
