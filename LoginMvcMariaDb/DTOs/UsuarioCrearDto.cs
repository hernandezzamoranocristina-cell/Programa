using System.ComponentModel.DataAnnotations;

namespace LoginMvcMariaDb.DTOs;

public class UsuarioCrearDto
{
    [Required]
    public string Usuario { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";

    [Required]
    public string Nombre { get; set; } = "";

    [Required]
    public string ApellidoPaterno { get; set; } = "";

    public string? ApellidoMaterno { get; set; }

    [Required]
    public string Carrera { get; set; } = "";

    [Range(1, 20)]
    public byte CuatrimestreActual { get; set; }
}