using Dapper;
using LoginMvcMariaDb.Data;
using LoginMvcMariaDb.DTOs;

namespace LoginMvcMariaDb.Services;

public class UsuarioService : IUsuarioService
{
    private readonly MariaDbConnectionFactory _connection;

    public UsuarioService(
        MariaDbConnectionFactory connection)
    {
        _connection = connection;
    }

    public Task<List<UsuarioRespuestaDto>> ObtenerTodos()
    {
        throw new NotImplementedException();
    }

    public async Task<UsuarioRespuestaDto?> ObtenerPorId(int id)
    {
        using var connection =
            _connection.CreateConnection();

        const string sql = @"
            SELECT
                ID_USUARIO AS IdUsuario,
                USUARIO AS Usuario,
                EMAIL AS Email,
                NOMBRE AS Nombre,
                APELLIDO_PATERNO AS ApellidoPaterno,
                APELLIDO_MATERNO AS ApellidoMaterno,
                CARRERA AS Carrera,
                CUATRIMESTRE_ACTUAL AS CuatrimestreActual,
                ACTIVO AS Activo,
                FECHA_CREACION AS FechaCreacion
            FROM tbl_usuarios
            WHERE ID_USUARIO = @Id;";

        return await connection
            .QuerySingleOrDefaultAsync<UsuarioRespuestaDto>(
                sql,
                new
                {
                    Id = id
                });
    }

    public async Task<UsuarioRespuestaDto> Crear(
        UsuarioCrearDto dto)
    {
        using var connection =
            _connection.CreateConnection();

        const string sql = @"
            INSERT INTO tbl_usuarios
            (
                USUARIO,
                EMAIL,
                PASSWORD_HASH,
                NOMBRE,
                APELLIDO_PATERNO,
                APELLIDO_MATERNO,
                CARRERA,
                CUATRIMESTRE_ACTUAL,
                ACTIVO,
                FECHA_CREACION
            )
            VALUES
            (
                @Usuario,
                @Email,
                SHA2(@Password, 256),
                @Nombre,
                @ApellidoPaterno,
                @ApellidoMaterno,
                @Carrera,
                @CuatrimestreActual,
                1,
                NOW()
            );

            SELECT
                ID_USUARIO AS IdUsuario,
                USUARIO AS Usuario,
                EMAIL AS Email,
                NOMBRE AS Nombre,
                APELLIDO_PATERNO AS ApellidoPaterno,
                APELLIDO_MATERNO AS ApellidoMaterno,
                CARRERA AS Carrera,
                CUATRIMESTRE_ACTUAL AS CuatrimestreActual,
                ACTIVO AS Activo,
                FECHA_CREACION AS FechaCreacion
            FROM tbl_usuarios
            WHERE ID_USUARIO = LAST_INSERT_ID();";

        var usuarioCreado =
            await connection.QuerySingleAsync<UsuarioRespuestaDto>(
                sql,
                dto);

        return usuarioCreado;
    }

    public Task<bool> Actualizar(
        int id,
        UsuarioActualizarDto dto)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Eliminar(int id)
    {
        throw new NotImplementedException();
    }
}