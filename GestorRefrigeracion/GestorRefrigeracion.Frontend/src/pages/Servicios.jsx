
import { useEffect, useState } from "react";
import { Plus, Search, Pencil, Trash2, ClipboardList } from "lucide-react";

import {
    obtenerServicios,
    registrarServicio,
    actualizarServicio,
    eliminarServicio,
    obtenerEquipos,
    obtenerTecnicos
} from "../services/api";

const inicial = {
    equipoId: "",
    tecnicoId: "",
    diagnostico: "",
    descripcion: "",
    costo: 0,
    estado: "Pendiente"
};

export default function Servicios() {
    const [servicios, setServicios] = useState([]);
    const [equipos, setEquipos] = useState([]);
    const [tecnicos, setTecnicos] = useState([]);
    const [formulario, setFormulario] = useState(inicial);
    const [editando, setEditando] = useState(null);
    const [mostrar, setMostrar] = useState(false);
    const [busqueda, setBusqueda] = useState("");
    const [mensaje, setMensaje] = useState("");
    const [error, setError] = useState("");

    async function cargar() {
        try {
            const [s, e, t] = await Promise.all([
                obtenerServicios(),
                obtenerEquipos(),
                obtenerTecnicos()
            ]);

            setServicios(s);
            setEquipos(e);
            setTecnicos(t);
            setError("");
        } catch (e) {
            setError(e.message);
        }
    }

    useEffect(() => {
        cargar();
    }, []);

    function cambiar(e) {
        setFormulario({
            ...formulario,
            [e.target.name]: e.target.value
        });
    }

    function nuevo() {
        setFormulario(inicial);
        setEditando(null);
        setMostrar(true);
    }

    function editar(s) {
        setFormulario({
            equipoId: String(s.equipoId),
            tecnicoId: String(s.tecnicoId),
            diagnostico: s.diagnostico,
            descripcion: s.descripcion,
            costo: s.costo,
            estado: s.estado
        });

        setEditando(s.id);
        setMostrar(true);
    }

    async function guardar(e) {
        e.preventDefault();

        const datos = {
            ...formulario,
            equipoId: Number(formulario.equipoId),
            tecnicoId: Number(formulario.tecnicoId),
            costo: Number(formulario.costo)
        };

        try {
            if (editando) {
                await actualizarServicio(editando, datos);
                setMensaje("Servicio actualizado correctamente.");
            } else {
                await registrarServicio(datos);
                setMensaje("Servicio registrado correctamente.");
            }

            setMostrar(false);
            await cargar();
        } catch (e) {
            setError(e.message);
        }
    }

    async function eliminar(id) {
        if (!confirm("¿Deseas eliminar este servicio?")) return;

        try {
            await eliminarServicio(id);
            setMensaje("Servicio eliminado correctamente.");
            await cargar();
        } catch (e) {
            setError(e.message);
        }
    }

    const filtrados = servicios.filter(s =>
        `${s.diagnostico} ${s.descripcion} ${s.estado}`
            .toLowerCase().includes(busqueda.toLowerCase())
    );

    function nombreEquipo(id) {
        const equipo = equipos.find(e => e.id === id);
        return equipo ? `${equipo.marca} ${equipo.modelo}` : `Equipo #${id}`;
    }

    function nombreTecnico(id) {
        const tecnico = tecnicos.find(t => t.id === id);
        return tecnico ? tecnico.nombre : `Técnico #${id}`;
    }

    return (
        <main className="dashboard">
            <div className="page-heading">
                <div>
                    <h1>Servicios</h1>
                    <p>Administra las reparaciones y trabajos técnicos.</p>
                </div>

                <button className="primary-button" onClick={nuevo}>
                    <Plus size={18}/> Nuevo servicio
                </button>
            </div>

            <section className="content-card">
                <div className="client-toolbar">
                    <div>
                        <h2>Listado de servicios</h2>
                        <p>{servicios.length} servicios registrados</p>
                    </div>

                    <div className="client-search">
                        <Search size={18}/>
                        <input
                            placeholder="Buscar servicio..."
                            value={busqueda}
                            onChange={e => setBusqueda(e.target.value)}
                        />
                    </div>
                </div>

                {mensaje && <p className="success-message">{mensaje}</p>}
                {error && <p className="error-message">{error}</p>}

                <div className="table-container">
                    <table className="data-table">
                        <thead>
                            <tr>
                                <th>ID</th>
                                <th>Equipo</th>
                                <th>Técnico</th>
                                <th>Diagnóstico</th>
                                <th>Costo</th>
                                <th>Estado</th>
                                <th>Acciones</th>
                            </tr>
                        </thead>

                        <tbody>
                            {filtrados.map(s => (
                                <tr key={s.id}>
                                    <td>#{s.id}</td>
                                    <td>{nombreEquipo(s.equipoId)}</td>
                                    <td>{nombreTecnico(s.tecnicoId)}</td>
                                    <td>{s.diagnostico}</td>
                                    <td>RD$ {Number(s.costo).toLocaleString("es-DO")}</td>
                                    <td>{s.estado}</td>
                                    <td>
                                        <div className="table-actions">
                                            <button className="icon-button edit"
                                                onClick={() => editar(s)}>
                                                <Pencil size={17}/>
                                            </button>
                                            <button className="icon-button delete"
                                                onClick={() => eliminar(s.id)}>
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
                            <ClipboardList size={35}/>
                            <h3>No hay servicios para mostrar</h3>
                        </div>
                    )}
                </div>
            </section>

            {mostrar && (
                <div className="modal-overlay">
                    <div className="modal">
                        <div className="modal-heading">
                            <h2>{editando ? "Editar servicio" : "Nuevo servicio"}</h2>
                            <button onClick={() => setMostrar(false)}>✕</button>
                        </div>

                        <form onSubmit={guardar}>
                            <label>Equipo</label>
                            <select name="equipoId" value={formulario.equipoId}
                                onChange={cambiar} required>
                                <option value="">Seleccionar equipo</option>
                                {equipos.map(e => (
                                    <option key={e.id} value={e.id}>
                                        {e.marca} {e.modelo} - {e.tipo}
                                    </option>
                                ))}
                            </select>

                            <label>Técnico responsable</label>
                            <select name="tecnicoId" value={formulario.tecnicoId}
                                onChange={cambiar} required>
                                <option value="">Seleccionar técnico</option>
                                {tecnicos.map(t => (
                                    <option key={t.id} value={t.id}>
                                        {t.nombre}
                                    </option>
                                ))}
                            </select>

                            <label>Diagnóstico</label>
                            <input name="diagnostico"
                                value={formulario.diagnostico}
                                onChange={cambiar} required/>

                            <label>Descripción del trabajo</label>
                            <input name="descripcion"
                                value={formulario.descripcion}
                                onChange={cambiar} required/>

                            <label>Costo (RD$)</label>
                            <input name="costo" type="number" min="0" step="0.01"
                                value={formulario.costo}
                                onChange={cambiar} required/>

                            <label>Estado</label>
                            <select name="estado" value={formulario.estado}
                                onChange={cambiar}>
                                <option value="Pendiente">Pendiente</option>
                                <option value="En proceso">En proceso</option>
                                <option value="Finalizado">Finalizado</option>
                            </select>

                            <div className="modal-actions">
                                <button type="button" className="secondary-button"
                                    onClick={() => setMostrar(false)}>
                                    Cancelar
                                </button>
                                <button type="submit" className="primary-button">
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
