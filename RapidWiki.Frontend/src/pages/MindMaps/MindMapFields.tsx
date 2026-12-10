import type { Department } from "@/types/Department";
import type { MindMapDetails } from "@/types/MindMap";
import styles from "./MindMaps.module.css";

export function MindMapFields({ value, departments, onChange }: {
    value: MindMapDetails;
    departments: Department[];
    onChange: (details: MindMapDetails) => void;
}) {
    return (
        <div className={styles.fields}>
            <label>Título
                <input name="titulo" required maxLength={200} value={value.titulo}
                    onChange={event => onChange({ ...value, titulo: event.target.value })} />
            </label>
            <label>Descrição
                <textarea name="descricao" rows={3} maxLength={2000} value={value.descricao}
                    onChange={event => onChange({ ...value, descricao: event.target.value })} />
            </label>
            <fieldset>
                <legend>Departamentos</legend>
                {departments.length ? (
                    <div className={styles.departmentList}>
                        {departments.map(department => {
                            const selected = value.departamentosIds.includes(department.id);
                            return <label key={department.id}>
                                <input type="checkbox" checked={selected}
                                    disabled={!selected && value.departamentosIds.length >= 32}
                                    onChange={() => onChange({
                                        ...value,
                                        departamentosIds: selected
                                            ? value.departamentosIds.filter(id => id !== department.id)
                                            : [...value.departamentosIds, department.id],
                                    })} />
                                {department.name}
                            </label>;
                        })}
                    </div>
                ) : <p>Nenhum departamento disponível.</p>}
            </fieldset>
        </div>
    );
}
