/**
 * Close → Public returnUrl: yayınlanmamış draft varsa ?zest_draft=1 ekle
 * (Save ≠ Publish — canlıda taslak görünmez).
 * window’a bağımlı değil (vitest / SSR güvenli).
 */
export function withDraftQueryIfNeeded(
  closeUrl: string,
  hasUnpublishedChanges: boolean,
  dirty: boolean,
): string {
  if (!closeUrl || (!hasUnpublishedChanges && !dirty)) return closeUrl;

  const pathOnly = extractPathname(closeUrl);
  if (pathOnly.startsWith("/admin")) return closeUrl;

  if (hasDraftQuery(closeUrl)) return closeUrl;

  const hashIdx = closeUrl.indexOf("#");
  const beforeHash = hashIdx >= 0 ? closeUrl.slice(0, hashIdx) : closeUrl;
  const hash = hashIdx >= 0 ? closeUrl.slice(hashIdx) : "";
  const joiner = beforeHash.includes("?") ? "&" : "?";
  return `${beforeHash}${joiner}zest_draft=1${hash}`;
}

function extractPathname(url: string): string {
  if (url.startsWith("/")) {
    const q = url.indexOf("?");
    const h = url.indexOf("#");
    let end = url.length;
    if (q >= 0) end = Math.min(end, q);
    if (h >= 0) end = Math.min(end, h);
    return url.slice(0, end) || "/";
  }

  try {
    return new URL(url).pathname || "/";
  } catch {
    return "/";
  }
}

function hasDraftQuery(url: string): boolean {
  const qIdx = url.indexOf("?");
  if (qIdx < 0) return false;
  const hashIdx = url.indexOf("#", qIdx);
  const query = hashIdx >= 0 ? url.slice(qIdx + 1, hashIdx) : url.slice(qIdx + 1);
  return query
    .split("&")
    .some(
      (p) =>
        p === "zest_draft" ||
        p.startsWith("zest_draft="),
    );
}
