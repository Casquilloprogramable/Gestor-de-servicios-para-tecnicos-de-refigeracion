
using Microsoft.AspNetCore.Mvc;
using GestorRefrigeracion.Modelos;
using GestorRefrigeracion.Negocio.Servicios;

namespace GestorRefrigeracion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesController : ControllerBase
{
    private readonly ClienteService _servicio;

    public ClientesController(ClienteService servicio)
    {
        _servicio = servicio;
    }

    // GET: api/clientes
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var clientes = await _servicio.ObtenerTodos();
        return Ok(clientes);
    }

    // GET: api/clientes/5
    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var cliente = await _servicio.ObtenerPorId(id);

        if (cliente == null)
            return NotFound(new { mensaje = "Cliente no encontrado." });

        return Ok(cliente);
    }

    // POST: api/clientes
    [HttpPost]
    public async Task<IActionResult> Registrar(Cliente cliente)
    {
        try
        {
            await _servicio.Registrar(cliente);
            return Ok(new { mensaje = "Cliente registrado correctamente." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // PUT: api/clientes/5
    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, Cliente cliente)
    {
        if (id != cliente.Id)
            return BadRequest(new { mensaje = "El ID no coincide." });

        try
        {
            await _servicio.Actualizar(cliente);
            return Ok(new { mensaje = "Cliente actualizado correctamente." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }

    // DELETE: api/clientes/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            await _servicio.Eliminar(id);
            return Ok(new { mensaje = "Cliente eliminado correctamente." });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensaje = ex.Message });
        }
    }
}
