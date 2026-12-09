import type { JSONContent } from "@tiptap/core";

export const IMAGE_UPLOAD_NODE = "imageUpload";

export function parseTiptapJson(value: string): JSONContent | null {
    try {
        const parsed = JSON.parse(value);
        return parsed?.type === "doc" ? parsed : null;
    } catch {
        return null;
    }
}

export function hasPendingImageUpload(node: JSONContent | null): boolean {
    return node?.type === IMAGE_UPLOAD_NODE ||
        (node?.content?.some(hasPendingImageUpload) ?? false);
}

export function removeImageUploadNodes(node: JSONContent): JSONContent {
    if (!node.content?.length) {
        return node;
    }

    const content = node.content
        .filter((child) => child.type !== IMAGE_UPLOAD_NODE)
        .map(removeImageUploadNodes);

    // A placeholder can be the only block inside a document or table cell.
    return {
        ...node,
        content: content.length ? content : [{ type: "paragraph" }],
    };
}
