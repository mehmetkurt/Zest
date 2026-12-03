import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { CanvasApp } from "./components/CanvasApp";
import { registerBuiltinCanvasPatterns } from "./patterns";
import { bootstrapCanvas } from "./store/canvasStore";
import { registerBuiltinWidgets } from "./widgets/builtins";
import "./styles/canvas.css";

registerBuiltinWidgets();
registerBuiltinCanvasPatterns();

const mount = document.getElementById("zest-canvas");

if (mount) {
  const pageId = mount.dataset.pageId ?? "";
  const draftToken = mount.dataset.draftToken ?? "";
  const previewUrl = mount.dataset.previewUrl ?? "";
  const hubUrl = mount.dataset.hubUrl ?? "/hubs/preview";

  void bootstrapCanvas(pageId).then(() => {
    mount.replaceChildren();
    createRoot(mount).render(
      <StrictMode>
        <CanvasApp
          hubUrl={hubUrl}
          draftToken={draftToken}
          previewUrl={previewUrl || undefined}
        />
      </StrictMode>,
    );
  });
} else {
  console.warn("[zest-canvas] #zest-canvas mount bulunamadı.");
}
