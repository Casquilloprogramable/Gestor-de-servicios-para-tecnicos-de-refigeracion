
using Microsoft.EntityFrameworkCore;
using GestorRefrigeracion.Datos.Contexto;
using GestorRefrigeracion.Modelos;

namespace GestorRefrigeracion.Datos.Repositorios;

public class EquipoRepository
{
    private readonly AplicacionDbContext _contexto;

    public EquipoRepository(AplicacionDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<Equipo>> ObtenerTodos()
    {
        return await _contexto.Equipos.ToListAsync();
    }

    public async Task<Equipo?> ObtenerPorId(int id)
    {
        return await _contexto.Equipos.FindAsync(id);
    }

    public async Task Registrar(Equipo equipo)
    {
        await _contexto.Equipos.AddAsync(equipo);
        await _contexto.SaveChangesAsync();
    }

    public async Task Actualizar(Equipo equipo)
    {
        _contexto.Equipos.Update(equipo);
        await _contexto.SaveChangesAsync();
    }

    public async Task Eliminar(Equipo equipo)
    {
        _contexto.Equipos.Remove(equipo);
        await _contexto.SaveChangesAsync();
    }
}
