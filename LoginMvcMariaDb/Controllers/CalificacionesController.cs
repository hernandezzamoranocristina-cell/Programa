using LoginMvcMariaDb.Models;
using LoginMvcMariaDb.Services;
using Microsoft.AspNetCore.Mvc;

namespace LoginMvcMariaDb.Controllers;

[ApiController]
[Route("api/calculadora_unimex/[controller]")]
public class CalificacionesController : ControllerBase
{
    private readonly ICalificacionService _calificacionService;

    public CalificacionesController(
        ICalificacionService calificacionService)
    {
        _calificacionService = calificacionService;
    }

    [HttpGet("{idUsuario}")]
    public async Task<IActionResult> ObtenerCalificaciones(
        int idUsuario)
    {
        var resultado =
            await _calificacionService
                .ObtenerCalificacionesAsync(idUsuario);

        return Ok(resultado);
    }

    [HttpGet("{idUsuario}/{idMateria}")]
    public async Task<IActionResult> ObtenerPorMateria(
        int idUsuario,
        int idMateria)
    {
        var resultado =
            await _calificacionService
                .ObtenerPorMateriaAsync(
                    idUsuario,
                    idMateria);

        if (resultado == null)
            return NotFound();

        return Ok(resultado);
    }

    [HttpPost]
    public async Task<IActionResult> Insertar(
        [FromBody] Calificacion calificacion)
    {
        bool ok =
            await _calificacionService
                .InsertarCalificacionAsync(calificacion);

        if (!ok)
            return BadRequest();

        return Ok();
    }

    [HttpPut("{idCalificacion}")]
    public async Task<IActionResult> Actualizar(
        int idCalificacion,
        [FromBody] Calificacion calificacion)
    {
        bool ok =
            await _calificacionService
                .ActualizarCalificacionAsync(
                    idCalificacion,
                    calificacion);

        if (!ok)
            return BadRequest();

        return Ok();
    }

    [HttpDelete("{idCalificacion}")]
    public async Task<IActionResult> Eliminar(
        int idCalificacion)
    {
        bool ok =
            await _calificacionService
                .EliminarCalificacionAsync(
                    idCalificacion);

        if (!ok)
            return BadRequest();

        return Ok();
    }
}