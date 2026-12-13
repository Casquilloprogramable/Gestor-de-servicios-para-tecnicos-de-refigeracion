
using Microsoft.EntityFrameworkCore;
using GestorRefrigeracion.Datos.Contexto;
using GestorRefrigeracion.Modelos;

namespace GestorRefrigeracion.Datos.Repositorios;

public class TecnicoRepository
{
    private readonly AplicacionDbContext _contexto;

    public TecnicoRepository(AplicacionDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<List<Tecnico>> ObtenerTodos()
    {
        return await _contexto.Tecnicos.ToListAsync();
    }

    public async Task<Tecnico?> ObtenerPorId(int id)
    {
        return await _contexto.Tecnicos.FindAsync(id);
    }

    public async Task Registrar(Tecnico tecnico)
    {
        await _contexto.Tecnicos.AddAsync(tecnico);
        await _contexto.SaveChangesAsync();
    }

    public async Task Actualizar(Tecnico tecnico)
    {
        _contexto.Tecnicos.Update(tecnico);
        await _contexto.SaveChangesAsync();
    }

    public async Task Eliminar(Tecnico tecnico)
    {
        _contexto.Tecnicos.Remove(tecnico);
        await _contexto.SaveChangesAsync();
    }
}
