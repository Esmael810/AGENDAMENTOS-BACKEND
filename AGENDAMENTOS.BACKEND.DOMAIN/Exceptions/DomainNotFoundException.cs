using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Exceptions
{
    public class DomainNotFoundException<T> : DomainException
    {
        public DomainNotFoundException(object? id = null) : base($"{typeof(T).Name}{(id != null ? $" com ID {id} não encontrado"  : "não encontrado")}.", 404)
        {    
        }
    }
}