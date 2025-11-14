using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.ValueObjects
{
    public static class MoneyParser
    {
        public static Money FromString(string cveString)
        {
            var match = Regex.Match(cveString, @"(\d+(\.\d+)?)");
            if (match.Success && decimal.TryParse(match.Groups[1].Value, out decimal value))
            {
                return new Money(value);
            }
            return new Money(0);
        }
    }
}