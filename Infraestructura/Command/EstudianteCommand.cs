using System;
using Infraestructura.Persistence;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entities;
using Aplication.Interfaces;

namespace Infraestructura.Command
{
    public class EstudianteCommand : IEstudianteCommand
    {
        private readonly AppDBContext _context;

        public EstudianteCommand(AppDBContext context)
        {
            _context = context;
        }

        public Task DeleteEstudiante(int estudianteId)
        {
            throw new NotImplementedException();
        }

        public async Task InsertEstudiante (Estudiante estudiante)
        {
            _context.Add(estudiante);

            await _context.SaveChangesAsync();
        }

    }
}
