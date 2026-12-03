import { listCanvasPatterns } from "../patterns";
import { useCanvasStore } from "../store/canvasStore";

/** Hazır satır/blok kalıpları — tıkla → draft’a ekle; marketplace yok. */
export function PatternInserter() {
  const insertPattern = useCanvasStore((s) => s.insertPattern);
  const patterns = listCanvasPatterns();

  return (
    <section className="zc-patterns" aria-label="Blok kalıpları">
      <h2 className="zc-palette-title">Kalıplar</h2>
      <p className="zc-palette-hint">Hazır satır ekle — draft’a append</p>
      <ul className="zc-palette-list">
        {patterns.map((pattern) => (
          <li key={pattern.id}>
            <button
              type="button"
              className="zc-palette-item zc-pattern-item"
              title={`${pattern.label} — draft sonuna ekle`}
              onClick={() => insertPattern(pattern.id)}
            >
              <span className="zc-palette-grip" aria-hidden>
                ⊞
              </span>
              <span className="zc-palette-item-body">
                <span className="zc-palette-item-label">{pattern.label}</span>
                <span className="zc-palette-item-desc">{pattern.description}</span>
              </span>
            </button>
          </li>
        ))}
      </ul>
      <p className="zc-palette-footer">
        Marketplace yok — contribution:{" "}
        <code>registerCanvasPattern</code> · {patterns.length} kalıp.
      </p>
    </section>
  );
}
