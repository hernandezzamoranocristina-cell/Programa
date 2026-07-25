using Dapper;
using LoginMvcMariaDb.Data;
using LoginMvcMariaDb.Models;

namespace LoginMvcMariaDb.Services;

public class CalificacionService : ICalificacionService
{
    private readonly MariaDbConnectionFactory _connectionFactory;

    public CalificacionService(
        MariaDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<Calificacion>>
        ObtenerCalificacionesAsync(int idUsuario)
    {
        const string sql = """
            SELECT
                ID_CALIFICACION,
                ID_USUARIO,
                ID_MATERIA,
                PARCIAL_1,
                PARCIAL_2,
                ACIERTOS_EXAMEN,
                CALIFICACION_FINAL,
                FECHA_REGISTRO
            FROM tbl_calificaciones
            WHERE ID_USUARIO = @ID_USUARIO
            ORDER BY FECHA_REGISTRO DESC;
            """;

        using var connection =
            _connectionFactory.CreateConnection();

        var resultado =
            await connection.QueryAsync<Calificacion>(
                sql,
                new
                {
                    ID_USUARIO = idUsuario
                });

        return resultado.ToList();
    }

    public async Task<Calificacion?>
        ObtenerPorMateriaAsync(
            int idUsuario,
            int idMateria)
    {
        const string sql = """
            SELECT
                ID_CALIFICACION,
                ID_USUARIO,
                ID_MATERIA,
                PARCIAL_1,
                PARCIAL_2,
                ACIERTOS_EXAMEN,
                CALIFICACION_FINAL,
                FECHA_REGISTRO
            FROM tbl_calificaciones
            WHERE ID_USUARIO = @ID_USUARIO
              AND ID_MATERIA = @ID_MATERIA
            LIMIT 1;
            """;

        using var connection =
            _connectionFactory.CreateConnection();

        return await connection
            .QueryFirstOrDefaultAsync<Calificacion>(
                sql,
                new
                {
                    ID_USUARIO = idUsuario,
                    ID_MATERIA = idMateria
                });
    }

    public async Task<bool>
        InsertarCalificacionAsync(
            Calificacion calificacion)
    {
        const string sql = """
            INSERT INTO tbl_calificaciones
            (
                ID_USUARIO,
                ID_MATERIA,
                PARCIAL_1,
                PARCIAL_2,
                ACIERTOS_EXAMEN,
                CALIFICACION_FINAL
            )
            VALUES
            (
                @ID_USUARIO,
                @ID_MATERIA,
                @PARCIAL_1,
                @PARCIAL_2,
                @ACIERTOS_EXAMEN,
                @CALIFICACION_FINAL
            );
            """;

        using var connection =
            _connectionFactory.CreateConnection();

        int filas =
            await connection.ExecuteAsync(
                sql,
                calificacion);

        return filas > 0;
    }

    public async Task<bool>
        ActualizarCalificacionAsync(
            int idCalificacion,
            Calificacion calificacion)
    {
        const string sql = """
            UPDATE tbl_calificaciones
            SET
                PARCIAL_1 = @PARCIAL_1,
                PARCIAL_2 = @PARCIAL_2,
                ACIERTOS_EXAMEN = @ACIERTOS_EXAMEN,
                CALIFICACION_FINAL = @CALIFICACION_FINAL
            WHERE ID_CALIFICACION = @ID_CALIFICACION;
            """;

        using var connection =
            _connectionFactory.CreateConnection();

        int filas =
            await connection.ExecuteAsync(
                sql,
                new
                {
                    ID_CALIFICACION = idCalificacion,
                    calificacion.PARCIAL_1,
                    calificacion.PARCIAL_2,
                    calificacion.ACIERTOS_EXAMEN,
                    calificacion.CALIFICACION_FINAL
                });

        return filas > 0;
    }

    public async Task<bool>
        EliminarCalificacionAsync(
            int idCalificacion)
    {
        const string sql = """
            DELETE FROM tbl_calificaciones
            WHERE ID_CALIFICACION =
                @ID_CALIFICACION;
            """;

        using var connection =
            _connectionFactory.CreateConnection();

        int filas =
            await connection.ExecuteAsync(
                sql,
                new
                {
                    ID_CALIFICACION =
                        idCalificacion
                });

        return filas > 0;
    }
}