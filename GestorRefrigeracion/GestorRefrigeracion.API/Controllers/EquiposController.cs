
using Microsoft.AspNetCore.Mvc;
using GestorRefrigeracion.Modelos;
using GestorRefrigeracion.Negocio.Servicios;

namespace GestorRefrigeracion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EquiposController : ControllerBase
{
    private readonly EquipoService _servicio;

    public EquiposController(EquipoService servicio)
    {
        _servicio = servicio;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        return Ok(await _servicio.ObtenerTodos());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        try
        {
            var equipo = await _servicio.ObtenerPorId(id);

            if (equipo == null)
                return NotFound(new { mensaje = "Equipo no encontrado." });

            return Ok(equipo);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Registrar(Equipo equipo)
    {
        try
        {
            await _servicio.Registrar(equipo);

            return Ok(new { mensaje = "Equipo registrado correctamente." });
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

    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, Equipo equipo)
    {
        if (id != equipo.Id)
            return BadRequest(new { mensaje = "El ID no coincide." });

        try
        {
            await _servicio.Actualizar(equipo);

            return Ok(new { mensaje = "Equipo actualizado correctamente." });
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
            await _servicio.Eliminar(id);

            return Ok(new { mensaje = "Equipo eliminado correctamente." });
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
