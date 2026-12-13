

using GestorRefrigeracion.Datos.Repositorios;
using GestorRefrigeracion.Modelos;

namespace GestorRefrigeracion.Negocio.Servicios;

public class VisitaService
{
    private readonly VisitaRepository _visitaRepository;
    private readonly ServicioRepository _servicioRepository;

    public VisitaService(
        VisitaRepository visitaRepository,
        ServicioRepository servicioRepository)
    {
        _visitaRepository = visitaRepository;
        _servicioRepository = servicioRepository;
    }

    public async Task<List<Visita>> ObtenerTodos()
    {
        return await _visitaRepository.ObtenerTodos();
    }

    public async Task<Visita> ObtenerPorId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser válido.");

        var visita = await _visitaRepository.ObtenerPorId(id);

        if (visita == null)
            throw new KeyNotFoundException("La visita no existe.");

        return visita;
    }

    public async Task<List<Visita>> ObtenerPorServicio(int servicioId)
    {
        if (servicioId <= 0)
            throw new ArgumentException("El ID del servicio no es válido.");

        var servicio = await _servicioRepository.ObtenerPorId(servicioId);

        if (servicio == null)
            throw new KeyNotFoundException("El servicio no existe.");

        return await _visitaRepository.ObtenerPorServicio(servicioId);
    }

    public async Task Registrar(Visita visita)
    {
        ValidarVisita(visita);

        var servicio = await _servicioRepository.ObtenerPorId(visita.ServicioId);

        if (servicio == null)
            throw new ArgumentException("El servicio indicado no existe.");

        await _visitaRepository.Registrar(visita);
    }

    public async Task Actualizar(int id, Visita datos)
    {
        ValidarVisita(datos);

        var visitaExistente = await ObtenerPorId(id);

        var servicio = await _servicioRepository.ObtenerPorId(datos.ServicioId);

        if (servicio == null)
            throw new ArgumentException("El servicio indicado no existe.");

        visitaExistente.ServicioId = datos.ServicioId;
        visitaExistente.Fecha = datos.Fecha;
        visitaExistente.Observaciones = datos.Observaciones;
        visitaExistente.Resultado = datos.Resultado;

        await _visitaRepository.Actualizar(visitaExistente);
    }

    public async Task Eliminar(int id)
    {
        var visita = await ObtenerPorId(id);
        await _visitaRepository.Eliminar(visita);
    }

    private void ValidarVisita(Visita visita)
    {
        if (visita == null)
            throw new ArgumentException("Los datos de la visita son obligatorios.");

        if (visita.ServicioId <= 0)
            throw new ArgumentException("Debe indicar un servicio válido.");

        if (visita.Fecha == default)
            throw new ArgumentException("Debe indicar una fecha válida.");

        if (string.IsNullOrWhiteSpace(visita.Observaciones))
            throw new ArgumentException("Las observaciones son obligatorias.");

        if (string.IsNullOrWhiteSpace(visita.Resultado))
            throw new ArgumentException("El resultado es obligatorio.");
    }
}
