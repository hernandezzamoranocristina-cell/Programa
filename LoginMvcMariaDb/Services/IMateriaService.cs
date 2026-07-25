using LoginMvcMariaDb.Models;

namespace LoginMvcMariaDb.Services;

public interface IMateriaService
{
    Task<List<Materia>> ObtenerMateriasAsync(int idUsuario);

    Task<bool> InsertarMateriaAsync(Materia materia);

    Task<bool> ActualizarMateriaAsync(
        int idMateria,
        Materia materia);

    Task<bool> EliminarMateriaAsync(int idMateria);
}