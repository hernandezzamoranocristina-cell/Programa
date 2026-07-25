namespace LoginMvcMariaDb.Models;

public class Materia
{
    public int ID_MATERIA { get; set; }

    public int ID_USUARIO { get; set; }

    public string NombreMateria { get; set; } = "";

    public byte Cuatrimestre { get; set; }
}