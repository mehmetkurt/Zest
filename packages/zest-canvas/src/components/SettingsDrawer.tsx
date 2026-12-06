import { useEffect, useMemo, useRef, useState } from "react";
import { attachFocusTrap } from "../a11y/focusTrap";
import { LAYOUT_AREA_LABELS } from "../core/layoutAreas";
import {
  CELL_STRUCTURE_FIELDS,
  ROW_STRUCTURE_FIELDS,
  areaStructureFields,
} from "../core/structureFields";
import { useCanvasStore } from "../store/canvasStore";
import { listWidgetOptions, widgetRegistry } from "../widgets/registry";
import type { MediaAssetDto } from "../lib/mediaApi";
import { MediaPicker } from "./MediaPicker";
import { WidgetFieldControl } from "./WidgetFieldControl";

function parseConfig(configJson?: string | null): Record<string, unknown> {
  if (!configJson) return {};
  try {
    const value = JSON.parse(configJson) as unknown;
    return value && typeof value === "object"
      ? (value as Record<string, unknown>)
      : {};
  } catch {
    return {};
  }
}

export type PropertiesVariant = "drawer" | "rail";

/**
 * Özellikler — tüm StudioElementKind inspectable (area|row|cell|widget).
 * Studio rail / fallback drawer.
 */
export function SettingsDrawer(props: { variant?: PropertiesVariant } = {}) {
  const variant = props.variant ?? "drawer";
  const isRail = variant === "rail";
  const selection = useCanvasStore((s) => s.selection);
  const updateWidget = useCanvasStore((s) => s.updateWidget);
  const select = useCanvasStore((s) => s.select);
  const rows = useCanvasStore((s) => s.rows);
  const [pickerOpen, setPickerOpen] = useState(false);
  const [structureConfig, setStructureConfig] = useState<
    Record<string, unknown>
  >({});
  const panelRef = useRef<HTMLDivElement>(null);
  const open = selection != null;

  useEffect(() => {
    if (!open) setPickerOpen(false);
    if (selection?.kind === "area") {
      setStructureConfig({
        area: selection.area,
        label: LAYOUT_AREA_LABELS[selection.area],
      });
    } else {
      setStructureConfig({});
    }
  }, [open, selection]);

  useEffect(() => {
    if (isRail || !open || !panelRef.current) return;
    return attachFocusTrap(panelRef.current, {
      onEscape: () => select(null),
    });
  }, [isRail, open, select]);

  const widget =
    selection?.kind === "widget"
      ? rows
          .find((r) => r.id === selection.rowId)
          ?.cells.find((c) => c.id === selection.cellId)
          ?.widgets.find((w) => w.id === selection.widgetId)
      : undefined;

  const definition = widget ? widgetRegistry.get(widget.type) : undefined;
  const config = widget ? parseConfig(widget.configJson) : structureConfig;
  const options = listWidgetOptions();

  const structureFields =
    selection?.kind === "area"
      ? areaStructureFields(selection.area)
      : selection?.kind === "row"
        ? ROW_STRUCTURE_FIELDS
        : selection?.kind === "cell"
          ? CELL_STRUCTURE_FIELDS
          : null;

  const fieldGroups = useMemo(() => {
    const fields =
      selection?.kind === "widget"
        ? (definition?.fields ?? [])
        : (structureFields ?? []);
    const groups: { title: string | null; fields: typeof fields }[] = [];
    for (const field of fields) {
      const title = field.group?.trim() || null;
      const last = groups[groups.length - 1];
      if (last && last.title === title) {
        last.fields.push(field);
      } else {
        groups.push({ title, fields: [field] });
      }
    }
    return groups;
  }, [definition, selection?.kind, structureFields]);

  const patchConfig = (next: Record<string, unknown>) => {
    if (selection?.kind === "widget") {
      updateWidget(selection.rowId, selection.cellId, selection.widgetId, {
        configJson: JSON.stringify(next),
      });
      return;
    }
    setStructureConfig(next);
  };

  const onMediaSelect = (asset: MediaAssetDto) => {
    if (selection?.kind !== "widget") return;
    patchConfig({
      ...config,
      mediaId: asset.id,
      src: asset.contentUrl,
      alt: asset.altText || asset.fileName || String(config.alt ?? ""),
    });
  };

  const title =
    selection?.kind === "area"
      ? `Area · ${LAYOUT_AREA_LABELS[selection.area]}`
      : selection?.kind === "row"
        ? "Satır"
        : selection?.kind === "cell"
          ? "Hücre"
          : selection?.kind === "widget"
            ? "Widget"
            : "Özellikler";

  const body =
    !open ? (
      <p className="zc-muted zc-drawer-empty">
        Area, satır, hücre veya widget seçin.
      </p>
    ) : selection?.kind === "widget" && widget ? (
      <div className="zc-drawer-body">
        <label className="zc-field">
          <span>Tür</span>
          <select
            value={widget.type}
            onChange={(e) => {
              const type = e.target.value;
              updateWidget(
                selection.rowId,
                selection.cellId,
                selection.widgetId,
                {
                  type,
                  configJson: widgetRegistry.defaultConfigJson(type),
                },
              );
            }}
          >
            {options.map((w) => (
              <option key={w.type} value={w.type}>
                {w.label}
              </option>
            ))}
          </select>
        </label>

        {fieldGroups.map((group, index) => (
          <section
            key={`${group.title ?? "default"}-${index}`}
            className="zc-field-group"
          >
            {group.title ? (
              <h3 className="zc-field-group-title">{group.title}</h3>
            ) : null}
            {group.fields.map((field) => (
              <WidgetFieldControl
                key={field.key}
                field={field}
                config={config}
                onPatch={patchConfig}
                onOpenMedia={() => setPickerOpen(true)}
              />
            ))}
          </section>
        ))}

        {!definition ? (
          <p className="zc-muted">
            Bilinmeyen widget tipi — registry’de yok: {widget.type}
          </p>
        ) : null}

        <p className="zc-hint">
          Save ≠ Publish — yerel draft + PreviewHub. Marketplace field builder
          yok.
        </p>

        <MediaPicker
          open={pickerOpen}
          onClose={() => setPickerOpen(false)}
          onSelect={onMediaSelect}
        />
      </div>
    ) : (
      <div className="zc-drawer-body">
        <p className="zc-muted" data-kind={selection?.kind}>
          {selection?.kind === "area"
            ? "StudioElementKind.Area — yapı özellikleri (kabuk; kalıcılık B5)."
            : "Yapı özellikleri (StudioElementDocument structure DTO mirror)."}
        </p>
        {fieldGroups.map((group, index) => (
          <section
            key={`${group.title ?? "default"}-${index}`}
            className="zc-field-group"
          >
            {group.title ? (
              <h3 className="zc-field-group-title">{group.title}</h3>
            ) : null}
            {group.fields.map((field) => (
              <WidgetFieldControl
                key={field.key}
                field={field}
                config={config}
                onPatch={patchConfig}
              />
            ))}
          </section>
        ))}
      </div>
    );

  return (
    <aside
      className={
        isRail
          ? `zc-properties-rail${open ? " has-selection" : ""}`
          : `zc-drawer${open ? " is-open" : ""}`
      }
      aria-label="Özellikler"
      aria-hidden={isRail ? false : !open}
      data-variant={variant}
      data-selection-kind={selection?.kind ?? "none"}
    >
      <div
        className={isRail ? "zc-properties-rail-panel" : "zc-drawer-panel"}
        ref={panelRef}
      >
        <header className="zc-drawer-head">
          <h2 className="zc-drawer-title">
            {isRail ? (open ? title : "Özellikler") : `${title} ayarları`}
          </h2>
          {open ? (
            <button
              type="button"
              className="zc-icon-btn"
              aria-label="Seçimi temizle"
              onClick={() => select(null)}
            >
              ×
            </button>
          ) : null}
        </header>
        {body}
      </div>
    </aside>
  );
}
