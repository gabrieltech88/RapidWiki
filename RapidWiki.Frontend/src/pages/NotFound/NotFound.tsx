import { ArrowLeft } from "lucide-react";
import { Link } from "react-router";
import styles from "./NotFound.module.css";

export function NotFound() {
    return (
        <main className={styles.page}>
            <section className={styles.card} aria-labelledby="not-found-title">
                <div className={styles.brand}><img src="/favicon.png" width={28} height={28} alt="" /> RapidWiki</div>
                <h1 id="not-found-title">Página não encontrada</h1>
                <p>O endereço pode ter mudado ou estar incorreto.</p>
                <Link to="/"><ArrowLeft size={17} aria-hidden="true" /> Voltar ao início</Link>
            </section>
        </main>
    );
}
