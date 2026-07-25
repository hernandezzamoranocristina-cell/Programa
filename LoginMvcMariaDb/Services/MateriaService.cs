using Dapper;
using LoginMvcMariaDb.Data;
using LoginMvcMariaDb.Models;

namespace LoginMvcMariaDb.Services;

public class MateriaService : IMateriaService
{
    private readonly MariaDbConnectionFactory _connectionFactory;

    public MateriaService(
        MariaDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<Materia>> ObtenerMateriasAsync(
        int idUsuario)
    {
        using var connection =
            _connectionFactory.CreateConnection();

        const string sql = @"
            SELECT
                ID_MATERIA,
                ID_USUARIO,
                NombreMateria,
                Cuatrimestre
            FROM tbl_materias
            WHERE ID_USUARIO = @IdUsuario
            ORDER BY NombreMateria;";

        var materias = await connection.QueryAsync<Materia>(
            sql,
            new
            {
                IdUsuario = idUsuario
            });

        return materias.ToList();
    }

    public async Task<bool> InsertarMateriaAsync(
        Materia materia)
    {
        using var connection =
            _connectionFactory.CreateConnection();

        const string sql = @"
            INSERT INTO tbl_materias
            (
                ID_USUARIO,
                NombreMateria,
                Cuatrimestre
            )
            VALUES
            (
                @ID_USUARIO,
                @NombreMateria,
                @Cuatrimestre
            );";

        var filasAfectadas = await connection.ExecuteAsync(
            sql,
            new
            {
                materia.ID_USUARIO,
                materia.NombreMateria,
                materia.Cuatrimestre
            });

        return filasAfectadas > 0;
    }

    public async Task<bool> ActualizarMateriaAsync(
        int idMateria,
        Materia materia)
    {
        using var connection =
            _connectionFactory.CreateConnection();

        const string sql = @"
            UPDATE tbl_materias
            SET
                NombreMateria = @NombreMateria,
                Cuatrimestre = @Cuatrimestre
            WHERE ID_MATERIA = @ID_MATERIA;";

        var filasAfectadas = await connection.ExecuteAsync(
            sql,
            new
            {
                ID_MATERIA = idMateria,
                materia.NombreMateria,
                materia.Cuatrimestre
            });

        return filasAfectadas > 0;
    }

    public async Task<bool> EliminarMateriaAsync(
        int idMateria)
    {
        using var connection =
            _connectionFactory.CreateConnection();

        const string sql = @"
            DELETE FROM tbl_materias
            WHERE ID_MATERIA = @ID_MATERIA;";

        var filasAfectadas = await connection.ExecuteAsync(
            sql,
            new
            {
                ID_MATERIA = idMateria
            });

        return filasAfectadas > 0;
    }
}