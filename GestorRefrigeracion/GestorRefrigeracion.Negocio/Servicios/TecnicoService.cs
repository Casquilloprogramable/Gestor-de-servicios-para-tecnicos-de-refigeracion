
using GestorRefrigeracion.Datos.Repositorios;
using GestorRefrigeracion.Modelos;

namespace GestorRefrigeracion.Negocio.Servicios;

public class TecnicoService
{
    private readonly TecnicoRepository _repositorio;

    public TecnicoService(TecnicoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<Tecnico>> ObtenerTodos()
    {
        return await _repositorio.ObtenerTodos();
    }

    public async Task<Tecnico?> ObtenerPorId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("ID no válido.");

        return await _repositorio.ObtenerPorId(id);
    }

    public async Task Registrar(Tecnico tecnico)
    {
        if (string.IsNullOrWhiteSpace(tecnico.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(tecnico.Telefono))
            throw new ArgumentException("El teléfono es obligatorio.");

        if (string.IsNullOrWhiteSpace(tecnico.Especialidad))
            throw new ArgumentException("La especialidad es obligatoria.");

        await _repositorio.Registrar(tecnico);
    }

    public async Task Actualizar(Tecnico tecnico)
    {
        if (tecnico.Id <= 0)
            throw new ArgumentException("ID no válido.");

        var existente = await _repositorio.ObtenerPorId(tecnico.Id);

        if (existente == null)
            throw new KeyNotFoundException("Técnico no encontrado.");

        existente.Nombre = tecnico.Nombre;
        existente.Telefono = tecnico.Telefono;
        existente.Correo = tecnico.Correo;
        existente.Especialidad = tecnico.Especialidad;
        existente.Disponible = tecnico.Disponible;

        await _repositorio.Actualizar(existente);
    }

    public async Task Eliminar(int id)
    {
        var tecnico = await ObtenerPorId(id);

        if (tecnico == null)
            throw new KeyNotFoundException("Técnico no encontrado.");

        await _repositorio.Eliminar(tecnico);
    }
}
