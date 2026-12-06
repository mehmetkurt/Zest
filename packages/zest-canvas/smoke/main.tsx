import { DndContext, closestCenter, type DragEndEvent } from "@dnd-kit/core";
import {
  SortableContext,
  arrayMove,
  useSortable,
  verticalListSortingStrategy,
} from "@dnd-kit/sortable";
import { CSS } from "@dnd-kit/utilities";
import { useEffect, useRef, useState, type CSSProperties } from "react";
import { createRoot } from "react-dom/client";
import { attachFocusTrap } from "../src/a11y/focusTrap";
import { prefersReducedMotion } from "../src/a11y/reducedMotion";
import { useCanvasDndSensors } from "../src/dnd/sensors";
import "./smoke.css";

type Item = { id: string; label: string };

function SortableRow({ item }: { item: Item }) {
  const { attributes, listeners, setNodeRef, transform, transition } =
    useSortable({ id: item.id });
  const style: CSSProperties = {
    transform: CSS.Transform.toString(transform),
    transition,
  };
  return (
    <li
      ref={setNodeRef}
      style={style}
      className="smoke-row"
      data-testid={`row-${item.id}`}
    >
      <button
        type="button"
        className="smoke-drag"
        aria-label={`Sürükle ${item.label}`}
        data-testid={`drag-${item.id}`}
        {...attributes}
        {...listeners}
      >
        ⋮⋮
      </button>
      <span>{item.label}</span>
    </li>
  );
}

function SmokeApp() {
  const [items, setItems] = useState<Item[]>([
    { id: "a", label: "Satır A" },
    { id: "b", label: "Satır B" },
    { id: "c", label: "Satır C" },
  ]);
  const [drawerOpen, setDrawerOpen] = useState(false);
  const drawerRef = useRef<HTMLDivElement>(null);
  const sensors = useCanvasDndSensors();

  useEffect(() => {
    if (!drawerOpen || !drawerRef.current) return;
    return attachFocusTrap(drawerRef.current, {
      onEscape: () => setDrawerOpen(false),
    });
  }, [drawerOpen]);

  const onDragEnd = (event: DragEndEvent) => {
    const { active, over } = event;
    if (!over || active.id === over.id) return;
    setItems((prev) => {
      const from = prev.findIndex((i) => i.id === active.id);
      const to = prev.findIndex((i) => i.id === over.id);
      if (from < 0 || to < 0) return prev;
      return arrayMove(prev, from, to);
    });
  };

  return (
    <div className="smoke-app" data-testid="smoke-app">
      <header className="smoke-head">
        <h1>C6 smoke</h1>
        <p data-testid="reduced-motion">
          reduced-motion: {prefersReducedMotion() ? "yes" : "no"}
        </p>
        <button
          type="button"
          data-testid="open-drawer"
          onClick={() => setDrawerOpen(true)}
        >
          Drawer aç
        </button>
      </header>

      <DndContext
        sensors={sensors}
        collisionDetection={closestCenter}
        onDragEnd={onDragEnd}
      >
        <SortableContext
          items={items.map((i) => i.id)}
          strategy={verticalListSortingStrategy}
        >
          <ul className="smoke-list" data-testid="sortable-list">
            {items.map((item) => (
              <SortableRow key={item.id} item={item} />
            ))}
          </ul>
        </SortableContext>
      </DndContext>

      <ol className="smoke-order" data-testid="order">
        {items.map((i) => (
          <li key={i.id}>{i.id}</li>
        ))}
      </ol>

      {drawerOpen ? (
        <div className="smoke-backdrop" data-testid="drawer-backdrop">
          <div
            className="smoke-drawer"
            ref={drawerRef}
            role="dialog"
            aria-modal="true"
            aria-label="Smoke drawer"
            data-testid="drawer"
          >
            <h2>Özellikler</h2>
            <button type="button" data-testid="drawer-first">
              İlk odak
            </button>
            <input data-testid="drawer-input" aria-label="Alan" />
            <button
              type="button"
              data-testid="close-drawer"
              onClick={() => setDrawerOpen(false)}
            >
              Kapat
            </button>
          </div>
        </div>
      ) : null}
    </div>
  );
}

const root = document.getElementById("root");
if (root) {
  createRoot(root).render(<SmokeApp />);
}
