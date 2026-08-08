using System;

namespace CasoPractico1.Abstracciones.Excepciones
{
    public class ExcepcionDeAplicacion : Exception
    {
        public ExcepcionDeAplicacion(string mensaje) : base(mensaje)
        {
        }

        public ExcepcionDeAplicacion(string mensaje, Exception excepcionOriginal) : base(mensaje, excepcionOriginal)
        {
        }
    }
}
