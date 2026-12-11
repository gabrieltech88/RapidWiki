import { isAxiosError } from "axios";
import { BookOpen, Eye, EyeOff } from "lucide-react";
import { useEffect, useState, type FormEvent, type ReactNode } from "react";
import { Link, useLocation, useNavigate } from "react-router";

import { getOperationError } from "@/api/operationError";
import { useToast } from "@/contexts/ToastContext";
import { useAuth } from "@/hooks/useAuth";
import { requestPasswordReset, resetPassword } from "@/services/authService";
import styles from "@/pages/Login/Login.module.css";

const requirements = "Use pelo menos 6 caracteres, com uma letra maiúscula, uma minúscula, um número e um símbolo.";
const invalidLink = "O link de redefinição é inválido ou expirou.";

function RecoveryPage({ title, description, children }: { title: string; description: string; children: ReactNode }) {
    return <main className={styles.page}>
        <div className={styles.container}>
            <header className={styles.header}>
                <div className={styles.brand}><BookOpen size={20} aria-hidden="true" /> RapidWiki</div>
                <div className={styles.introduction}>
                    <h1>{title}</h1>
                    <p>{description}</p>
                </div>
            </header>
            {children}
            <Link className={styles.recoveryLink} to="/login">Voltar ao login</Link>
        </div>
    </main>;
}

export function ForgotPassword() {
    const [email, setEmail] = useState("");
    const [working, setWorking] = useState(false);
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");

    async function submit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        if (working || message) return;
        setWorking(true);
        setError("");
        try {
            setMessage(await requestPasswordReset(email.trim()));
        } catch (problem) {
            setError(getOperationError(problem, "Não foi possível enviar a solicitação.", "Informe um e-mail válido.") ?? "");
        } finally {
            setWorking(false);
        }
    }

    return <RecoveryPage title="Recupere sua senha" description="Informe o e-mail cadastrado para solicitar um link de redefinição.">
        {message ? <p className={styles.recoveryNotice} role="status">{message}</p>
            : <form className={styles.form} onSubmit={submit} aria-busy={working}>
                <div className={styles.field}>
                    <label htmlFor="recovery-email">E-mail</label>
                    <input id="recovery-email" type="email" autoComplete="email" required maxLength={254}
                        value={email} onChange={event => setEmail(event.target.value)} disabled={working} />
                </div>
                {error && <p className={styles.error} role="alert">{error}</p>}
                <button className={styles.submitButton} type="submit" disabled={working}>
                    {working ? "Enviando…" : "Enviar link"}
                </button>
            </form>}
    </RecoveryPage>;
}

export function ResetPassword() {
    const location = useLocation();
    const navigate = useNavigate();
    const { refreshUser } = useAuth();
    const notify = useToast();
    const [link, setLink] = useState(() => {
        const data = new URLSearchParams(location.hash.slice(1));
        const email = data.get("email") ?? "";
        const token = data.get("token") ?? "";
        return email.length > 0 && email.length <= 254 && /^[A-Za-z0-9_-]{1,2048}$/.test(token)
            ? { email, token } : null;
    });
    const [password, setPassword] = useState("");
    const [confirmation, setConfirmation] = useState("");
    const [visible, setVisible] = useState(false);
    const [working, setWorking] = useState(false);
    const [error, setError] = useState("");

    useEffect(() => {
        // Keep recovery data only in this page's memory after reading the fragment.
        if (window.location.hash)
            window.history.replaceState(window.history.state, "", window.location.pathname + window.location.search);
    }, []);

    async function submit(event: FormEvent<HTMLFormElement>) {
        event.preventDefault();
        if (!link || working) return;
        setError("");
        if (password !== confirmation) {
            setError("As senhas não coincidem.");
            return;
        }
        if (password.length < 6 || !/[A-Z]/.test(password) || !/[a-z]/.test(password) ||
            !/[0-9]/.test(password) || !/[^a-zA-Z0-9]/.test(password)) {
            setError(requirements);
            return;
        }

        setWorking(true);
        try {
            await resetPassword(link.email, link.token, password);
            setPassword("");
            setConfirmation("");
            await refreshUser();
            notify({ type: "success", message: "Senha redefinida. Entre com a nova senha." });
            navigate("/login", { replace: true });
        } catch (problem) {
            const code = isAxiosError<{ code?: string }>(problem) ? problem.response?.data?.code : undefined;
            if (code === "invalid_reset_link") setLink(null);
            else setError(getOperationError(problem, "Não foi possível redefinir a senha.",
                code === "password_policy" ? requirements : invalidLink) ?? "");
        } finally {
            setWorking(false);
        }
    }

    return <RecoveryPage title="Redefina sua senha" description={link ? "Escolha uma nova senha para acessar a RapidWiki." : invalidLink}>
        <meta name="referrer" content="no-referrer" />
        {link && <form className={styles.form} onSubmit={submit} aria-busy={working}>
            <div className={styles.field}>
                <label htmlFor="reset-password">Nova senha</label>
                <div className={styles.passwordInput}>
                    <input id="reset-password" type={visible ? "text" : "password"} autoComplete="new-password"
                        aria-describedby="reset-requirements" required maxLength={256}
                        value={password} onChange={event => setPassword(event.target.value)} disabled={working} />
                    <button className={styles.passwordButton} type="button" aria-pressed={visible}
                        aria-label={visible ? "Ocultar senhas" : "Mostrar senhas"} disabled={working}
                        onClick={() => setVisible(current => !current)}>
                        {visible ? <EyeOff size={16} aria-hidden="true" /> : <Eye size={16} aria-hidden="true" />}
                    </button>
                </div>
                <small id="reset-requirements" className={styles.recoveryHint}>{requirements}</small>
            </div>
            <div className={styles.field}>
                <label htmlFor="reset-confirm">Confirme a nova senha</label>
                <input id="reset-confirm" type={visible ? "text" : "password"} autoComplete="new-password"
                    required maxLength={256} value={confirmation} onChange={event => setConfirmation(event.target.value)} disabled={working} />
            </div>
            {error && <p className={styles.error} role="alert">{error}</p>}
            <button className={styles.submitButton} type="submit" disabled={working}>
                {working ? "Redefinindo…" : "Redefinir senha"}
            </button>
        </form>}
        <Link className={styles.recoveryLink} to="/forgot-password">Solicitar um novo link</Link>
    </RecoveryPage>;
}
