namespace LoginMvcMariaDb.Models
{
    public class CaptchaResponse
    {
        public string Pregunta { get; set; } = string.Empty;

        public List<CaptchaImage> Imagenes { get; set; } = new();
    }
}