
using GestorRefrigeracion.Modelos;
using GestorRefrigeracion.Negocio.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestorRefrigeracion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiciosController : ControllerBase
{
    private readonly ServicioService _servicioService;

    public ServiciosController(ServicioService servicioService)
    {
        _servicioService = servicioService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var servicios = await _servicioService.ObtenerTodos();
        return Ok(servicios);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        try
        {
            var servicio = await _servicioService.ObtenerPorId(id);
            return Ok(servicio);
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

    [HttpPost]
    public async Task<IActionResult> Registrar([FromBody] Servicio servicio)
    {
        try
        {
            await _servicioService.Registrar(servicio);
            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = servicio.Id },
                servicio);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] Servicio datos)
    {
        try
        {
            await _servicioService.Actualizar(id, datos);
            return NoContent();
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

    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            await _servicioService.Eliminar(id);
            return NoContent();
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
