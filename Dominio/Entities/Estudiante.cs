using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Estudiante
    {
        public int id_estudiante { get; set; }

        public string nombre { get; set; }

        public Direccion_estudiante direccion { get; set; }

        public IList<Estudiante_Curso> cursos { get; set; }
    }
}
