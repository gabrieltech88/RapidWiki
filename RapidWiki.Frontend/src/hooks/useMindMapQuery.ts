import { useEffect, useState } from "react";
import { getOperationError } from "@/api/operationError";

type QueryResult<T> = { data: T; error?: never } | { data?: never; error: string };

export function useMindMapQuery<T>(request: (signal: AbortSignal) => Promise<T>, fallback: string) {
    const [result, setResult] = useState<{ request: typeof request; attempt: number; result: QueryResult<T> }>();
    const [attempt, setAttempt] = useState(0);
    useEffect(() => {
        const controller = new AbortController();
        void request(controller.signal).then(
            data => {
                if (!controller.signal.aborted) setResult({ request, attempt, result: { data } });
            },
            error => {
                const message = getOperationError(error, fallback);
                if (!controller.signal.aborted && message) setResult({ request, attempt, result: { error: message } });
            },
        );
        return () => controller.abort();
    }, [request, fallback, attempt]);

    const current = result?.request === request && result.attempt === attempt ? result.result : undefined;
    return { data: current?.data, error: current?.error, loading: current === undefined, retry: () => setAttempt(value => value + 1) };
}
