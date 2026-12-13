
using Microsoft.AspNetCore.Mvc;
using GestorRefrigeracion.Modelos;
using GestorRefrigeracion.Negocio.Servicios;

namespace GestorRefrigeracion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TecnicosController : ControllerBase
{
    private readonly TecnicoService _servicio;

    public TecnicosController(TecnicoService servicio)
    {
        _servicio = servicio;
    }

    // GET: api/tecnicos
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var tecnicos = await _servicio.ObtenerTodos();
        return Ok(tecnicos);
    }

    // GET: api/tecnicos/1
    [HttpGet("{id}")]
    public async Task<IActionResult> ObtenerPorId(int id)
    {
        var tecnico = await _servicio.ObtenerPorId(id);

        if (tecnico == null)
            return NotFound(new { mensaje = "Técnico no encontrado." });

        return Ok(tecnico);
    }

    // POST: api/tecnicos
    [HttpPost]
    public async Task<IActionResult> Registrar(Tecnico tecnico)
    {
        try
        {
            await _servicio.Registrar(tecnico);

            return Ok(new
            {
                mensaje = "Técnico registrado correctamente."
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    // PUT: api/tecnicos/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Actualizar(int id, Tecnico tecnico)
    {
        if (id != tecnico.Id)
            return BadRequest(new { mensaje = "El ID no coincide." });

        try
        {
            await _servicio.Actualizar(tecnico);

            return Ok(new
            {
                mensaje = "Técnico actualizado correctamente."
            });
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

    // DELETE: api/tecnicos/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        try
        {
            await _servicio.Eliminar(id);

            return Ok(new
            {
                mensaje = "Técnico eliminado correctamente."
            });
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
