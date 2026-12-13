
using GestorRefrigeracion.Datos.Repositorios;
using GestorRefrigeracion.Modelos;

namespace GestorRefrigeracion.Negocio.Servicios;

public class ClienteService
{
    private readonly ClienteRepository _repositorio;

    public ClienteService(ClienteRepository repositorio)
    {
        _repositorio = repositorio;
    }

    // Consultar todos los clientes
    public async Task<List<Cliente>> ObtenerTodos()
    {
        return await _repositorio.ObtenerTodos();
    }

    // Consultar cliente por ID
    public async Task<Cliente?> ObtenerPorId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser mayor que cero.");

        return await _repositorio.ObtenerPorId(id);
    }

    // Registrar cliente
    public async Task Registrar(Cliente cliente)
    {
        if (string.IsNullOrWhiteSpace(cliente.Nombre))
            throw new ArgumentException("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(cliente.Telefono))
            throw new ArgumentException("El teléfono es obligatorio.");

        if (string.IsNullOrWhiteSpace(cliente.Direccion))
            throw new ArgumentException("La dirección es obligatoria.");

        await _repositorio.Registrar(cliente);
    }

    // Actualizar cliente

public async Task Actualizar(Cliente cliente)
{
    if (cliente.Id <= 0)
        throw new ArgumentException("El ID no es válido.");

    if (string.IsNullOrWhiteSpace(cliente.Nombre))
        throw new ArgumentException("El nombre es obligatorio.");

    var existente = await _repositorio.ObtenerPorId(cliente.Id);

    if (existente == null)
        throw new KeyNotFoundException("El cliente no existe.");

    // Modificar la entidad que ya está siendo seguida
    existente.Nombre = cliente.Nombre;
    existente.Telefono = cliente.Telefono;
    existente.Correo = cliente.Correo;
    existente.Direccion = cliente.Direccion;

    await _repositorio.Actualizar(existente);
}

    // Eliminar cliente
    public async Task Eliminar(int id)
    {
        var cliente = await ObtenerPorId(id);

        if (cliente == null)
            throw new KeyNotFoundException("El cliente no existe.");

        await _repositorio.Eliminar(cliente);
    }
}
