using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Aplication.Interfaces;
using Aplication.Use_Case.Estudiantes.GetAll;
using Dominio.Models;

namespace Demo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstudianteController : ControllerBase
    {

        private readonly IEstudianteService _services;

        public EstudianteController(IEstudianteService services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            // Lógica para obtener todos los estudiantes
            var result = await _services.GetAll();
            return new JsonResult(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAll(int id)
        {
            // Lógica para obtener todos los estudiantes
            var result = await _services.GetbyId(id);
            return new JsonResult(result);
        }
        [HttpPost]

        public async Task<IActionResult> CrearEstudiante (CrearEstudianteRequest request)
        {
            var result = await _services.CrearEstudiante(request);
            return new JsonResult(result) { StatusCode = 201};
        }
    }
    }

