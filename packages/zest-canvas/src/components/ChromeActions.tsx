/** Seçim chrome — taşı / çoğalt / sil (Odoo Website Edit ruhu). */
export function ChromeActions(props: {
  canMoveUp?: boolean;
  canMoveDown?: boolean;
  onMoveUp?: () => void;
  onMoveDown?: () => void;
  onDuplicate?: () => void;
  onDelete?: () => void;
  deleteLabel?: string;
}) {
  return (
    <>
      {props.onMoveUp ? (
        <button
          type="button"
          className="zc-icon-btn"
          aria-label="Yukarı taşı"
          disabled={props.canMoveUp === false}
          title="Yukarı taşı"
          onClick={(e) => {
            e.stopPropagation();
            props.onMoveUp?.();
          }}
        >
          ↑
        </button>
      ) : null}
      {props.onMoveDown ? (
        <button
          type="button"
          className="zc-icon-btn"
          aria-label="Aşağı taşı"
          disabled={props.canMoveDown === false}
          title="Aşağı taşı"
          onClick={(e) => {
            e.stopPropagation();
            props.onMoveDown?.();
          }}
        >
          ↓
        </button>
      ) : null}
      {props.onDuplicate ? (
        <button
          type="button"
          className="zc-icon-btn"
          aria-label="Çoğalt"
          title="Çoğalt"
          onClick={(e) => {
            e.stopPropagation();
            props.onDuplicate?.();
          }}
        >
          ⧉
        </button>
      ) : null}
      {props.onDelete ? (
        <button
          type="button"
          className="zc-icon-btn"
          aria-label={props.deleteLabel ?? "Sil"}
          title={props.deleteLabel ?? "Sil"}
          onClick={(e) => {
            e.stopPropagation();
            props.onDelete?.();
          }}
        >
          ×
        </button>
      ) : null}
    </>
  );
}
