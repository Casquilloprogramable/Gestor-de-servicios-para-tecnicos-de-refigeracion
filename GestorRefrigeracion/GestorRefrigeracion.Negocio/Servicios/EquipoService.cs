
using GestorRefrigeracion.Datos.Repositorios;
using GestorRefrigeracion.Modelos;

namespace GestorRefrigeracion.Negocio.Servicios;

public class EquipoService
{
    private readonly EquipoRepository _repositorio;
    private readonly ClienteRepository _clienteRepositorio;

    public EquipoService(
        EquipoRepository repositorio,
        ClienteRepository clienteRepositorio)
    {
        _repositorio = repositorio;
        _clienteRepositorio = clienteRepositorio;
    }

    public async Task<List<Equipo>> ObtenerTodos()
    {
        return await _repositorio.ObtenerTodos();
    }

    public async Task<Equipo?> ObtenerPorId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("ID no válido.");

        return await _repositorio.ObtenerPorId(id);
    }

    public async Task Registrar(Equipo equipo)
    {
        ValidarEquipo(equipo);

        var cliente = await _clienteRepositorio.ObtenerPorId(equipo.ClienteId);

        if (cliente == null)
            throw new KeyNotFoundException("El cliente no existe.");

        await _repositorio.Registrar(equipo);
    }

    public async Task Actualizar(Equipo equipo)
    {
        if (equipo.Id <= 0)
            throw new ArgumentException("ID no válido.");

        ValidarEquipo(equipo);

        var existente = await _repositorio.ObtenerPorId(equipo.Id);

        if (existente == null)
            throw new KeyNotFoundException("Equipo no encontrado.");

        var cliente = await _clienteRepositorio.ObtenerPorId(equipo.ClienteId);

        if (cliente == null)
            throw new KeyNotFoundException("El cliente no existe.");

        existente.Marca = equipo.Marca;
        existente.Modelo = equipo.Modelo;
        existente.Tipo = equipo.Tipo;
        existente.NumeroSerie = equipo.NumeroSerie;
        existente.ClienteId = equipo.ClienteId;

        await _repositorio.Actualizar(existente);
    }

    public async Task Eliminar(int id)
    {
        var equipo = await ObtenerPorId(id);

        if (equipo == null)
            throw new KeyNotFoundException("Equipo no encontrado.");

        await _repositorio.Eliminar(equipo);
    }

    private void ValidarEquipo(Equipo equipo)
    {
        if (string.IsNullOrWhiteSpace(equipo.Marca))
            throw new ArgumentException("La marca es obligatoria.");

        if (string.IsNullOrWhiteSpace(equipo.Modelo))
            throw new ArgumentException("El modelo es obligatorio.");

        if (string.IsNullOrWhiteSpace(equipo.Tipo))
            throw new ArgumentException("El tipo de equipo es obligatorio.");

        if (string.IsNullOrWhiteSpace(equipo.NumeroSerie))
            throw new ArgumentException("El número de serie es obligatorio.");

        if (equipo.ClienteId <= 0)
            throw new ArgumentException("Debe seleccionar un cliente.");
    }
}
