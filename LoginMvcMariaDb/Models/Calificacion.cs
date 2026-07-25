namespace LoginMvcMariaDb.Models
{
    public class Calificacion
    {
        public int ID_CALIFICACION { get; set; }

        public int ID_USUARIO { get; set; }

        public int ID_MATERIA { get; set; }

        public decimal PARCIAL_1 { get; set; }

        public decimal PARCIAL_2 { get; set; }

        public byte ACIERTOS_EXAMEN { get; set; }

        public decimal CALIFICACION_FINAL { get; set; }

        public DateTime FECHA_REGISTRO { get; set; }
    }
}