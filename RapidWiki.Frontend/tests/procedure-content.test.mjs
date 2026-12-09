import assert from "node:assert/strict";
import test from "node:test";

import { getSchema } from "@tiptap/core";
import { TableKit } from "@tiptap/extension-table";
import { StarterKit } from "@tiptap/starter-kit";

import { WikiImage } from "../src/components/tiptap-node/image-node/wiki-image.ts";
import {
    hasPendingImageUpload,
    parseTiptapJson,
    removeImageUploadNodes,
} from "../src/lib/procedure-content.ts";

const schema = getSchema([StarterKit, TableKit, WikiImage]);
const upload = { type: "imageUpload", attrs: { limit: 3 } };

test("a legacy upload placeholder does not hide the rest of a procedure", () => {
    const paragraph = {
        type: "paragraph",
        content: [{
            type: "text",
            text: "Anexo",
            marks: [
                { type: "bold" },
                { type: "link", attrs: { href: "/documentos/manual.pdf" } },
            ],
        }],
    };
    const image = {
        type: "image",
        attrs: { src: "https://wiki.example/manual.png", align: "center", width: 320 },
    };
    const table = {
        type: "table",
        content: [{
            type: "tableRow",
            content: [{ type: "tableCell", content: [upload, paragraph] }],
        }],
    };
    const stored = { type: "doc", content: [paragraph, upload, image, table] };
    assert.throws(() => schema.nodeFromJSON(stored), /Unknown node type: imageUpload/);

    const document = removeImageUploadNodes(parseTiptapJson(JSON.stringify(stored)));
    assert.equal(hasPendingImageUpload(document), false);
    assert.equal(hasPendingImageUpload(stored), true);

    const rendered = schema.nodeFromJSON(document);
    rendered.check();
    assert.equal(rendered.textContent, "AnexoAnexo");
    assert.equal(rendered.child(0).firstChild.marks[0].attrs.href, "/documentos/manual.pdf");
    assert.equal(rendered.child(1).attrs.align, "center");
    assert.equal(rendered.child(1).attrs.width, 320);
    assert.equal(rendered.child(2).type.name, "table");
});

test("containers remain valid when the placeholder was their only block", () => {
    const stored = { type: "doc", content: [{ type: "blockquote", content: [upload] }] };
    const document = schema.nodeFromJSON(removeImageUploadNodes(stored));
    document.check();
    assert.equal(document.firstChild.firstChild.type.name, "paragraph");
});

test("Markdown retains its existing fallback and valid JSON does not need cleanup", () => {
    assert.equal(parseTiptapJson("# Procedimento"), null);
    const stored = { type: "doc", content: [{ type: "paragraph" }] };
    assert.deepEqual(removeImageUploadNodes(stored), stored);
});
