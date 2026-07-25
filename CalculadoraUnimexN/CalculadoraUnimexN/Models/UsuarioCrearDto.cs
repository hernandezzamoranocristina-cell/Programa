namespace CalculadoraUnimexN.Models;

public class UsuarioCrearDto
{
    public string Usuario { get; set; } = "";

    public string Email { get; set; } = "";

    public string Password { get; set; } = "";

    public string Nombre { get; set; } = "";

    public string ApellidoPaterno { get; set; } = "";

    public string? ApellidoMaterno { get; set; }

    public string Carrera { get; set; } = "";

    public byte CuatrimestreActual { get; set; }
}