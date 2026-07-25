namespace CalculadoraUnimexN.Models;

public class LoginRequest
{
    public string UsuarioOEmail { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}