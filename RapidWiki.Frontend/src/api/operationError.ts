import { isAxiosError, isCancel } from "axios";

export function getOperationError(
    error: unknown,
    fallback: string,
    invalidRequest = "Revise os dados enviados e tente novamente.",
): string | null {
    if (isCancel(error) || (error instanceof DOMException && error.name === "AbortError")) {
        return null;
    }

    if (!isAxiosError(error)) return fallback;

    if (error.code === "ECONNABORTED" || error.code === "ETIMEDOUT") {
        return "O servidor demorou para responder. Tente novamente.";
    }

    if (error.code === "ERR_NETWORK") {
        return "Não foi possível conectar ao servidor.";
    }

    switch (error.response?.status) {
        case 400:
            return invalidRequest;
        case 401:
            return "Sessão inválida ou expirada. Entre novamente.";
        case 403:
            return "Você não possui permissão para realizar esta ação.";
        case 404:
            return "O recurso solicitado não foi encontrado.";
        case 409:
            return "Houve um conflito. Revise os dados e tente novamente.";
        case 413:
            return "O arquivo excede o tamanho permitido.";
        case 429:
            return "Muitas solicitações. Aguarde e tente novamente.";
        case 500:
            return fallback;
        case 503:
            return "Serviço indisponível no momento. Tente novamente.";
        default:
            return fallback;
    }
}
