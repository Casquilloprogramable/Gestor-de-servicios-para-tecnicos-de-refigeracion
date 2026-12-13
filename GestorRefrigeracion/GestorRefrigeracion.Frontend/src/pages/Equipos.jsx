
import { useEffect, useState } from "react";
import { Plus, Search, Pencil, Trash2, Refrigerator } from "lucide-react";

import {
    obtenerEquipos,
    registrarEquipo,
    actualizarEquipo,
    eliminarEquipo,
    obtenerClientes
} from "../services/api";

const inicial = {
    marca: "",
    modelo: "",
    tipo: "",
    numeroSerie: "",
    clienteId: ""
};

export default function Equipos() {
    const [equipos, setEquipos] = useState([]);
    const [clientes, setClientes] = useState([]);
    const [formulario, setFormulario] = useState(inicial);
    const [editando, setEditando] = useState(null);
    const [mostrar, setMostrar] = useState(false);
    const [busqueda, setBusqueda] = useState("");
    const [mensaje, setMensaje] = useState("");
    const [error, setError] = useState("");

    async function cargar() {
        try {
            const [datos, listaClientes] = await Promise.all([
                obtenerEquipos(),
                obtenerClientes()
            ]);
            setEquipos(datos);
            setClientes(listaClientes);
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

    function editar(equipo) {
        setFormulario({
            marca: equipo.marca,
            modelo: equipo.modelo,
            tipo: equipo.tipo,
            numeroSerie: equipo.numeroSerie,
            clienteId: String(equipo.clienteId)
        });
        setEditando(equipo.id);
        setMostrar(true);
    }

    async function guardar(e) {
        e.preventDefault();

        const datos = {
            ...formulario,
            clienteId: Number(formulario.clienteId)
        };

        try {
            if (editando) {
                await actualizarEquipo(editando, datos);
                setMensaje("Equipo actualizado correctamente.");
            } else {
                await registrarEquipo(datos);
                setMensaje("Equipo registrado correctamente.");
            }

            setMostrar(false);
            await cargar();
        } catch (e) {
            setError(e.message);
        }
    }

    async function eliminar(id) {
        if (!confirm("¿Deseas eliminar este equipo?")) return;

        try {
            await eliminarEquipo(id);
            setMensaje("Equipo eliminado correctamente.");
            await cargar();
        } catch (e) {
            setError(e.message);
        }
    }

    const filtrados = equipos.filter(e =>
        `${e.marca} ${e.modelo} ${e.tipo} ${e.numeroSerie}`
            .toLowerCase().includes(busqueda.toLowerCase())
    );

    function nombreCliente(id) {
        const cliente = clientes.find(c => c.id === id);
        return cliente ? cliente.nombre : `Cliente #${id}`;
    }

    return (
        <main className="dashboard">
            <div className="page-heading">
                <div>
                    <h1>Equipos</h1>
                    <p>Administra los equipos de tus clientes.</p>
                </div>
                <button className="primary-button" onClick={nuevo}>
                    <Plus size={18}/> Nuevo equipo
                </button>
            </div>

            <section className="content-card">
                <div className="client-toolbar">
                    <div>
                        <h2>Listado de equipos</h2>
                        <p>{equipos.length} equipos registrados</p>
                    </div>

                    <div className="client-search">
                        <Search size={18}/>
                        <input placeholder="Buscar equipo..."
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
                                <th>Marca</th>
                                <th>Modelo</th>
                                <th>Tipo</th>
                                <th>Número de serie</th>
                                <th>Cliente</th>
                                <th>Acciones</th>
                            </tr>
                        </thead>
                        <tbody>
                            {filtrados.map(e => (
                                <tr key={e.id}>
                                    <td>#{e.id}</td>
                                    <td>{e.marca}</td>
                                    <td>{e.modelo}</td>
                                    <td>{e.tipo}</td>
                                    <td>{e.numeroSerie}</td>
                                    <td>{nombreCliente(e.clienteId)}</td>
                                    <td>
                                        <div className="table-actions">
                                            <button className="icon-button edit"
                                                onClick={() => editar(e)}>
                                                <Pencil size={17}/>
                                            </button>
                                            <button className="icon-button delete"
                                                onClick={() => eliminar(e.id)}>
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
                            <Refrigerator size={35}/>
                            <h3>No hay equipos para mostrar</h3>
                        </div>
                    )}
                </div>
            </section>

            {mostrar && (
                <div className="modal-overlay">
                    <div className="modal">
                        <div className="modal-heading">
                            <h2>{editando ? "Editar equipo" : "Nuevo equipo"}</h2>
                            <button onClick={() => setMostrar(false)}>✕</button>
                        </div>

                        <form onSubmit={guardar}>
                            <label>Marca</label>
                            <input name="marca" value={formulario.marca}
                                onChange={cambiar} required/>

                            <label>Modelo</label>
                            <input name="modelo" value={formulario.modelo}
                                onChange={cambiar} required/>

                            <label>Tipo de equipo</label>
                            <input name="tipo" value={formulario.tipo}
                                onChange={cambiar} required/>

                            <label>Número de serie</label>
                            <input name="numeroSerie"
                                value={formulario.numeroSerie}
                                onChange={cambiar} required/>

                            <label>Cliente propietario</label>
                            <select name="clienteId"
                                value={formulario.clienteId}
                                onChange={cambiar} required>
                                <option value="">Seleccionar cliente</option>
                                {clientes.map(c => (
                                    <option key={c.id} value={c.id}>
                                        {c.nombre}
                                    </option>
                                ))}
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
