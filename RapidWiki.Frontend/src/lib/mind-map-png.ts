const maxSide = 8192;
const maxPixels = 24_000_000;
export type PngScale = "1" | "2" | "3" | "fit";

export class PngSizeError extends Error {
    constructor(compatibleScale: number) {
        super(compatibleScale >= 1
            ? `Essa resolução excede o limite do navegador. Selecione até ${compatibleScale}×.`
            : "O mapa excede o limite em 1×. Selecione Ajustar aos limites.");
    }
}

export async function renderMindMapPng(svg: Blob, scale: PngScale, signal: AbortSignal): Promise<Blob> {
    const graphic = new DOMParser().parseFromString(await svg.text(), "image/svg+xml").documentElement;
    const width = Number(graphic.getAttribute("width"));
    const height = Number(graphic.getAttribute("height"));
    if (graphic.localName !== "svg" || !Number.isFinite(width) || !Number.isFinite(height) || width < 1 || height < 1)
        throw new Error("A API não retornou uma imagem válida.");

    const compatible = Math.min(3, maxSide / Math.max(width, height), Math.sqrt(maxPixels / (width * height)));
    const ratio = scale === "fit" ? Math.min(1, compatible) : Number(scale);
    if (ratio > compatible) throw new PngSizeError(Math.floor(compatible));
    const pixelsWide = Math.max(1, Math.floor(width * ratio));
    const pixelsHigh = Math.max(1, Math.floor(height * ratio));
    if (pixelsWide * pixelsHigh > maxPixels) throw new PngSizeError(Math.floor(compatible));

    // Decode the SVG at the bounded output size. Its viewBox still describes the complete map.
    graphic.setAttribute("width", String(pixelsWide));
    graphic.setAttribute("height", String(pixelsHigh));
    const source = new Blob([new XMLSerializer().serializeToString(graphic)], { type: "image/svg+xml;charset=utf-8" });
    const url = URL.createObjectURL(source);
    const bitmap = new Image();
    const canvas = document.createElement("canvas");
    try {
        signal.throwIfAborted();
        bitmap.src = url;
        await bitmap.decode();
        signal.throwIfAborted();
        canvas.width = pixelsWide;
        canvas.height = pixelsHigh;
        const context = canvas.getContext("2d");
        if (!context) throw new PngSizeError(0);
        context.drawImage(bitmap, 0, 0);
        const result = await new Promise<Blob | null>(resolve => canvas.toBlob(resolve, "image/png"));
        signal.throwIfAborted();
        if (!result) throw new PngSizeError(0);
        return result;
    } finally {
        URL.revokeObjectURL(url);
        canvas.width = canvas.height = 1;
    }
}
