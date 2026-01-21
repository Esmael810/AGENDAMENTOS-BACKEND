using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AGENDAMENTOS.BACKEND.APPLICATION.UseCases.Municipalities
{
    public class MunicipalityResponseDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}