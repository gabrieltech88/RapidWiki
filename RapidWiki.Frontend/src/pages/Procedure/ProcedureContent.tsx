import { useLayoutEffect, useMemo, useRef, type MouseEvent } from "react";
import { getSchema, type JSONContent } from "@tiptap/core";
import { DOMSerializer } from "@tiptap/pm/model";
import { StarterKit } from "@tiptap/starter-kit";
import { TableKit } from "@tiptap/extension-table";
import { TaskItem, TaskList } from "@tiptap/extension-list";
import { TextAlign } from "@tiptap/extension-text-align";
import { Typography } from "@tiptap/extension-typography";
import { TextStyleKit } from "@tiptap/extension-text-style";
import { Highlight } from "@tiptap/extension-highlight";
import { Subscript } from "@tiptap/extension-subscript";
import { Superscript } from "@tiptap/extension-superscript";
import ReactMarkdown, { type Components } from "react-markdown";
import remarkGfm from "remark-gfm";

import { WikiImage } from "@/components/tiptap-node/image-node/wiki-image";
import { HorizontalRule } from "@/components/tiptap-node/horizontal-rule-node/horizontal-rule-node-extension";
import { parseTiptapJson, removeImageUploadNodes } from "@/lib/procedure-content";
import { useToast } from "@/contexts/ToastContext";

import "@/components/tiptap-node/blockquote-node/blockquote-node.scss";
import "@/components/tiptap-node/code-block-node/code-block-node.scss";
import "@/components/tiptap-node/horizontal-rule-node/horizontal-rule-node.scss";
import "@/components/tiptap-node/list-node/list-node.scss";
import "@/components/tiptap-node/image-node/image-node.scss";
import "@/components/tiptap-node/heading-node/heading-node.scss";
import "@/components/tiptap-node/paragraph-node/paragraph-node.scss";
import "@/components/tiptap-templates/simple/simple-editor.scss";
import styles from "./Procedure.module.css";

const schema = getSchema([
    StarterKit.configure({ horizontalRule: false }),
    TextStyleKit,
    HorizontalRule,
    TextAlign.configure({ types: ["heading", "paragraph"] }),
    TaskList,
    TaskItem.configure({ nested: true }),
    Highlight.configure({ multicolor: true }),
    WikiImage,
    TableKit.configure({ table: { renderWrapper: true } }),
    Typography,
    Superscript,
    Subscript,
]);
const serializer = DOMSerializer.fromSchema(schema);

const copyLabel = "Copiar código";
const markdownComponents: Components = {
    pre: ({ children }) => (
        <div className={styles.codeBlock}>
            <button className={styles.copyCode} data-copy-code type="button" aria-label={copyLabel} />
            <pre>{children}</pre>
        </div>
    ),
};

function StaticTiptap({ content }: { content: JSONContent }) {
    const host = useRef<HTMLDivElement>(null);

    useLayoutEffect(() => {
        const element = host.current;
        if (!element) return;

        try {
            const node = schema.nodeFromJSON(content);
            const fragment = serializer.serializeFragment(node.content);
            for (const checkbox of fragment.querySelectorAll<HTMLInputElement>('input[type="checkbox"]')) {
                checkbox.disabled = true;
            }
            for (const pre of fragment.querySelectorAll("pre")) {
                const wrapper = document.createElement("div");
                wrapper.className = styles.codeBlock;
                const button = document.createElement("button");
                button.type = "button";
                button.className = styles.copyCode;
                button.dataset.copyCode = "";
                button.setAttribute("aria-label", copyLabel);
                pre.replaceWith(wrapper);
                wrapper.append(button, pre);
            }
            element.replaceChildren(fragment);
        } catch {
            element.textContent = "Não foi possível exibir o conteúdo do procedimento.";
        }
    }, [content]);

    return <div ref={host} className="tiptap ProseMirror simple-editor readonly" />;
}

export function ProcedureContent({ content }: { content: string }) {
    const notify = useToast();
    const tiptap = useMemo(() => {
        const json = parseTiptapJson(content);
        return json ? removeImageUploadNodes(json) : null;
    }, [content]);

    async function copyCode(event: MouseEvent<HTMLDivElement>) {
        if (!(event.target instanceof Element)) return;
        const button = event.target.closest<HTMLButtonElement>("button[data-copy-code]");
        const code = button?.parentElement?.querySelector("pre > code");
        if (!code) return;

        try {
            await navigator.clipboard.writeText(code.textContent ?? "");
            notify({ type: "success", message: "Código copiado." });
        } catch {
            notify({ type: "error", message: "Não foi possível copiar o código." });
        }
    }

    return (
        <div className={styles.markdown} onClick={copyCode}>
            {tiptap ? (
                <div className="procedure-tiptap-viewer simple-editor-content">
                    <StaticTiptap content={tiptap} />
                </div>
            ) : (
                <ReactMarkdown remarkPlugins={[remarkGfm]} components={markdownComponents}>
                    {content}
                </ReactMarkdown>
            )}
        </div>
    );
}
