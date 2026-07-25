using LoginMvcMariaDb.DTOs;

namespace LoginMvcMariaDb.Services;

public interface IUsuarioService
{
    Task<List<UsuarioRespuestaDto>> ObtenerTodos();

    Task<UsuarioRespuestaDto?> ObtenerPorId(int id);

    Task<UsuarioRespuestaDto> Crear(UsuarioCrearDto dto);

    Task<bool> Actualizar(
        int id,
        UsuarioActualizarDto dto);

    Task<bool> Eliminar(int id);
}