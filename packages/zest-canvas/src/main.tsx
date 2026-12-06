import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { CanvasApp } from "./components/CanvasApp";
import { registerBuiltinPropertyControls } from "./controls/registerBuiltinControls";
import { registerBuiltinCanvasPatterns } from "./patterns";
import { bootstrapCanvas } from "./store/canvasStore";
import { isStudioMode } from "./lib/studioMount";
import { fetchHostWidgets, hostWidgetToDefinition } from "./lib/widgetsApi";
import { registerBuiltinWidgets } from "./widgets/builtins";
import { widgetRegistry } from "./widgets/registry";
import "./styles/canvas.css";

registerBuiltinPropertyControls();
registerBuiltinWidgets();
registerBuiltinCanvasPatterns();

const mount = document.getElementById("zest-canvas");

async function hydrateWidgetsFromHost(): Promise<void> {
  try {
    const hostWidgets = await fetchHostWidgets();
    for (const dto of hostWidgets) {
      if (!dto.type || dto.enabled === false) continue;
      // Host fields varsa üzerine yaz; preview/demo builtins kalır yoksa
      if (dto.fields && dto.fields.length > 0) {
        widgetRegistry.register(hostWidgetToDefinition(dto));
      }
    }
  } catch (err) {
    console.warn("[zest-canvas] Host widget hydrate atlandı:", err);
  }
}

if (mount) {
  const pageId = mount.dataset.pageId ?? "";
  const draftToken = mount.dataset.draftToken ?? "";
  const previewUrl = mount.dataset.previewUrl ?? "";
  const hubUrl = mount.dataset.hubUrl ?? "/hubs/preview";
  const studioMode = isStudioMode(mount.dataset.studio);
  const immersive = mount.dataset.immersive === "1";
  const closeUrl = mount.dataset.closeUrl || (immersive ? "/admin/pages" : undefined);

  void (async () => {
    await hydrateWidgetsFromHost();
    await bootstrapCanvas(pageId);
    mount.replaceChildren();
    createRoot(mount).render(
      <StrictMode>
        <CanvasApp
          hubUrl={hubUrl}
          draftToken={draftToken}
          previewUrl={previewUrl || undefined}
          studioMode={studioMode}
          immersive={immersive}
          closeUrl={closeUrl}
        />
      </StrictMode>,
    );
  })();
} else {
  console.warn("[zest-canvas] #zest-canvas mount bulunamadı.");
}
