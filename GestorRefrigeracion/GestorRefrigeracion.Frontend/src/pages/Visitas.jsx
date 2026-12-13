
import { useEffect, useState } from "react";
import { Plus, Search, Pencil, Trash2, CalendarDays } from "lucide-react";

import {
    obtenerVisitas,
    registrarVisita,
    actualizarVisita,
    eliminarVisita,
    obtenerServicios
} from "../services/api";

const inicial = {
    servicioId: "",
    fecha: "",
    observaciones: "",
    resultado: ""
};

export default function Visitas() {
    const [visitas, setVisitas] = useState([]);
    const [servicios, setServicios] = useState([]);
    const [formulario, setFormulario] = useState(inicial);
    const [editando, setEditando] = useState(null);
    const [mostrar, setMostrar] = useState(false);
    const [busqueda, setBusqueda] = useState("");
    const [mensaje, setMensaje] = useState("");
    const [error, setError] = useState("");

    async function cargar() {
        try {
            const [v, s] = await Promise.all([
                obtenerVisitas(),
                obtenerServicios()
            ]);

            setVisitas(v);
            setServicios(s);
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

    function editar(v) {
        setFormulario({
            servicioId: String(v.servicioId),
            fecha: v.fecha ? v.fecha.slice(0, 16) : "",
            observaciones: v.observaciones,
            resultado: v.resultado
        });

        setEditando(v.id);
        setMostrar(true);
    }

    async function guardar(e) {
        e.preventDefault();

        const datos = {
            ...formulario,
            servicioId: Number(formulario.servicioId),
            fecha: new Date(formulario.fecha).toISOString()
        };

        try {
            if (editando) {
                await actualizarVisita(editando, datos);
                setMensaje("Visita actualizada correctamente.");
            } else {
                await registrarVisita(datos);
                setMensaje("Visita registrada correctamente.");
            }

            setMostrar(false);
            await cargar();
        } catch (e) {
            setError(e.message);
        }
    }

    async function eliminar(id) {
        if (!confirm("¿Deseas eliminar esta visita?")) return;

        try {
            await eliminarVisita(id);
            setMensaje("Visita eliminada correctamente.");
            await cargar();
        } catch (e) {
            setError(e.message);
        }
    }

    function servicioInfo(id) {
        const servicio = servicios.find(s => s.id === id);
        return servicio
            ? `${servicio.diagnostico} (#${servicio.id})`
            : `Servicio #${id}`;
    }

    const filtradas = visitas.filter(v =>
        `${v.observaciones} ${v.resultado}`
            .toLowerCase().includes(busqueda.toLowerCase())
    );

    return (
        <main className="dashboard">
            <div className="page-heading">
                <div>
                    <h1>Visitas</h1>
                    <p>Controla las visitas realizadas a los servicios.</p>
                </div>

                <button className="primary-button" onClick={nuevo}>
                    <Plus size={18}/> Nueva visita
                </button>
            </div>

            <section className="content-card">
                <div className="client-toolbar">
                    <div>
                        <h2>Historial de visitas</h2>
                        <p>{visitas.length} visitas registradas</p>
                    </div>

                    <div className="client-search">
                        <Search size={18}/>
                        <input
                            placeholder="Buscar visita..."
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
                                <th>Servicio</th>
                                <th>Fecha</th>
                                <th>Observaciones</th>
                                <th>Resultado</th>
                                <th>Acciones</th>
                            </tr>
                        </thead>

                        <tbody>
                            {filtradas.map(v => (
                                <tr key={v.id}>
                                    <td>#{v.id}</td>
                                    <td>{servicioInfo(v.servicioId)}</td>
                                    <td>
                                        {new Date(v.fecha).toLocaleString("es-DO")}
                                    </td>
                                    <td>{v.observaciones}</td>
                                    <td>{v.resultado}</td>
                                    <td>
                                        <div className="table-actions">
                                            <button className="icon-button edit"
                                                onClick={() => editar(v)}>
                                                <Pencil size={17}/>
                                            </button>

                                            <button className="icon-button delete"
                                                onClick={() => eliminar(v.id)}>
                                                <Trash2 size={17}/>
                                            </button>
                                        </div>
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>

                    {filtradas.length === 0 && (
                        <div className="empty-state">
                            <CalendarDays size={35}/>
                            <h3>No hay visitas para mostrar</h3>
                        </div>
                    )}
                </div>
            </section>

            {mostrar && (
                <div className="modal-overlay">
                    <div className="modal">
                        <div className="modal-heading">
                            <h2>{editando ? "Editar visita" : "Nueva visita"}</h2>
                            <button onClick={() => setMostrar(false)}>✕</button>
                        </div>

                        <form onSubmit={guardar}>
                            <label>Servicio relacionado</label>
                            <select name="servicioId"
                                value={formulario.servicioId}
                                onChange={cambiar} required>
                                <option value="">Seleccionar servicio</option>
                                {servicios.map(s => (
                                    <option key={s.id} value={s.id}>
                                        #{s.id} - {s.diagnostico}
                                    </option>
                                ))}
                            </select>

                            <label>Fecha de visita</label>
                            <input type="datetime-local" name="fecha"
                                value={formulario.fecha}
                                onChange={cambiar} required/>

                            <label>Observaciones</label>
                            <textarea name="observaciones"
                                value={formulario.observaciones}
                                onChange={cambiar} required/>

                            <label>Resultado</label>
                            <textarea name="resultado"
                                value={formulario.resultado}
                                onChange={cambiar} required/>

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
