import {
  useCanvasStore,
  type PreviewDevice,
} from "../store/canvasStore";

const DEVICES: { id: PreviewDevice; label: string; title: string }[] = [
  { id: "desktop", label: "Masaüstü", title: "Tam genişlik canvas" },
  { id: "tablet", label: "Tablet", title: "768px çerçeve" },
  { id: "mobile", label: "Mobil", title: "390px çerçeve" },
];

/** Website Edit — canvas cihaz önizleme çerçevesi. */
export function DevicePreviewToggle() {
  const device = useCanvasStore((s) => s.previewDevice);
  const setPreviewDevice = useCanvasStore((s) => s.setPreviewDevice);

  return (
    <div
      className="zc-device-toggle"
      role="group"
      aria-label="Cihaz önizleme"
      data-zest-device-preview
    >
      {DEVICES.map((d) => (
        <button
          key={d.id}
          type="button"
          className={`zc-btn zc-btn-secondary zc-device-btn${
            device === d.id ? " is-active" : ""
          }`}
          aria-pressed={device === d.id}
          title={d.title}
          data-device={d.id}
          onClick={() => setPreviewDevice(d.id)}
        >
          {d.label}
        </button>
      ))}
    </div>
  );
}
