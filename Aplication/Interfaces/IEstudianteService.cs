using Aplication.Response;
using Dominio.Entities;
using Dominio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Interfaces
{
   public interface IEstudianteService
    {
        Task<CrearEstudianteResponse> CrearEstudiante(CrearEstudianteRequest request);


        Task<Estudiante> UpdateEstudiante(int estudiante_id);

        Task <List<Estudiante>> GetAll();

        Task<CrearEstudianteResponse> GetbyId(int estudiante_id);

    }
}
