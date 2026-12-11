import { createContext } from "react";
import type { MapPreview } from "@/hooks/useMindMapCollaboration";
import type { MindMapConnection } from "@/types/MindMap";

export const MindMapCanvasActions = createContext<{
    textId: string | null;
    finishText: (id: string, value?: string, original?: string) => void;
    updateEdge?: (id: string, patch: Partial<MindMapConnection>) => void;
    lease?: (id: string | null) => void;
    preview?: (nodes: MapPreview[]) => void;
    onConflict?: () => void;
    onTextPending?: (pending: boolean) => void;
    locked: ReadonlySet<string>;
}>({ textId: null, finishText: () => {}, locked: new Set() });
