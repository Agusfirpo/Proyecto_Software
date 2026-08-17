using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplication.Response
{
    public class CrearEstudianteResponse
    {
        public int Estudiante_ID { get; set; }

        public string Nombre { get; set; }

        public CrearEstudianteDireccionResponse direccion { get; set; }
    }
    public class CrearEstudianteDireccionResponse
    {
        internal int direccion_estudianteI;

        public int id_direccion { get; set; }
        public string direccion { get; set; }
        public string ciudad { get; set; }
        public string pais { get; set; }

        public int direccion_estudianteId { get; set; }

    }
}
