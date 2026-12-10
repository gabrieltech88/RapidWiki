import { Image } from "@tiptap/extension-image"
import { NodeSelection } from "@tiptap/pm/state"

const handles = [
  { name: "top-left", x: -1, y: -1 },
  { name: "top-right", x: 1, y: -1 },
  { name: "bottom-left", x: -1, y: 1 },
  { name: "bottom-right", x: 1, y: 1 },
  { name: "left", x: -1, y: 0 },
  { name: "right", x: 1, y: 0 },
  { name: "top", x: 0, y: -1 },
  { name: "bottom", x: 0, y: 1 },
]
const maxDimension = 32767

function dimension(value: unknown) {
  const number = typeof value === "string" && /^\d+$/.test(value) ? Number(value) : value
  return typeof number === "number" && Number.isInteger(number) && number > 0 && number <= maxDimension
    ? number
    : null
}

export const WikiImage = Image.extend({
  addAttributes() {
    return {
      ...this.parent?.(),
      width: {
        default: null,
        parseHTML: (element) => dimension(element.getAttribute("width")),
        renderHTML: (attributes) => ({ width: dimension(attributes.width) }),
      },
      height: {
        default: null,
        parseHTML: (element) => dimension(element.getAttribute("height")),
        renderHTML: (attributes) => {
          const height = dimension(attributes.height)
          return height ? { height, style: `height: ${height}px` } : {}
        },
      },
      align: {
        default: "left",
        parseHTML: (element) => element.getAttribute("data-align") || "left",
        renderHTML: (attributes) => ({ "data-align": attributes.align }),
      },
    }
  },

  addNodeView() {
    if (!this.options.resize || !this.options.resize.enabled) return null

    return ({ node, getPos, view }) => {
      let current = node
      const dom = document.createElement("div")
      dom.className = "wiki-image"
      dom.contentEditable = "false"

      const frame = document.createElement("div")
      frame.className = "wiki-image-frame"
      const image = document.createElement("img")
      image.draggable = false
      const size = document.createElement("span")
      size.className = "wiki-image-size"
      size.setAttribute("aria-hidden", "true")
      size.hidden = true
      frame.append(image, size)
      dom.append(frame)

      let cancelResize: (() => void) | undefined

      function syncImage() {
        const { src, alt, title, width, height, align } = current.attrs
        if (typeof src === "string" && src) {
          if (image.getAttribute("src") !== src) image.setAttribute("src", src)
        } else {
          image.removeAttribute("src")
        }
        image.alt = typeof alt === "string" ? alt : ""
        image.title = typeof title === "string" ? title : ""
        dom.dataset.align = align === "center" || align === "right" ? align : "left"
        const savedWidth = dimension(width)
        const savedHeight = dimension(height)
        if (savedWidth) image.setAttribute("width", String(savedWidth))
        else image.removeAttribute("width")
        if (savedHeight) image.setAttribute("height", String(savedHeight))
        else image.removeAttribute("height")
        image.style.height = savedHeight ? `${savedHeight}px` : ""
      }

      function selectImage(event: MouseEvent) {
        const position = getPos()
        if (!view.editable || position === undefined || event.button !== 0) return
        const { state } = view
        if (!(state.selection instanceof NodeSelection && state.selection.from === position)) {
          view.dispatch(state.tr.setSelection(NodeSelection.create(state.doc, position)))
        }
        view.focus()
      }

      image.addEventListener("click", selectImage)

      for (const direction of handles) {
        const handle = document.createElement("span")
        handle.className = "wiki-image-handle"
        handle.dataset.corner = direction.name
        handle.setAttribute("aria-hidden", "true")
        handle.addEventListener("pointerdown", (event) => {
          if (
            event.button !== 0 || !event.isPrimary || cancelResize || !view.editable ||
            !dom.classList.contains("ProseMirror-selectednode") || !image.naturalWidth || !image.naturalHeight
          ) return

          const parent = dom.parentElement
          if (!parent) return
          event.preventDefault()
          event.stopPropagation()
          handle.setPointerCapture(event.pointerId)

          const { width: startWidth, height: startHeight } = image.getBoundingClientRect()
          const ratio = image.naturalWidth / image.naturalHeight
          const padding = getComputedStyle(parent)
          const inlinePadding = parseFloat(padding.paddingLeft) + parseFloat(padding.paddingRight)
          const limit = () => Math.max(1, Math.floor(Math.min(
            parent.clientWidth - inlinePadding, maxDimension,
          )))
          const horizontalScale = dom.dataset.align === "center" ? 2 : 1
          const originalWidth = Math.max(1, Math.round(startWidth))
          const originalHeight = Math.max(1, Math.round(startHeight))
          let width = originalWidth
          let height = originalHeight
          let changed = false

          function showSize() {
            size.textContent = `${width} × ${height} px`
          }

          function move(pointer: PointerEvent) {
            if (pointer.pointerId !== event.pointerId) return
            const x = (pointer.clientX - event.clientX) * direction.x * horizontalScale
            const y = (pointer.clientY - event.clientY) * direction.y
            const max = limit()
            const clamp = (value: number, min: number, upper: number) =>
              Math.round(Math.max(Math.min(min, upper), Math.min(upper, value)))

            if (direction.x && direction.y && !pointer.shiftKey) {
              const proportionalWidth = Math.abs(x) >= Math.abs(y * ratio)
                ? startWidth + x : (startHeight + y) * ratio
              width = clamp(proportionalWidth, Math.max(48, Math.ceil(24 * ratio)), Math.min(max, maxDimension * ratio))
              height = clamp(width / ratio, 1, maxDimension)
            } else {
              width = direction.x ? clamp(startWidth + x, 48, max) : originalWidth
              height = direction.y ? clamp(startHeight + y, 24, maxDimension) : originalHeight
            }

            changed = width !== originalWidth || height !== originalHeight
            image.style.width = `${width}px`
            image.style.height = `${height}px`
            showSize()
          }

          function cleanup() {
            if (!cancelResize) return
            cancelResize = undefined
            size.hidden = true
            image.style.removeProperty("width")
            syncImage()
            handle.removeEventListener("pointermove", move)
            handle.removeEventListener("pointerup", finish)
            handle.removeEventListener("pointercancel", cancel)
            handle.removeEventListener("lostpointercapture", cancel)
            if (handle.hasPointerCapture(event.pointerId)) handle.releasePointerCapture(event.pointerId)
          }

          function finish(pointer: PointerEvent) {
            if (pointer.pointerId !== event.pointerId) return
            const position = getPos()
            if (changed && view.editable && position !== undefined && view.state.doc.nodeAt(position) === current) {
              const transaction = view.state.tr.setNodeMarkup(position, undefined, {
                ...current.attrs,
                width: direction.x ? width : dimension(current.attrs.width) ?? width,
                height: direction.y ? height : dimension(current.attrs.height) ?? height,
              })
              view.dispatch(transaction.setSelection(NodeSelection.create(transaction.doc, position)))
            }
            cleanup()
          }

          function cancel(pointer: PointerEvent) {
            if (pointer.pointerId === event.pointerId) cleanup()
          }

          cancelResize = cleanup
          size.hidden = false
          showSize()
          handle.addEventListener("pointermove", move)
          handle.addEventListener("pointerup", finish)
          handle.addEventListener("pointercancel", cancel)
          handle.addEventListener("lostpointercapture", cancel)
        })
        frame.append(handle)
      }

      syncImage()
      return {
        dom,
        update(updatedNode) {
          if (updatedNode.type !== current.type) return false
          if (updatedNode !== current) cancelResize?.()
          current = updatedNode
          syncImage()
          return true
        },
        deselectNode() {
          cancelResize?.()
          dom.classList.remove("ProseMirror-selectednode")
        },
        stopEvent(event) {
          return event.target instanceof HTMLElement && event.target.classList.contains("wiki-image-handle")
        },
        ignoreMutation: () => true,
        destroy() {
          cancelResize?.()
          image.removeEventListener("click", selectImage)
        },
      }
    }
  },
})
