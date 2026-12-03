import "../styles/admin.css";

/**
 * Zest Admin shell entry (progressive enhancement).
 * api-client / datatable / lazy page entries sonraki fazlarda buraya bağlanır.
 */
const root = document.querySelector(".zest-admin");
if (root) {
  root.setAttribute("data-zest-admin-ready", "true");
}

export {};
