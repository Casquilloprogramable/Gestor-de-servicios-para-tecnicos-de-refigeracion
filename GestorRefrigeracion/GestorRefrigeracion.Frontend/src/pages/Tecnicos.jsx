
import { useEffect, useState } from "react";
import { Plus, Search, Pencil, Trash2, Users } from "lucide-react";
import {
    obtenerTecnicos,
    registrarTecnico,
    actualizarTecnico,
    eliminarTecnico
} from "../services/api";

const inicial = {
    nombre: "",
    telefono: "",
    correo: "",
    especialidad: "",
    disponible: true
};

export default function Tecnicos() {
    const [tecnicos, setTecnicos] = useState([]);
    const [formulario, setFormulario] = useState(inicial);
    const [editando, setEditando] = useState(null);
    const [mostrar, setMostrar] = useState(false);
    const [busqueda, setBusqueda] = useState("");
    const [mensaje, setMensaje] = useState("");
    const [error, setError] = useState("");

    async function cargar() {
        try {
            setTecnicos(await obtenerTecnicos());
            setError("");
        } catch (e) {
            setError(e.message);
        }
    }

    useEffect(() => {
        cargar();
    }, []);

    function cambiar(e) {
        const { name, value, type, checked } = e.target;
        setFormulario({
            ...formulario,
            [name]: type === "checkbox" ? checked : value
        });
    }

    function nuevo() {
        setFormulario(inicial);
        setEditando(null);
        setMostrar(true);
    }

    function editar(t) {
        setFormulario({
            nombre: t.nombre,
            telefono: t.telefono,
            correo: t.correo || "",
            especialidad: t.especialidad,
            disponible: t.disponible
        });
        setEditando(t.id);
        setMostrar(true);
    }

    async function guardar(e) {
        e.preventDefault();
        try {
            if (editando) {
                await actualizarTecnico(editando, formulario);
                setMensaje("Técnico actualizado correctamente.");
            } else {
                await registrarTecnico(formulario);
                setMensaje("Técnico registrado correctamente.");
            }
            setMostrar(false);
            await cargar();
        } catch (e) {
            setError(e.message);
        }
    }

    async function eliminar(id) {
        if (!confirm("¿Eliminar este técnico?")) return;
        try {
            await eliminarTecnico(id);
            setMensaje("Técnico eliminado.");
            await cargar();
        } catch (e) {
            setError(e.message);
        }
    }

    const filtrados = tecnicos.filter(t =>
        `${t.nombre} ${t.especialidad} ${t.telefono}`
            .toLowerCase().includes(busqueda.toLowerCase())
    );

    return (
        <main className="dashboard">
            <div className="page-heading">
                <div>
                    <h1>Técnicos</h1>
                    <p>Administra el personal técnico.</p>
                </div>
                <button className="primary-button" onClick={nuevo}>
                    <Plus size={18}/> Nuevo técnico
                </button>
            </div>

            <section className="content-card">
                <div className="client-toolbar">
                    <div>
                        <h2>Listado de técnicos</h2>
                        <p>{tecnicos.length} técnicos registrados</p>
                    </div>
                    <div className="client-search">
                        <Search size={18}/>
                        <input placeholder="Buscar técnico..."
                            value={busqueda}
                            onChange={e => setBusqueda(e.target.value)}/>
                    </div>
                </div>

                {mensaje && <p className="success-message">{mensaje}</p>}
                {error && <p className="error-message">{error}</p>}

                <div className="table-container">
                    <table className="data-table">
                        <thead>
                            <tr>
                                <th>ID</th>
                                <th>Nombre</th>
                                <th>Teléfono</th>
                                <th>Correo</th>
                                <th>Especialidad</th>
                                <th>Disponibilidad</th>
                                <th>Acciones</th>
                            </tr>
                        </thead>
                        <tbody>
                            {filtrados.map(t => (
                                <tr key={t.id}>
                                    <td>#{t.id}</td>
                                    <td>{t.nombre}</td>
                                    <td>{t.telefono}</td>
                                    <td>{t.correo}</td>
                                    <td>{t.especialidad}</td>
                                    <td>{t.disponible ? "Disponible" : "Ocupado"}</td>
                                    <td>
                                        <div className="table-actions">
                                            <button className="icon-button edit"
                                                onClick={() => editar(t)}>
                                                <Pencil size={17}/>
                                            </button>
                                            <button className="icon-button delete"
                                                onClick={() => eliminar(t.id)}>
                                                <Trash2 size={17}/>
                                            </button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                    {filtrados.length === 0 && (
                        <div className="empty-state">
                            <Users size={35}/>
                            <h3>No hay técnicos para mostrar</h3>
                        </div>
                    )}
                </div>
            </section>

            {mostrar && (
                <div className="modal-overlay">
                    <div className="modal">
                        <div className="modal-heading">
                            <h2>{editando ? "Editar técnico" : "Nuevo técnico"}</h2>
                            <button onClick={() => setMostrar(false)}>✕</button>
                        </div>

                        <form onSubmit={guardar}>
                            <label>Nombre</label>
                            <input name="nombre" value={formulario.nombre}
                                onChange={cambiar} required/>

                            <label>Teléfono</label>
                            <input name="telefono" value={formulario.telefono}
                                onChange={cambiar} required/>

                            <label>Correo</label>
                            <input name="correo" type="email"
                                value={formulario.correo} onChange={cambiar}/>

                            <label>Especialidad</label>
                            <input name="especialidad"
                                value={formulario.especialidad}
                                onChange={cambiar} required/>

                            <label>
                                <input type="checkbox" name="disponible"
                                    checked={formulario.disponible}
                                    onChange={cambiar}/>
                                {" "}Disponible
                            </label>

                            <div className="modal-actions">
                                <button type="button" className="secondary-button"
                                    onClick={() => setMostrar(false)}>
                                    Cancelar
                                </button>
                                <button className="primary-button" type="submit">
                                    Guardar
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            )}
        </main>
    );
}
