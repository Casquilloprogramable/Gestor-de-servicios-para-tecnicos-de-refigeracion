
const API_URL = "http://localhost:5018/api";

async function solicitar(endpoint, opciones = {}) {
    const respuesta = await fetch(`${API_URL}${endpoint}`, {
        headers: {
            "Content-Type": "application/json"
        },
        ...opciones
    });

    if (!respuesta.ok) {
        const error = await respuesta.json().catch(() => null);
        throw new Error(error?.mensaje || "Ocurrió un error en la solicitud.");
    }

    if (respuesta.status === 204) return null;

    return respuesta.json();
}

export const obtenerClientes = () =>
    solicitar("/Clientes");

export const registrarCliente = (cliente) =>
    solicitar("/Clientes", {
        method: "POST",
        body: JSON.stringify(cliente)
    });

export const actualizarCliente = (id, cliente) =>
    solicitar(`/Clientes/${id}`, {
        method: "PUT",
        body: JSON.stringify(cliente)
    });

export const eliminarCliente = (id) =>
    solicitar(`/Clientes/${id}`, {
        method: "DELETE"
    });


export const obtenerTecnicos = () =>
    solicitar("/Tecnicos");

export const registrarTecnico = (tecnico) =>
    solicitar("/Tecnicos", {
        method: "POST",
        body: JSON.stringify(tecnico)
    });

export const actualizarTecnico = (id, tecnico) =>
    solicitar(`/Tecnicos/${id}`, {
        method: "PUT",
        body: JSON.stringify(tecnico)
    });

export const eliminarTecnico = (id) =>
    solicitar(`/Tecnicos/${id}`, {
        method: "DELETE"
    });


export const obtenerEquipos = () =>
    solicitar("/Equipos");

export const registrarEquipo = (equipo) =>
    solicitar("/Equipos", {
        method: "POST",
        body: JSON.stringify(equipo)
    });

export const actualizarEquipo = (id, equipo) =>
    solicitar(`/Equipos/${id}`, {
        method: "PUT",
        body: JSON.stringify(equipo)
    });

export const eliminarEquipo = (id) =>
    solicitar(`/Equipos/${id}`, {
        method: "DELETE"
    });
export const obtenerServicios = () =>
    solicitar("/Servicios");

export const registrarServicio = (servicio) =>
    solicitar("/Servicios", {
        method: "POST",
        body: JSON.stringify(servicio)
    });

export const actualizarServicio = (id, servicio) =>
    solicitar(`/Servicios/${id}`, {
        method: "PUT",
        body: JSON.stringify(servicio)
    });

export const eliminarServicio = (id) =>
    solicitar(`/Servicios/${id}`, {
        method: "DELETE"
    });
export const obtenerVisitas = () =>
    solicitar("/Visitas");

export const registrarVisita = (visita) =>
    solicitar("/Visitas", {
        method: "POST",
        body: JSON.stringify(visita)
    });

export const actualizarVisita = (id, visita) =>
    solicitar(`/Visitas/${id}`, {
        method: "PUT",
        body: JSON.stringify(visita)
    });

export const eliminarVisita = (id) =>
    solicitar(`/Visitas/${id}`, {
        method: "DELETE"
    });