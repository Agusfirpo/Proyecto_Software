using Dominio.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Interfaces
{
    public interface IEstudianteCommand
    {
        Task InsertEstudiante(Estudiante estudiante);

        Task DeleteEstudiante(int estudianteId);
    }
}
