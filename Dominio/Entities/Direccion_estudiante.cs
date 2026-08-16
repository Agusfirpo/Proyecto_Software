using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dominio.Entities
{
    public class Direccion_estudiante
    {
        public int id_direccion { get; set; }
        public string direccion { get; set; }
        public string ciudad { get; set; }
        public string pais { get; set; }

        public int direccion_estudianteId { get; set; }


        public Estudiante estudiante { get; set; }
    }
}
