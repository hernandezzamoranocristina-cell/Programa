using LoginMvcMariaDb.Models;

namespace LoginMvcMariaDb.Services;

public interface ICalificacionService
{
    Task<List<Calificacion>> ObtenerCalificacionesAsync(int idUsuario);

    Task<Calificacion?> ObtenerPorMateriaAsync(
        int idUsuario,
        int idMateria);

    Task<bool> InsertarCalificacionAsync(
        Calificacion calificacion);

    Task<bool> ActualizarCalificacionAsync(
        int idCalificacion,
        Calificacion calificacion);

    Task<bool> EliminarCalificacionAsync(
        int idCalificacion);
}