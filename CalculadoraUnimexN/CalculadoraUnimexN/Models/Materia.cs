namespace CalculadoraUnimexN.Models;

public class Materia
{
    public int ID_MATERIA { get; set; }

    public int ID_USUARIO { get; set; }

    public string NombreMateria { get; set; } = string.Empty;

    public byte Cuatrimestre { get; set; }

    public bool TieneCalificacion { get; set; }

    public bool SinCalificacion => !TieneCalificacion;

    public decimal CalificacionFinal { get; set; }

    public string TextoCalificacion =>
        $"Calificación final: {CalificacionFinal:F2}";

    public string EstadoCalificacion =>
        CalificacionFinal >= 6
            ? "✅ APROBADA"
            : "❌ NO APROBADA";
}