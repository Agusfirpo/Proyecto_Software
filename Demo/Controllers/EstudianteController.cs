using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Aplication.Interfaces;
using Aplication.Use_Case.Estudiantes.GetAll;

namespace Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudianteController : ControllerBase
    {

        private readonly IServiceGetAll _services;

        public EstudianteController(IServiceGetAll services)
        {
            _services = services;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            // Lógica para obtener todos los estudiantes
            var result = _services.GetAll();
            return new JsonResult(result);
        }
    }
}
