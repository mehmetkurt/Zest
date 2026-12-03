import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { CanvasApp } from "./components/CanvasApp";
import { bootstrapCanvas } from "./store/canvasStore";
import "./styles/canvas.css";

const mount = document.getElementById("zest-canvas");

if (mount) {
  const pageId = mount.dataset.pageId ?? "";
  bootstrapCanvas(pageId);
  mount.replaceChildren();
  createRoot(mount).render(
    <StrictMode>
      <CanvasApp />
    </StrictMode>,
  );
} else {
  console.warn("[zest-canvas] #zest-canvas mount bulunamadı.");
}
