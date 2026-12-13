
using GestorRefrigeracion.Datos.Contexto;
using GestorRefrigeracion.Modelos;
using Microsoft.EntityFrameworkCore;

namespace GestorRefrigeracion.Datos.Repositorios;

public class ServicioRepository
{
    private readonly AplicacionDbContext _contexto;

    public ServicioRepository(AplicacionDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<Servicio>> ObtenerTodos()
    {
        return await _contexto.Servicios.ToListAsync();
    }

    public async Task<Servicio?> ObtenerPorId(int id)
    {
        return await _contexto.Servicios.FindAsync(id);
    }

    public async Task Registrar(Servicio servicio)
    {
        _contexto.Servicios.Add(servicio);
        await _contexto.SaveChangesAsync();
    }

    public async Task Actualizar(Servicio servicio)
    {
        _contexto.Servicios.Update(servicio);
        await _contexto.SaveChangesAsync();
    }

    public async Task Eliminar(Servicio servicio)
    {
        _contexto.Servicios.Remove(servicio);
        await _contexto.SaveChangesAsync();
    }
}
