
import { useEffect, useState } from "react";
import { Plus, Search, Pencil, Trash2, X, Users } from "lucide-react";

import {
    obtenerClientes,
    registrarCliente,
    actualizarCliente,
    eliminarCliente
} from "../services/api";

export default function Clientes() {
    const [clientes, setClientes] = useState([]);
    const [busqueda, setBusqueda] = useState("");
    const [mostrarFormulario, setMostrarFormulario] = useState(false);
    const [editando, setEditando] = useState(null);
    const [cargando, setCargando] = useState(true);
    const [mensaje, setMensaje] = useState("");
    const [error, setError] = useState("");

    const formularioInicial = {
        nombre: "",
        telefono: "",
        correo: "",
        direccion: ""
    };

    const [formulario, setFormulario] = useState(formularioInicial);

    async function cargarClientes() {
        try {
            setCargando(true);
            const datos = await obtenerClientes();
            setClientes(datos);
            setError("");
        } catch (e) {
            setError(e.message);
        } finally {
            setCargando(false);
        }
    }

    useEffect(() => {
        cargarClientes();
    }, []);

    function cambiarCampo(e) {
        setFormulario({
            ...formulario,
            [e.target.name]: e.target.value
        });
    }

    function abrirNuevo() {
        setEditando(null);
        setFormulario(formularioInicial);
        setMostrarFormulario(true);
        setMensaje("");
    }

    function abrirEdicion(cliente) {
        setEditando(cliente.id);
        setFormulario({
            nombre: cliente.nombre,
            telefono: cliente.telefono,
            correo: cliente.correo,
            direccion: cliente.direccion
        });
        setMostrarFormulario(true);
        setMensaje("");
    }

    async function guardarCliente(e) {
        e.preventDefault();

        try {
            if (editando) {
                await actualizarCliente(editando, formulario);
                setMensaje("Cliente actualizado correctamente.");
            } else {
                await registrarCliente(formulario);
                setMensaje("Cliente registrado correctamente.");
            }

            setMostrarFormulario(false);
            setEditando(null);
            setFormulario(formularioInicial);
            await cargarClientes();
        } catch (e) {
            setError(e.message);
        }
    }

    async function borrarCliente(id) {
        if (!window.confirm("¿Seguro que deseas eliminar este cliente?")) return;

        try {
            await eliminarCliente(id);
            setMensaje("Cliente eliminado correctamente.");
            await cargarClientes();
        } catch (e) {
            setError(e.message);
        }
    }

    const clientesFiltrados = clientes.filter(cliente =>
        `${cliente.nombre} ${cliente.telefono} ${cliente.correo}`
            .toLowerCase()
            .includes(busqueda.toLowerCase())
    );

    return (
        <main className="dashboard">
            <div className="page-heading">
                <div>
                    <h1>Clientes</h1>
                    <p>Administra los clientes registrados en el sistema.</p>
                </div>

                <button className="primary-button" onClick={abrirNuevo}>
                    <Plus size={18} /> Nuevo cliente
                </button>
            </div>

            <section className="content-card">
                <div className="client-toolbar">
                    <div>
                        <h2>Listado de clientes</h2>
                        <p>{clientes.length} clientes registrados</p>
                    </div>

                    <div className="client-search">
                        <Search size={18} />
                        <input
                            placeholder="Buscar cliente..."
                            value={busqueda}
                            onChange={e => setBusqueda(e.target.value)}
                        />
                    </div>
                </div>

                {mensaje && <p className="success-message">{mensaje}</p>}
                {error && <p className="error-message">{error}</p>}

                {cargando ? (
                    <p>Cargando clientes...</p>
                ) : clientesFiltrados.length === 0 ? (
                    <div className="empty-state">
                        <Users size={38} />
                        <h3>No hay clientes para mostrar</h3>
                        <p>Registra un cliente o prueba otra búsqueda.</p>
                    </div>
                ) : (
                    <div className="table-container">
                        <table className="data-table">
                            <thead>
                                <tr>
                                    <th>ID</th>
                                    <th>Nombre</th>
                                    <th>Teléfono</th>
                                    <th>Correo</th>
                                    <th>Dirección</th>
                                    <th>Acciones</th>
                                </tr>
                            </thead>
                            <tbody>
                                {clientesFiltrados.map(cliente => (
                                    <tr key={cliente.id}>
                                        <td>#{cliente.id}</td>
                                        <td>{cliente.nombre}</td>
                                        <td>{cliente.telefono}</td>
                                        <td>{cliente.correo}</td>
                                        <td>{cliente.direccion}</td>
                                        <td>
                                            <div className="table-actions">
                                                <button
                                                    className="icon-button edit"
                                                    onClick={() => abrirEdicion(cliente)}
                                                    title="Editar"
                                                >
                                                    <Pencil size={17} />
                                                </button>

                                                <button
                                                    className="icon-button delete"
                                                    onClick={() => borrarCliente(cliente.id)}
                                                    title="Eliminar"
                                                >
                                                    <Trash2 size={17} />
                                                </button>
                                            </div>
                                        </td>
                                    </tr>
                                ))}
                            </tbody>
                        </table>
                    </div>
                )}
            </section>

            {mostrarFormulario && (
                <div className="modal-overlay">
                    <div className="modal">
                        <div className="modal-heading">
                            <h2>{editando ? "Editar cliente" : "Nuevo cliente"}</h2>
                            <button onClick={() => setMostrarFormulario(false)}>
                                <X />
                            </button>
                        </div>

                        <form onSubmit={guardarCliente}>
                            <label>Nombre</label>
                            <input name="nombre" value={formulario.nombre}
                                onChange={cambiarCampo} required />

                            <label>Teléfono</label>
                            <input name="telefono" value={formulario.telefono}
                                onChange={cambiarCampo} required />

                            <label>Correo electrónico</label>
                            <input name="correo" type="email" value={formulario.correo}
                                onChange={cambiarCampo} />

                            <label>Dirección</label>
                            <input name="direccion" value={formulario.direccion}
                                onChange={cambiarCampo} required />

                            <div className="modal-actions">
                                <button type="button" className="secondary-button"
                                    onClick={() => setMostrarFormulario(false)}>
                                    Cancelar
                                </button>

                                <button type="submit" className="primary-button">
                                    {editando ? "Guardar cambios" : "Registrar cliente"}
                                </button>
                            </div>
                        </form>
                    </div>
                </div>
            )}
        </main>
    );
}
