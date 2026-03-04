using Microsoft.AspNetCore.Mvc;
using _20221000123_NazarethDubon_WebApiPacientes.Models;
using _20221000123_NazarethDubon_WebApiPacientes.AppServices;

namespace _20221000123_NazarethDubon_WebApiPacientes.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PacientesController : ControllerBase
    {
        private readonly PacienteAppService _appService;

        // Constructor para inyectar el servicio
        public PacientesController(PacienteAppService appService)
        {
            _appService = appService;
        }

        // 1. LISTAR TODOS LOS PACIENTES
        [HttpGet]
        public ActionResult<List<Paciente>> Get()
        {
            return Ok(_appService.Listar());
        }

        // 2. CONSULTAR PACIENTE POR ID (Corregido para evitar el error CS0019)
        [HttpGet("{id}")]
        public ActionResult<Paciente> Get(int id)
        {
            var paciente = _appService.ObtenerPorId(id);

            if (paciente == null)
            {
                return NotFound("El paciente no existe.");
            }

            return Ok(paciente);
        }

        // 3. AGREGAR NUEVO PACIENTE
        [HttpPost]
        public IActionResult Post(Paciente paciente)
        {
            try
            {
                _appService.Agregar(paciente);
                return Ok("Paciente agregado correctamente.");
            }
            catch (Exception ex)
            {
                // Aquí captura las validaciones del Domain Service
                return BadRequest(ex.Message);
            }
        }

        // 4. MODIFICAR PACIENTE
        [HttpPut]
        public IActionResult Put(Paciente paciente)
        {
            try
            {
                _appService.Modificar(paciente);
                return Ok("Paciente actualizado correctamente.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // 5. ELIMINAR PACIENTE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            _appService.Eliminar(id);
            return Ok("Paciente eliminado.");
        }
    }
}