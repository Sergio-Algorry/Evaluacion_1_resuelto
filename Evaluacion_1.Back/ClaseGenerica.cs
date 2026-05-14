using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Evaluacion_1.Back
{
    public class ClaseGenerica<T> where T : IPersona
    {
        public virtual void MostrarInformacion(T entidad)
        {
            Console.WriteLine($"ID: {entidad.Id}, DNI: {entidad.DNI}, Nombre: {entidad.Nombre}");
        }

    }
}
