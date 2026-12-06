import { useEffect, useState } from "react";
import {
  LAYOUT_AREA_HINTS,
  LAYOUT_AREA_LABELS,
  LAYOUT_AREA_SHORT,
  type LayoutArea,
} from "../core/layoutAreas";
import type { StudioElementDocument } from "../core/studioTypes";
import { fetchStudioDescriptor } from "../lib/studioApi";
import { useCanvasStore } from "../store/canvasStore";
import { AreaBanner } from "./AreaBanner";

/** B5 — Header/Footer/Pane Area: pane assignment köprüsü (content canvas ayrı). */
export function AreaBridgeBoard(props: { area: LayoutArea }) {
  const pageId = useCanvasStore((s) => s.pageId);
  const setActiveArea = useCanvasStore((s) => s.setActiveArea);
  const [children, setChildren] = useState<StudioElementDocument[]>([]);
  const [zonesHint, setZonesHint] = useState<string>("");
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    if (props.area === "content" || !pageId) {
      setChildren([]);
      return;
    }
    let cancelled = false;
    setLoading(true);
    setError(null);
    void (async () => {
      try {
        const doc = await fetchStudioDescriptor(pageId);
        if (cancelled) return;
        const areaNode = doc?.areas.find(
          (a) => (a.type ?? a.path) === props.area,
        );
        setChildren(areaNode?.children ?? []);
        const zoneCount = areaNode?.properties?.find(
          (p) => p.key === "zoneCount",
        )?.hint;
        const assignmentCount = areaNode?.properties?.find(
          (p) => p.key === "assignmentCount",
        )?.hint;
        setZonesHint(
          zoneCount != null
            ? `Zone: ${zoneCount} · Atama: ${assignmentCount ?? "0"}`
            : "",
        );
      } catch (err) {
        if (!cancelled) {
          setError(err instanceof Error ? err.message : String(err));
          setChildren([]);
        }
      } finally {
        if (!cancelled) setLoading(false);
      }
    })();
    return () => {
      cancelled = true;
    };
  }, [pageId, props.area]);

  const empty = !loading && !error && children.length === 0;

  return (
    <div className="zc-area-bridge" data-area={props.area}>
      <AreaBanner area={props.area} empty={empty} />

      {zonesHint ? (
        <p className="zc-muted">{zonesHint}</p>
      ) : null}

      {loading ? <p className="zc-muted">Yükleniyor…</p> : null}
      {error ? (
        <p className="zc-hydrate-error" role="status">
          Descriptor: {error}
        </p>
      ) : null}

      {empty ? (
        <div className="zc-empty-board zc-area-empty" data-area={props.area}>
          <p className="zc-area-empty-lead">
            <code>{LAYOUT_AREA_SHORT[props.area]}</code> Area boş.
          </p>
          <p>{LAYOUT_AREA_HINTS[props.area]}</p>
          <p className="zc-muted">
            Satır / widget düzenlemek için{" "}
            <strong>{LAYOUT_AREA_LABELS.content}</strong> Area’sına geçin.
          </p>
          <div className="zc-area-empty-actions">
            <button
              type="button"
              className="zc-btn"
              onClick={(e) => {
                e.stopPropagation();
                setActiveArea("content");
              }}
            >
              Ana (main) Area’ya dön
            </button>
            <a className="zc-btn zc-btn-secondary" href="/admin/panes">
              Pane atamaları
            </a>
          </div>
        </div>
      ) : null}

      {!empty && children.length > 0 ? (
        <ul className="zc-area-bridge-list">
          {children.map((child) => (
            <li key={child.id} className="zc-area-bridge-item">
              <span className="zc-area-bridge-label">{child.label}</span>
              <span className="zc-muted">{child.path}</span>
            </li>
          ))}
        </ul>
      ) : null}

      {!empty ? (
        <p className="zc-area-bridge-actions">
          <a className="zc-btn zc-btn-secondary" href="/admin/panes">
            Pane atamaları
          </a>
        </p>
      ) : null}
    </div>
  );
}
