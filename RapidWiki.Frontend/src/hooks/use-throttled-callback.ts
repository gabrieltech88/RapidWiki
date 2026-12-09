import { useEffect, useMemo } from "react"
import throttle from "lodash.throttle"

interface ThrottleSettings {
  leading?: boolean
  trailing?: boolean
}

export function useThrottledCallback<Args extends unknown[], Result>(
  callback: (...args: Args) => Result,
  wait = 250,
  { leading = false, trailing = true }: ThrottleSettings = {}
) {
  const handler = useMemo(
    () => throttle(callback, wait, { leading, trailing }),
    [callback, wait, leading, trailing]
  )

  useEffect(() => () => handler.cancel(), [handler])

  return handler
}
