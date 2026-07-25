using LoginMvcMariaDb.Models;
using Microsoft.AspNetCore.Mvc;

namespace LoginMvcMariaDb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CaptchaController : ControllerBase
    {

        [HttpGet]
        public IActionResult Get()
        {

            var animales = new List<CaptchaImage>
            {
                new CaptchaImage
                {
                    Id = 1,
                    Nombre = "Caballo",
                    Url="/imagenes/caballo.png",
                    Correcta=false
                },

                new CaptchaImage
                {
                    Id = 2,
                    Nombre = "Conejo",
                    Url="/imagenes/conejo.png",
                    Correcta=false
                },

                new CaptchaImage
                {
                    Id = 3,
                    Nombre = "Gato",
                    Url="/imagenes/gato_animado_bonito.png",
                    Correcta=false
                },

                new CaptchaImage
                {
                    Id = 4,
                    Nombre = "León",
                    Url="/imagenes/leon.png",
                    Correcta=false
                },

                new CaptchaImage
                {
                    Id = 5,
                    Nombre = "Oveja",
                    Url="/imagenes/oveja.png",
                    Correcta=false
                },

                new CaptchaImage
                {
                    Id = 6,
                    Nombre = "Pájaro",
                    Url="/imagenes/pajaro.png",
                    Correcta=false
                },

                new CaptchaImage
                {
                    Id = 7,
                    Nombre = "Pato",
                    Url="/imagenes/pato.png",
                    Correcta=false
                },

                new CaptchaImage
                {
                    Id = 8,
                    Nombre = "Perro",
                    Url="/imagenes/perro.png",
                    Correcta=false
                },

                new CaptchaImage
                {
                    Id = 9,
                    Nombre = "Vaca",
                    Url="/imagenes/vaca.png",
                    Correcta=false
                }
            };


            Random random = new Random();


            // Elegir animal correcto aleatoriamente
            int posicionCorrecta = random.Next(animales.Count);

            animales[posicionCorrecta].Correcta = true;


            string animalSeleccionado =
                animales[posicionCorrecta].Nombre;


            // Seleccionar 8 imágenes
            var imagenesMostrar = animales
                .OrderBy(x => random.Next())
                .Take(8)
                .ToList();


            // Garantizar que el correcto esté incluido
            if (!imagenesMostrar.Any(x => x.Correcta))
            {
                imagenesMostrar[0] = animales[posicionCorrecta];
            }


            return Ok(new CaptchaResponse
            {
                Pregunta = $"Selecciona el {animalSeleccionado}",
                Imagenes = imagenesMostrar
            });

        }
    }
}