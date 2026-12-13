
using GestorRefrigeracion.Datos.Repositorios;
using GestorRefrigeracion.Modelos;

namespace GestorRefrigeracion.Negocio.Servicios;

public class ServicioService
{
    private readonly ServicioRepository _servicioRepository;
    private readonly EquipoRepository _equipoRepository;
    private readonly TecnicoRepository _tecnicoRepository;

    public ServicioService(
        ServicioRepository servicioRepository,
        EquipoRepository equipoRepository,
        TecnicoRepository tecnicoRepository)
    {
        _servicioRepository = servicioRepository;
        _equipoRepository = equipoRepository;
        _tecnicoRepository = tecnicoRepository;
    }

    public async Task<List<Servicio>> ObtenerTodos()
    {
        return await _servicioRepository.ObtenerTodos();
    }

    public async Task<Servicio> ObtenerPorId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("El ID debe ser válido.");

        var servicio = await _servicioRepository.ObtenerPorId(id);

        if (servicio == null)
            throw new KeyNotFoundException("El servicio no existe.");

        return servicio;
    }

    public async Task Registrar(Servicio servicio)
    {
        ValidarServicio(servicio);

        var equipo = await _equipoRepository.ObtenerPorId(servicio.EquipoId);
        if (equipo == null)
            throw new ArgumentException("El equipo indicado no existe.");

        var tecnico = await _tecnicoRepository.ObtenerPorId(servicio.TecnicoId);
        if (tecnico == null)
            throw new ArgumentException("El técnico indicado no existe.");

        servicio.Estado = "Pendiente";
        servicio.Fecha = DateTime.Now;

        await _servicioRepository.Registrar(servicio);
    }

    public async Task Actualizar(int id, Servicio datos)
    {
        ValidarServicio(datos);

        var servicioExistente = await ObtenerPorId(id);

        var equipo = await _equipoRepository.ObtenerPorId(datos.EquipoId);
        if (equipo == null)
            throw new ArgumentException("El equipo indicado no existe.");

        var tecnico = await _tecnicoRepository.ObtenerPorId(datos.TecnicoId);
        if (tecnico == null)
            throw new ArgumentException("El técnico indicado no existe.");

        servicioExistente.EquipoId = datos.EquipoId;
        servicioExistente.TecnicoId = datos.TecnicoId;
        servicioExistente.Diagnostico = datos.Diagnostico;
        servicioExistente.Descripcion = datos.Descripcion;
        servicioExistente.Costo = datos.Costo;
        servicioExistente.Estado = datos.Estado;

        await _servicioRepository.Actualizar(servicioExistente);
    }

    public async Task Eliminar(int id)
    {
        var servicio = await ObtenerPorId(id);
        await _servicioRepository.Eliminar(servicio);
    }

    private void ValidarServicio(Servicio servicio)
    {
        if (servicio == null)
            throw new ArgumentException("Los datos del servicio son obligatorios.");

        if (servicio.EquipoId <= 0)
            throw new ArgumentException("Debe indicar un equipo válido.");

        if (servicio.TecnicoId <= 0)
            throw new ArgumentException("Debe indicar un técnico válido.");

        if (string.IsNullOrWhiteSpace(servicio.Diagnostico))
            throw new ArgumentException("El diagnóstico es obligatorio.");

        if (string.IsNullOrWhiteSpace(servicio.Descripcion))
            throw new ArgumentException("La descripción es obligatoria.");

        if (servicio.Costo < 0)
            throw new ArgumentException("El costo no puede ser negativo.");

        string[] estadosValidos = { "Pendiente", "En proceso", "Finalizado" };

        if (!estadosValidos.Contains(servicio.Estado))
            throw new ArgumentException(
                "El estado debe ser Pendiente, En proceso o Finalizado.");
    }
}
