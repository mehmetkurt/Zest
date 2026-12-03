import { StrictMode } from "react";
import { createRoot } from "react-dom/client";
import { PreviewApp } from "./PreviewApp";
import "./preview.css";

const mount = document.getElementById("zest-preview");

if (mount) {
  const pageId = mount.dataset.pageId ?? "";
  const draftToken = mount.dataset.draftToken ?? "";
  const hubUrl = mount.dataset.hubUrl ?? "/hubs/preview";
  mount.replaceChildren();
  createRoot(mount).render(
    <StrictMode>
      <PreviewApp pageId={pageId} draftToken={draftToken} hubUrl={hubUrl} />
    </StrictMode>,
  );
} else {
  console.warn("[zest-preview] #zest-preview mount bulunamadı.");
}
