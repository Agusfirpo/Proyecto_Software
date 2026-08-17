
using Aplication.Interfaces;
using Aplication.Response;
using Dominio.Entities;
using Dominio.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Use_Case.Estudiantes
{
    public class EstudianteService : IEstudianteService
    {
        private readonly IEstudianteCommand _command;
        private readonly IEstudianteQuery _query;

        public EstudianteService(IEstudianteCommand command, IEstudianteQuery query)
        {
            _command = command;
            _query = query;
        }

        public async Task<CrearEstudianteResponse> CrearEstudiante(CrearEstudianteRequest request)
        {

            var estudiante = new Estudiante()
            {
                nombre = request.Estudiante_nombre,
                direccion = new Direccion_estudiante
                {
                    direccion = request.direccion,
                    ciudad = request.ciudad,
                    pais = request.pais,

                }
            };
            await _command.InsertEstudiante(estudiante);


            return new CrearEstudianteResponse
            {
                direccion = new CrearEstudianteDireccionResponse
                {
                    id_direccion = estudiante.direccion.id_direccion,
                    direccion = estudiante.direccion.direccion,
                    ciudad = estudiante.direccion.ciudad,
                    pais = estudiante.direccion.pais,
                    direccion_estudianteI = estudiante.direccion.direccion_estudianteId


                },
                Nombre = estudiante.nombre,
                Estudiante_ID = estudiante.id_estudiante,
            };
        }

        public Task<List<Estudiante>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<CrearEstudianteResponse> GetbyId(int estudiante_id)
        {
            var estudiante = _query.GetListaEstudiante(estudiante_id);

            return Task.FromResult( new CrearEstudianteResponse
            {
                direccion = new CrearEstudianteDireccionResponse
                {
                    id_direccion = estudiante.direccion.id_direccion,
                    direccion = estudiante.direccion.direccion,
                    ciudad = estudiante.direccion.ciudad,
                    pais = estudiante.direccion.pais,
                    direccion_estudianteI = estudiante.direccion.direccion_estudianteId


                },
                Nombre = estudiante.nombre,
                Estudiante_ID = estudiante.id_estudiante,
            });
            
        }

        public Task<Estudiante> UpdateEstudiante(int estudiante_id)
        {
            throw new NotImplementedException();
        }
    }
}
