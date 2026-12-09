import { Image } from "@tiptap/extension-image"

export const WikiImage = Image.extend({
  addAttributes() {
    return {
      ...this.parent?.(),
      align: {
        default: "left",
        parseHTML: (element) =>
          element.getAttribute("data-align") || "left",
        renderHTML: (attributes) => ({
          "data-align": attributes.align,
        }),
      },
    }
  },
})
