import "../styles/tailwind.css";
import "../styles/admin.scss";
import { initCatalogEditors } from "./catalog-editor";
import { initDataTables } from "./datatable";
import { initFormBuilder } from "./form-builder";
import { initHelpPanel } from "./help-panel";
import { initMobileNav } from "./mobile-nav";
import { initNavMenu } from "./nav-menu";

/**
 * Zest Admin shell entry (progressive enhancement).
 * Tailwind utilities (@source Razor) + SCSS catalog + DataTable /
 * catalog-editor / form-builder / help / mobile nav / nested nav.
 * Media picker/library → Modules.Media SWA (catalog inject; M2).
 */
const root = document.querySelector(".zest-admin");
if (root) {
  root.setAttribute("data-zest-admin-ready", "true");
}

initDataTables();
initCatalogEditors();
initFormBuilder();
initHelpPanel();
initMobileNav();
initNavMenu();

export {};
