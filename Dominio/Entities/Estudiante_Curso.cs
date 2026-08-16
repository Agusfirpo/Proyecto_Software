using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Estudiante_Curso
    {
        public int id_Estudiante { get; set; }

        public Estudiante estudiante { get; set; }

        public int id_Curso { get; set; }

        public Curso curso { get; set; }
    }
}
