using System;
using System.Collections.Generic;
using System.Text;

namespace PuntoVenta.Application.Exceptions
{   /// Error de regla de negocio con un mensaje claro para el usuario.
    public class NegocioException : Exception
    {
        public NegocioException(string message) : base(message)
        {
        }
    }
}
