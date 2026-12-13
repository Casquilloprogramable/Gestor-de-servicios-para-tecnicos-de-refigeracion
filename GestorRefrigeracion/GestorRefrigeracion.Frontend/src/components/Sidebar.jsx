
import {
    LayoutDashboard,
    Users,
    Wrench,
    Refrigerator,
    ClipboardList,
    CalendarDays
} from "lucide-react";

const opciones = [
    { nombre: "Inicio", icono: LayoutDashboard },
    { nombre: "Clientes", icono: Users },
    { nombre: "Técnicos", icono: Wrench },
    { nombre: "Equipos", icono: Refrigerator },
    { nombre: "Servicios", icono: ClipboardList },
    { nombre: "Visitas", icono: CalendarDays }
];

export default function Sidebar({ pagina, cambiarPagina }) {
    return (
        <aside className="sidebar">
            <div className="sidebar-brand">
                <div className="brand-icon">GR</div>
                <div>
                    <h2>Gestor</h2>
                    <span>Refrigeración</span>
                </div>
            </div>

            <span className="menu-label">MENÚ PRINCIPAL</span>

            <nav>
                {opciones.map((opcion, index) => {
                    const Icono = opcion.icono;

                    return (
                        <button
                            key={opcion.nombre}
                            onClick={() => cambiarPagina(opcion.nombre)}
                            className={`menu-item ${pagina === opcion.nombre ? "active" : ""}`}
                        >
                            <Icono size={19} />
                            <span>{opcion.nombre}</span>
                        </button>
                    );
                })}
            </nav>

            <div className="sidebar-footer">
                Sistema de gestión
                <span>Versión 1.0</span>
            </div>
        </aside>
    );
}
