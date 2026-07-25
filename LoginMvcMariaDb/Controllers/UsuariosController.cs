using LoginMvcMariaDb.DTOs;
using LoginMvcMariaDb.Services;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace LoginMvcMariaDb.Controllers;

[ApiController]
[Route("api/calculadora_unimex/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(
        IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    [HttpPost]
    public async Task<IActionResult> Registrar(
        [FromBody] UsuarioCrearDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var usuarioCreado =
                await _usuarioService.Crear(dto);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new
                {
                    id = usuarioCreado.IdUsuario
                },
                usuarioCreado
            );
        }
        catch (MySqlException ex)
            when (ex.Number == 1062)
        {
            return Conflict(new
            {
                mensaje =
                    "El usuario o el correo ya está registrado."
            });
        }
        catch (Exception)
        {
            return StatusCode(
                StatusCodes.Status500InternalServerError,
                new
                {
                    mensaje =
                        "No se pudo registrar al alumno."
                }
            );
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObtenerPorId(
        int id)
    {
        var usuario =
            await _usuarioService.ObtenerPorId(id);

        if (usuario == null)
        {
            return NotFound(new
            {
                mensaje = "Alumno no encontrado."
            });
        }

        return Ok(usuario);
    }
}