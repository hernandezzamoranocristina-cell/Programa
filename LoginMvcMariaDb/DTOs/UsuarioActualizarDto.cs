using System.ComponentModel.DataAnnotations;

namespace LoginMvcMariaDb.DTOs;

public class UsuarioActualizarDto
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    public string Usuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    public string Email { get; set; } = string.Empty;

    public string? Nombre { get; set; }

    public bool Activo { get; set; } = true;
}