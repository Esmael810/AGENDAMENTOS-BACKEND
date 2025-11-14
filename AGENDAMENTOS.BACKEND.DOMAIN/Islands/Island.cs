using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.DOMAIN.Holidays;
using AGENDAMENTOS.BACKEND.DOMAIN.Municipalities;

namespace AGENDAMENTOS.BACKEND.DOMAIN.Islands
{
    public class Island
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public ICollection<Municipality> Municipalities { get; set; } = new List<Municipality>();
    }
}