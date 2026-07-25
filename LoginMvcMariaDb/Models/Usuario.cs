namespace LoginMvcMariaDb.Models
{
    public class Usuario
    {
        public int ID_USUARIO { get; set; }

        public string USUARIO { get; set; } = "";

        public string EMAIL { get; set; } = "";

        public string PASSWORD_HASH { get; set; } = "";

        public string? NOMBRE { get; set; }

        public bool ACTIVO { get; set; }

        public DateTime FECHA_CREACION { get; set; }
    }
}