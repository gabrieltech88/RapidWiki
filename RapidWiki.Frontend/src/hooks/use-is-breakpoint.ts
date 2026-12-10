"use client"

import { useMemo, useSyncExternalStore } from "react"

type BreakpointMode = "min" | "max"

export function useIsBreakpoint(
  mode: BreakpointMode = "max",
  breakpoint = 768
) {
  const query = useMemo(() => {
    if (typeof window === "undefined") return null
    const expression = mode === "min"
      ? `(min-width: ${breakpoint}px)`
      : `(max-width: ${breakpoint - 1}px)`
    return window.matchMedia(expression)
  }, [mode, breakpoint])

  return useSyncExternalStore(
    useMemo(() => (onChange: () => void) => {
      query?.addEventListener("change", onChange)
      return () => query?.removeEventListener("change", onChange)
    }, [query]),
    () => query?.matches ?? false,
    () => false
  )
}
