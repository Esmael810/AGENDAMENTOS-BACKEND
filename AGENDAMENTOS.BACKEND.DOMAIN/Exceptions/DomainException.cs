using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Exceptions
{
    public abstract class DomainException : Exception
    {
        public int StatusCode { get; }

        public DomainException(string message, int statusCode = 400) : base(message)
        {
            StatusCode = statusCode;
        }
    }
}