using Aplication.Interfaces;
using Dominio.Entities;
using Infraestructura.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructura.Querys
{
    public class EstudianteQuery : IEstudianteQuery
    {
        private readonly AppDBContext _context;

        public EstudianteQuery(AppDBContext context)
        {
            _context = context;
        }
        public List<Estudiante> GetEstudiantes()
        {
            throw new NotImplementedException();
        }

        public Estudiante GetListaEstudiante(int estudiante_id)
        {
            var estdudiante = _context.Estudiantes.Include(s => s.direccion).FirstOrDefault(s=>s.id_estudiante == estudiante_id);

            return estdudiante;
            
        }
    }
}
