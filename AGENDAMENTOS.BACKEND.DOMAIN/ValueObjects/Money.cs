using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.ValueObjects
{
    public class Money
    {
        public decimal Value { get; private set; }

        public Money(decimal value)
        {
            Value = value;
        }

        public override string ToString() => $"{Value} CVE";
    }
}