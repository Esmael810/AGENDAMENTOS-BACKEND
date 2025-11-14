using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.ValueObjects
{
    public class Percent
    {
        public decimal Value { get; private set; }

        public Percent(decimal value)
        {
            Value = value;
        }

        public override string ToString() => $"{Value}%";
    }
}