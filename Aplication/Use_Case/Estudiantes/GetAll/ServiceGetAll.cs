using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplication.Interfaces;

namespace Aplication.Use_Case.Estudiantes.GetAll
{
    public class ServiceGetAll : IServiceGetAll
    {
        public object GetAll()
        {
            // Lógica para obtener todos los estudiantes
            return new { name = "String" };
        }
    }
}
