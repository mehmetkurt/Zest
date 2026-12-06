import { useEffect, useState } from "react";
import {
  LAYOUT_AREA_LABELS,
  type LayoutArea,
} from "../core/layoutAreas";
import type { StudioElementDocument } from "../core/studioTypes";
import { fetchStudioDescriptor } from "../lib/studioApi";
import { useCanvasStore } from "../store/canvasStore";

/** B5 — Header/Footer/Pane Area: pane assignment köprüsü (content canvas ayrı). */
export function AreaBridgeBoard(props: { area: LayoutArea }) {
  const pageId = useCanvasStore((s) => s.pageId);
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

  return (
    <div className="zc-area-bridge" data-area={props.area}>
      <header className="zc-area-bridge-head">
        <h3 className="zc-area-bridge-title">
          {LAYOUT_AREA_LABELS[props.area]} — pane köprüsü
        </h3>
        <p className="zc-area-bridge-hint">
          Canvas gövde <strong>content</strong> Area’da kalır. Bu Area tema zone
          + <code>IPaneRegionAssignmentStore</code> atamalarını gösterir.
        </p>
        {zonesHint ? (
          <p className="zc-muted">{zonesHint}</p>
        ) : null}
      </header>

      {loading ? <p className="zc-muted">Yükleniyor…</p> : null}
      {error ? (
        <p className="zc-hydrate-error" role="status">
          Descriptor: {error}
        </p>
      ) : null}

      {!loading && !error && children.length === 0 ? (
        <p className="zc-muted">
          Bu Area için pane ataması yok. Tema zone’larına widget atamak için
          Admin pane yüzeyini kullanın.
        </p>
      ) : null}

      <ul className="zc-area-bridge-list">
        {children.map((child) => (
          <li key={child.id} className="zc-area-bridge-item">
            <span className="zc-area-bridge-label">{child.label}</span>
            <span className="zc-muted">{child.path}</span>
          </li>
        ))}
      </ul>

      <p className="zc-area-bridge-actions">
        <a className="zc-btn zc-btn-secondary" href="/admin/panes">
          Pane atamaları
        </a>
      </p>
    </div>
  );
}
