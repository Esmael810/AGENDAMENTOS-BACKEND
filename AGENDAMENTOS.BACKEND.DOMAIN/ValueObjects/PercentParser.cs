using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.DOMAIN.ValueObjects
{
    public class PercentParser
    {
        public static Percent FromString (string percentString)
        {
            var match = Regex.Match(percentString, @"(\d+(\.\d+)?)%");
            if (match.Success && decimal.TryParse(match.Groups[1].Value, out decimal percentValue))
            {
                return new Percent(percentValue);
            }
            return new Percent(0);

        }
    }
}