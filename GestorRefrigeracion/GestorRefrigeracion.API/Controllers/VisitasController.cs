
using GestorRefrigeracion.Modelos;
using GestorRefrigeracion.Negocio.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace GestorRefrigeracion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisitasController : ControllerBase
{
    private readonly VisitaService _visitaService;

    public VisitasController(VisitaService visitaService)
    {
        _visitaService = visitaService;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var visitas = await _visitaService.ObtenerTodos();
        return Ok(visitas);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        try
        {
            var visita = await _visitaService.ObtenerPorId(id);
            return Ok(visita);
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

    [HttpGet("servicio/{servicioId}")]
    public async Task<IActionResult> ObtenerPorServicio(int servicioId)
    {
        try
        {
            var visitas = await _visitaService.ObtenerPorServicio(servicioId);
            return Ok(visitas);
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
    public async Task<IActionResult> Registrar([FromBody] Visita visita)
    {
        try
        {
            await _visitaService.Registrar(visita);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = visita.Id },
                visita);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, [FromBody] Visita datos)
    {
        try
        {
            await _visitaService.Actualizar(id, datos);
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
            await _visitaService.Eliminar(id);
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
