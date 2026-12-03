import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel,
} from "@microsoft/signalr";
import type { CanvasRow } from "../types/canvas";

export type PreviewRole = "editor" | "preview";

export interface PreviewDraftSnapshot {
  draftToken: string;
  pageId: string;
  rows: CanvasRow[];
  updatedAtUtc: string;
  connectionId?: string | null;
}

export interface PreviewHubOptions {
  hubUrl: string;
  draftToken: string;
  pageId: string;
  role: PreviewRole;
  onDraftUpdated?: (snapshot: PreviewDraftSnapshot) => void;
  onStatus?: (status: "connecting" | "connected" | "disconnected" | "error", detail?: string) => void;
}

/** SignalR PreviewHub istemci sarmalayıcısı — Admin editor ↔ preview. */
export class PreviewHubClient {
  private connection: HubConnection;
  private readonly opts: PreviewHubOptions;
  private pushTimer: ReturnType<typeof setTimeout> | null = null;
  private disposed = false;

  constructor(opts: PreviewHubOptions) {
    this.opts = opts;
    this.connection = new HubConnectionBuilder()
      .withUrl(opts.hubUrl)
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();

    this.connection.on("DraftUpdated", (snapshot: PreviewDraftSnapshot) => {
      this.opts.onDraftUpdated?.(normalizeSnapshot(snapshot));
    });

    this.connection.onreconnecting(() => this.opts.onStatus?.("connecting"));
    this.connection.onreconnected(() => {
      void this.join();
      this.opts.onStatus?.("connected");
    });
    this.connection.onclose(() => this.opts.onStatus?.("disconnected"));
  }

  async start(): Promise<void> {
    if (this.disposed) return;
    this.opts.onStatus?.("connecting");
    try {
      if (this.connection.state === HubConnectionState.Disconnected) {
        await this.connection.start();
      }
      await this.join();
      this.opts.onStatus?.("connected");
    } catch (err) {
      const detail = err instanceof Error ? err.message : String(err);
      this.opts.onStatus?.("error", detail);
      throw err;
    }
  }

  async stop(): Promise<void> {
    this.disposed = true;
    if (this.pushTimer) {
      clearTimeout(this.pushTimer);
      this.pushTimer = null;
    }
    try {
      if (this.connection.state !== HubConnectionState.Disconnected) {
        await this.connection.invoke("LeavePreviewAsync", this.opts.draftToken);
        await this.connection.stop();
      }
    } catch {
      /* ignore shutdown races */
    }
    this.opts.onStatus?.("disconnected");
  }

  /** Editor: draft satırlarını debounce ile yayınlar. */
  schedulePush(rows: CanvasRow[], delayMs = 200): void {
    if (this.opts.role !== "editor" || this.disposed) return;
    if (this.pushTimer) clearTimeout(this.pushTimer);
    this.pushTimer = setTimeout(() => {
      void this.pushNow(rows);
    }, delayMs);
  }

  async pushNow(rows: CanvasRow[]): Promise<void> {
    if (this.opts.role !== "editor" || this.disposed) return;
    if (this.connection.state !== HubConnectionState.Connected) return;
    const rowsJson = JSON.stringify(rows);
    await this.connection.invoke(
      "PushDraftAsync",
      this.opts.draftToken,
      this.opts.pageId,
      rowsJson,
    );
  }

  private async join(): Promise<void> {
    await this.connection.invoke(
      "JoinPreviewAsync",
      this.opts.draftToken,
      this.opts.role,
    );
  }
}

function normalizeSnapshot(raw: PreviewDraftSnapshot): PreviewDraftSnapshot {
  return {
    draftToken: raw.draftToken,
    pageId: raw.pageId,
    rows: Array.isArray(raw.rows) ? raw.rows : [],
    updatedAtUtc: raw.updatedAtUtc,
    connectionId: raw.connectionId ?? null,
  };
}
