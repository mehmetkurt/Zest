import { useEffect, useRef, useState } from "react";
import { PreviewHubClient } from "../lib/previewHub";
import { useCanvasStore } from "../store/canvasStore";

export type PublisherStatus =
  | "idle"
  | "connecting"
  | "connected"
  | "disconnected"
  | "error";

/** Editor island — store değişince PreviewHub’a draft push. */
export function usePreviewPublisher(opts: {
  hubUrl: string;
  draftToken: string;
  pageId: string;
  enabled: boolean;
}): { status: PublisherStatus; detail?: string } {
  const [status, setStatus] = useState<PublisherStatus>("idle");
  const [detail, setDetail] = useState<string | undefined>();
  const clientRef = useRef<PreviewHubClient | null>(null);

  useEffect(() => {
    if (!opts.enabled || !opts.hubUrl || !opts.draftToken || !opts.pageId) {
      setStatus("idle");
      return;
    }

    let cancelled = false;
    const client = new PreviewHubClient({
      hubUrl: opts.hubUrl,
      draftToken: opts.draftToken,
      pageId: opts.pageId,
      role: "editor",
      onStatus: (next, info) => {
        if (cancelled) return;
        setStatus(next === "error" ? "error" : next);
        setDetail(info);
      },
    });
    clientRef.current = client;

    void client
      .start()
      .then(() => {
        if (cancelled) return;
        void client.pushNow(useCanvasStore.getState().rows);
      })
      .catch(() => {
        /* status already set */
      });

    const unsubscribe = useCanvasStore.subscribe((state, prev) => {
      if (state.rows === prev.rows) return;
      client.schedulePush(state.rows);
    });

    return () => {
      cancelled = true;
      unsubscribe();
      clientRef.current = null;
      void client.stop();
    };
  }, [opts.enabled, opts.hubUrl, opts.draftToken, opts.pageId]);

  return { status, detail };
}
