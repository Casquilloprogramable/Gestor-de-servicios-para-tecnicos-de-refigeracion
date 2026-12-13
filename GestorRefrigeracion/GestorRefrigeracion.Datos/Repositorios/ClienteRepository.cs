
using Microsoft.EntityFrameworkCore;
using GestorRefrigeracion.Datos.Contexto;
using GestorRefrigeracion.Modelos;

namespace GestorRefrigeracion.Datos.Repositorios;

public class ClienteRepository
{
    private readonly AplicacionDbContext _contexto;

    public ClienteRepository(AplicacionDbContext contexto)
    {
        _contexto = contexto;
    }

    // Obtener todos los clientes
    public async Task<List<Cliente>> ObtenerTodos()
    {
        return await _contexto.Clientes.ToListAsync();
    }

    // Obtener un cliente por ID
    public async Task<Cliente?> ObtenerPorId(int id)
    {
        return await _contexto.Clientes.FindAsync(id);
    }

    // Registrar cliente
    public async Task Registrar(Cliente cliente)
    {
        await _contexto.Clientes.AddAsync(cliente);
        await _contexto.SaveChangesAsync();
    }

    // Actualizar cliente
    public async Task Actualizar(Cliente cliente)
    {
        _contexto.Clientes.Update(cliente);
        await _contexto.SaveChangesAsync();
    }

    // Eliminar cliente
    public async Task Eliminar(Cliente cliente)
    {
        _contexto.Clientes.Remove(cliente);
        await _contexto.SaveChangesAsync();
    }
}
