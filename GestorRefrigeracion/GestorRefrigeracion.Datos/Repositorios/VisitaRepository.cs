
using GestorRefrigeracion.Datos.Contexto;
using GestorRefrigeracion.Modelos;
using Microsoft.EntityFrameworkCore;

namespace GestorRefrigeracion.Datos.Repositorios;

public class VisitaRepository
{
    private readonly AplicacionDbContext _contexto;

    public VisitaRepository(AplicacionDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<Visita>> ObtenerTodos()
    {
        return await _contexto.Visitas.ToListAsync();
    }

    public async Task<Visita?> ObtenerPorId(int id)
    {
        return await _contexto.Visitas.FindAsync(id);
    }

    public async Task<List<Visita>> ObtenerPorServicio(int servicioId)
    {
        return await _contexto.Visitas
            .Where(v => v.ServicioId == servicioId)
            .ToListAsync();
    }

    public async Task Registrar(Visita visita)
    {
        _contexto.Visitas.Add(visita);
        await _contexto.SaveChangesAsync();
    }

    public async Task Actualizar(Visita visita)
    {
        _contexto.Visitas.Update(visita);
        await _contexto.SaveChangesAsync();
    }

    public async Task Eliminar(Visita visita)
    {
        _contexto.Visitas.Remove(visita);
        await _contexto.SaveChangesAsync();
    }
}
