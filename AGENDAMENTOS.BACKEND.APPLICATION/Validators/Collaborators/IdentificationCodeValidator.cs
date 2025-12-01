using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.Validators.Collaborators
{
    public static class IdentificationCodeValidator
    {
        private const string CodeStandard = @"^[A-Z0-9]{8}$";

        public static string Standardize(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return string.Empty;
            }
            return code.ToUpperInvariant().Trim();
        }

        public static bool IsCodeFormatValid(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return false;
            }
            string standardizedCode = Standardize(code);
            return Regex.IsMatch(standardizedCode, CodeStandard);
        }
    }
}