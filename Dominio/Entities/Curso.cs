using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Curso
    {
        public int id_curso { get; set; }
        public string nombre_Curso { get; set; }

        public IList<Estudiante_Curso> estudiante_cursos { get; set; }

    }
}