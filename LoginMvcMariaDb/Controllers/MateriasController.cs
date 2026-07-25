using LoginMvcMariaDb.Models;
using LoginMvcMariaDb.Services;
using Microsoft.AspNetCore.Mvc;

namespace LoginMvcMariaDb.Controllers
{
    [ApiController]
    [Route("api/calculadora_unimex/[controller]")]
    public class MateriasController : ControllerBase
    {

        private readonly IMateriaService _materiaService;


        public MateriasController(IMateriaService materiaService)
        {
            _materiaService = materiaService;
        }



        // CONSULTAR MATERIAS DE UN ALUMNO
        [HttpGet("{idUsuario}")]
        public async Task<IActionResult> Get(int idUsuario)
        {
            var materias =
                await _materiaService.ObtenerMateriasAsync(idUsuario);

            return Ok(materias);
        }



        // INSERTAR MATERIA
        [HttpPost]
        public async Task<IActionResult> Post(Materia materia)
        {
            var resultado =
                await _materiaService.InsertarMateriaAsync(materia);

            if(resultado)
                return Ok(new { mensaje="Materia registrada correctamente" });


            return BadRequest();
        }



        // ACTUALIZAR MATERIA
        [HttpPut("{idMateria}")]
        public async Task<IActionResult> Put(
            int idMateria,
            Materia materia)
        {
            var resultado =
                await _materiaService.ActualizarMateriaAsync(
                    idMateria,
                    materia);


            if(resultado)
                return Ok(new { mensaje="Materia actualizada correctamente" });


            return BadRequest();
        }



        // ELIMINAR MATERIA
        [HttpDelete("{idMateria}")]
        public async Task<IActionResult> Delete(int idMateria)
        {
            var resultado =
                await _materiaService.EliminarMateriaAsync(idMateria);


            if(resultado)
                return Ok(new { mensaje="Materia eliminada correctamente" });


            return BadRequest();
        }
    }
}