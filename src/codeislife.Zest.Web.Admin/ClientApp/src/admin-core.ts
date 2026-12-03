import "../styles/admin.scss";
import { initDataTables } from "./datatable";
import { initFormBuilder } from "./form-builder";
import { initMediaLibrary } from "./media-picker";

/**
 * Zest Admin shell entry (progressive enhancement).
 * SCSS design catalog + DataTable + media-picker + form-builder.
 */
const root = document.querySelector(".zest-admin");
if (root) {
  root.setAttribute("data-zest-admin-ready", "true");
}

initDataTables();
initMediaLibrary();
initFormBuilder();

export {};
