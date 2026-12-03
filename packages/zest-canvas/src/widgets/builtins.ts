import { widgetRegistry } from "./registry";
import type { WidgetDefinition } from "./types";

const heading: WidgetDefinition = {
  type: "heading",
  label: "Başlık",
  description: "Sayfa veya bölüm başlığı",
  defaultConfig: { text: "Yeni başlık" },
  fields: [{ key: "text", label: "İçerik", kind: "textarea" }],
  preview: (config) => String(config.text ?? "—"),
};

const text: WidgetDefinition = {
  type: "text",
  label: "Metin",
  description: "Serbest metin gövdesi",
  defaultConfig: { text: "Yeni metin" },
  fields: [{ key: "text", label: "İçerik", kind: "textarea" }],
  preview: (config) => String(config.text ?? "—"),
};

const image: WidgetDefinition = {
  type: "image",
  label: "Görsel",
  description: "Admin medya kütüphanesinden seçilen görsel",
  defaultConfig: { alt: "Görsel", src: "", mediaId: "" },
  fields: [
    { key: "alt", label: "Alt metin", kind: "text" },
    { key: "src", label: "Kaynak", kind: "media" },
  ],
  preview: (config) => {
    const alt = String(config.alt ?? "");
    const src = String(config.src ?? "");
    if (alt) return alt;
    if (src) return src;
    return "Görsel yok";
  },
};

/** Örnek paket `codeislife.Zest.Widget.Callout` ile tip id eşleşmesi (Public strategy coexist). */
const callout: WidgetDefinition = {
  type: "callout",
  label: "Vurgu kutusu",
  description: "Önemli not veya uyarı metni (örnek widget paketi)",
  defaultConfig: { title: "Not", text: "Önemli bir bilgi" },
  fields: [
    { key: "title", label: "Başlık", kind: "text" },
    { key: "text", label: "İçerik", kind: "textarea" },
  ],
  preview: (config) => {
    const title = String(config.title ?? "");
    const text = String(config.text ?? "");
    if (title && text) return `${title}: ${text}`;
    return title || text || "—";
  },
};

let registered = false;

/** Builtin + örnek paket tipi kayıtları (idempotent); marketplace yok. */
export function registerBuiltinWidgets(): void {
  if (registered) return;
  for (const def of [heading, text, image, callout]) {
    widgetRegistry.register(def);
  }
  registered = true;
}
