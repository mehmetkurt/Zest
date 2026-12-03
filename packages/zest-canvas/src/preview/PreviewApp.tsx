import { useEffect, useState } from "react";
import {
  PreviewHubClient,
  type PreviewDraftSnapshot,
} from "../lib/previewHub";
import type { CanvasRow, CanvasWidget } from "../types/canvas";

function parseConfig(configJson?: string | null): Record<string, unknown> {
  if (!configJson) return {};
  try {
    const value = JSON.parse(configJson) as unknown;
    return value && typeof value === "object" ? (value as Record<string, unknown>) : {};
  } catch {
    return {};
  }
}

function WidgetView({ widget }: { widget: CanvasWidget }) {
  const config = parseConfig(widget.configJson);
  if (widget.type === "heading") {
    return <h2 className="zp-heading">{String(config.text ?? "")}</h2>;
  }
  if (widget.type === "image") {
    const src = String(config.src ?? "");
    const alt = String(config.alt ?? "");
    return src ? (
      <img className="zp-image" src={src} alt={alt} />
    ) : (
      <p className="zp-muted">Görsel yok</p>
    );
  }
  return <p className="zp-text">{String(config.text ?? "")}</p>;
}

function RowsView({ rows }: { rows: CanvasRow[] }) {
  if (rows.length === 0) {
    return <p className="zp-empty">Henüz draft içerik yok — editörde düzenleyin.</p>;
  }

  return (
    <div className="zp-board">
      {rows.map((row) => (
        <section key={row.id} className="zp-row">
          <div
            className="zp-row-grid"
            style={{
              gridTemplateColumns: row.cells
                .map((c) => `minmax(0, ${c.span}fr)`)
                .join(" "),
            }}
          >
            {row.cells.map((cell) => (
              <div key={cell.id} className="zp-cell">
                {cell.widgets.map((widget) => (
                  <article key={widget.id} className="zp-widget">
                    <WidgetView widget={widget} />
                  </article>
                ))}
              </div>
            ))}
          </div>
        </section>
      ))}
    </div>
  );
}

export function PreviewApp(props: {
  pageId: string;
  draftToken: string;
  hubUrl: string;
}) {
  const [rows, setRows] = useState<CanvasRow[]>([]);
  const [status, setStatus] = useState("bağlanıyor");
  const [updatedAt, setUpdatedAt] = useState<string | null>(null);

  useEffect(() => {
    let cancelled = false;
    const client = new PreviewHubClient({
      hubUrl: props.hubUrl,
      draftToken: props.draftToken,
      pageId: props.pageId,
      role: "preview",
      onDraftUpdated: (snapshot: PreviewDraftSnapshot) => {
        if (cancelled) return;
        setRows(snapshot.rows);
        setUpdatedAt(snapshot.updatedAtUtc);
        setStatus("senkron");
      },
      onStatus: (next, detail) => {
        if (cancelled) return;
        if (next === "connected") setStatus("bağlı — draft bekleniyor");
        else if (next === "connecting") setStatus("bağlanıyor");
        else if (next === "error") setStatus(detail ? `hata: ${detail}` : "hata");
        else setStatus("kopuk");
      },
    });

    void client.start().catch(() => {
      /* status via callback */
    });

    return () => {
      cancelled = true;
      void client.stop();
    };
  }, [props.hubUrl, props.draftToken, props.pageId]);

  return (
    <div className="zp-shell">
      <header className="zp-bar">
        <div>
          <strong>Zest Draft Preview</strong>
          <span className="zp-muted">pageId: {props.pageId}</span>
        </div>
        <div className="zp-bar-meta">
          <span className="zp-badge">{status}</span>
          {updatedAt ? (
            <span className="zp-muted">
              {new Date(updatedAt).toLocaleString("tr-TR", {
                timeZone: "Europe/Istanbul",
              })}
            </span>
          ) : null}
        </div>
      </header>
      <main className="zp-main">
        <RowsView rows={rows} />
      </main>
    </div>
  );
}
