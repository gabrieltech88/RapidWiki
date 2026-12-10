import { Files, FileText, Network } from "lucide-react";
import { Link } from "react-router";
import styles from "./DepartmentSections.module.css";

export function DepartmentSections({ departmentId, active }: {
    departmentId: string;
    active: "procedures" | "mind-maps" | "arquivos";
}) {
    const path = `/departments/${encodeURIComponent(departmentId)}`;
    return (
        <nav className={styles.links} aria-label="Documentação do departamento">
            <Link to={`${path}/procedures`} aria-current={active === "procedures" ? "page" : undefined}
                data-current={active === "procedures"}><FileText size={16} /> Procedimentos</Link>
            <Link to={`${path}/mind-maps`} aria-current={active === "mind-maps" ? "page" : undefined} data-current={active === "mind-maps"}><Network size={16} /> Mapas mentais</Link>
            <Link to={`${path}/arquivos`} aria-current={active === "arquivos" ? "page" : undefined} data-current={active === "arquivos"}><Files size={16} /> Arquivos</Link>
        </nav>
    );
}

export function DraftSections({ active }: { active: "procedures" | "mind-maps" }) {
    return (
        <nav className={styles.links} aria-label="Tipos de rascunho">
            <Link to="/drafts" aria-current={active === "procedures" ? "page" : undefined} data-current={active === "procedures"}>Procedimentos</Link>
            <Link to="/drafts/mind-maps" aria-current={active === "mind-maps" ? "page" : undefined} data-current={active === "mind-maps"}>Mapas mentais</Link>
        </nav>
    );
}
