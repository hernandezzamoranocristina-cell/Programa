namespace LoginMvcMariaDb.Models
{
    public class CaptchaImage
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Url { get; set; } = string.Empty;

        public bool Correcta { get; set; }
    }
}