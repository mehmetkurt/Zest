import "../styles/admin.css";
import { initMediaLibrary } from "./media-picker";

/**
 * Zest Admin shell entry (progressive enhancement).
 * api-client / datatable / lazy page entries sonraki fazlarda buraya bağlanır.
 */
const root = document.querySelector(".zest-admin");
if (root) {
  root.setAttribute("data-zest-admin-ready", "true");
}

initMediaLibrary();

export {};
