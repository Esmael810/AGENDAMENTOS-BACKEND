using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Exceptions
{
    public class BussinessException : DomainException
    {
        public BussinessException(string message, int statusCode = 400) : base(message, statusCode)
        {
            
        }
    }
}