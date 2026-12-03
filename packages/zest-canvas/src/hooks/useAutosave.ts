import { useEffect, useRef, useState } from "react";
import { savePageDraft } from "../lib/pagesApi";
import { useCanvasStore } from "../store/canvasStore";

export type AutosaveStatus =
  | "idle"
  | "pending"
  | "saving"
  | "saved"
  | "error";

const AUTOSAVE_MS = 800;

/** Dirty draft → debounce → PUT /admin/api/pages/{id}/draft (Save ≠ Publish). */
export function useAutosave(opts: {
  enabled: boolean;
}): { status: AutosaveStatus; detail?: string; flush: () => Promise<void> } {
  const [status, setStatus] = useState<AutosaveStatus>("idle");
  const [detail, setDetail] = useState<string | undefined>();
  const timerRef = useRef<ReturnType<typeof setTimeout> | null>(null);
  const inFlightRef = useRef(false);
  const generationRef = useRef(0);

  const clearTimer = () => {
    if (timerRef.current) {
      clearTimeout(timerRef.current);
      timerRef.current = null;
    }
  };

  const persist = async () => {
    const state = useCanvasStore.getState();
    if (!opts.enabled || !state.pageId || !state.dirty || !state.hydrated) {
      return;
    }
    if (inFlightRef.current) {
      setStatus("pending");
      return;
    }

    const gen = ++generationRef.current;
    inFlightRef.current = true;
    setStatus("saving");
    setDetail(undefined);

    try {
      const saved = await savePageDraft({
        pageId: state.pageId,
        title: state.title,
        slug: state.slug,
        rows: state.rows,
      });
      if (gen !== generationRef.current) return;

      const current = useCanvasStore.getState();
      // Only clear dirty if rows still match what we saved.
      if (current.rows === state.rows) {
        useCanvasStore.getState().markSaved({
          title: saved.title,
          slug: saved.slug,
          updatedAtUtc: saved.updatedAtUtc,
          latestRevisionNumber: saved.latestRevisionNumber,
          hasUnpublishedChanges: saved.hasUnpublishedChanges,
        });
        setStatus("saved");
      } else {
        setStatus("pending");
        timerRef.current = setTimeout(() => {
          void persist();
        }, AUTOSAVE_MS);
      }
    } catch (error) {
      if (gen !== generationRef.current) return;
      setStatus("error");
      setDetail(error instanceof Error ? error.message : "Kayıt hatası");
    } finally {
      inFlightRef.current = false;
    }
  };

  const flush = async () => {
    clearTimer();
    await persist();
  };

  useEffect(() => {
    if (!opts.enabled) {
      clearTimer();
      setStatus("idle");
      return;
    }

    const unsubscribe = useCanvasStore.subscribe((state, prev) => {
      if (!state.hydrated) return;
      if (!state.dirty) return;
      if (
        state.rows === prev.rows &&
        state.title === prev.title &&
        state.slug === prev.slug &&
        state.dirty === prev.dirty
      ) {
        return;
      }

      setStatus("pending");
      clearTimer();
      timerRef.current = setTimeout(() => {
        void persist();
      }, AUTOSAVE_MS);
    });

    return () => {
      unsubscribe();
      clearTimer();
    };
    // persist closes over opts.enabled; rebind when enabled flips
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [opts.enabled]);

  return { status, detail, flush };
}
