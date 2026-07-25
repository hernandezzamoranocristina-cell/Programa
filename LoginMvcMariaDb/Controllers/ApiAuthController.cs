using LoginMvcMariaDb.Services;
using LoginMvcMariaDb.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace LoginMvcMariaDb.Controllers;

[ApiController]
[Route("api/calculadora_unimex/auth")]
public class ApiAuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public ApiAuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.UsuarioOEmail) ||
            string.IsNullOrWhiteSpace(model.Password))
        {
            return BadRequest(new
            {
                exito = false,
                mensaje = "Ingresa tu usuario o correo y contraseña."
            });
        }

        var resultado =
            await _authService.ValidarLoginAsync(
                model.UsuarioOEmail,
                model.Password
            );

        if (!resultado.Exito)
        {
            return Unauthorized(resultado);
        }

        return Ok(resultado);
    }
}